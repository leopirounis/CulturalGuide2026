using Microsoft.Data.Sqlite; 
using System;
using System.Data;
using System.Security.Cryptography;

namespace CulturalGuide2026
{
    public static class DatabaseManager
    {
        private static string connectionString = "Data Source=CulturalApp_DB.db;";

        // 1. InitializeDatabase
        public static void InitializeDatabase()
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                try
                {
                    connection.Open();
                }
                catch (Exception ex)
                {
                    throw new Exception("Πρόβλημα με τη βάση δεδομένων: " + ex.Message);
                }
            }
        }

        // ValidateLogin
        public static bool ValidateLogin(string username, string password, out int userId)
        {
            userId = -1;
            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT User_id FROM UserLogin WHERE Username = @username AND Password = @password";
                using (var cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);

                    var result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        userId = Convert.ToInt32(result);
                        return true;
                    }
                }
            }
            return false;
        }

        // 2. GetFilteredEvents
        public static DataTable GetFilteredEvents(string categoryName, string location, string date, string keyword)
        {
            DataTable dt = new DataTable();
            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();
                keyword =keyword?.Trim()??"";
                string query = @"
                    SELECT e.Event_id, e.Title, t.Type_name as Category, e.Date, e.Time, e.Location, e.Short_description, e.Image_path
                    FROM Events e
                    LEFT JOIN Event_type t ON e.Type_id = t.Type_id
                    WHERE 1=1";

                if (!string.IsNullOrEmpty(categoryName)) query += " AND t.Type_name = @category";
                if (!string.IsNullOrEmpty(location)) query += " AND e.Location LIKE @location";
                if (!string.IsNullOrEmpty(date)) query += " AND e.Date = @date";
                if (!string.IsNullOrEmpty(keyword)) query += " AND (e.Title LIKE @keyword OR e.Short_description LIKE @keyword)";

                using (var cmd = new SqliteCommand(query, conn))
                {
                    if (!string.IsNullOrEmpty(categoryName)) cmd.Parameters.AddWithValue("@category", categoryName);
                    if (!string.IsNullOrEmpty(location)) cmd.Parameters.AddWithValue("@location", "%" + location + "%");
                    if (!string.IsNullOrEmpty(date)) cmd.Parameters.AddWithValue("@date", date);
                    if (!string.IsNullOrEmpty(keyword)) cmd.Parameters.AddWithValue("@keyword", "%" + keyword.Trim() + "%");

                    using (var reader = cmd.ExecuteReader())
                    {
                        dt.Load(reader);
                    }
                }
            }
            return dt;
        }

        //fill category combo box
        public static DataTable GetCategories()
        {
            DataTable dt = new DataTable();
            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();
                string query = @"
                    SELECT  Type_name as Category
                    FROM Event_type
                    ;"; 
                using (var cmd = new SqliteCommand(query, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        dt.Load(reader);
                    }
                }
            }
            return dt;
        }

        //fill venue combo box
        public static DataTable GetVenue()
        {
            DataTable dt = new DataTable();
            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();
                string query = @"
                    SELECT DISTINCT Location as Venue
                    FROM Events
                    ;";
                using (var cmd = new SqliteCommand(query, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        dt.Load(reader);
                    }
                }
            }
            return dt;
        }

        // 1. Η ΝΕΑ μέθοδος αποθήκευσης (δέχεται και το SearchTerm)
        public static void AddHistoryEntry(int userId, int formId, int viewedId = 0, string searchTerm = null)
        {
            if (userId <= 0) return;

            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();
                // Προσθέσαμε τη στήλη Search_Term
                string query = @"INSERT INTO User_History (User_id, Form_id, Viewed, Visited_on, Search_Term) 
                         VALUES (@uid, @fid, @viewed, @date, @search)";

                using (var cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    cmd.Parameters.AddWithValue("@fid", formId);

                    if (viewedId == 0) cmd.Parameters.AddWithValue("@viewed", DBNull.Value);
                    else cmd.Parameters.AddWithValue("@viewed", viewedId);

                    cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

                    // Αν δεν υπάρχει κείμενο, βάζουμε NULL, αλλιώς βάζουμε το κείμενο αναζήτησης
                    if (string.IsNullOrEmpty(searchTerm)) cmd.Parameters.AddWithValue("@search", DBNull.Value);
                    else cmd.Parameters.AddWithValue("@search", searchTerm);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // 2. Η ΝΕΑ μέθοδος εμφάνισης 
        public static DataTable GetHistoryCols(int userId)
        {
            DataTable dt = new DataTable();
            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();

                // Η COALESCE διαλέγει αυτόματα: Αν δεν υπάρχει e.Title, δείχνει το uh.Search_Term!
                string query = @"
                    SELECT 
                        af.Title AS Form_Name, 
                        COALESCE(e.Title, uh.Search_Term) AS Event_Title, 
                        uh.Visited_on 
                    FROM User_History uh
                    LEFT JOIN App_Forms af ON uh.Form_id = af.Form_id 
                    LEFT JOIN Events e ON uh.Viewed = e.Event_id
                    WHERE uh.User_id = @uid 
                    ORDER BY uh.Visited_on DESC";

                using (var cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        dt.Load(reader);
                    }
                }
            }
            return dt;
        }


        // Διαγράφει το ιστορικό του χρήστη
        public static void ClearHistory(int userId)
        {
            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();
                // Διορθώθηκε το όνομα του πίνακα
                string query = "DELETE FROM User_History WHERE User_id = @uid";
                using (var cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    cmd.ExecuteNonQuery();
                }
            }
        }



        // 3. AddToFavorites
        public static void AddToFavorites(int userId, int eventId)
        {
            if (userId == -1) return;

            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO User_Favourites (User_id, Event_id) VALUES (@uid, @eid);";
                using (var cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    cmd.Parameters.AddWithValue("@eid", eventId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        // Φέρνει όλα τα αγαπημένα ενός συγκεκριμένου χρήστη
        public static DataTable GetFavorites(int userId)
        {
            DataTable dt = new DataTable();
            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();
                string query = @"
            SELECT e.Event_id, e.Title, e.Location, e.Time, e.Date, e.Short_description
            FROM User_Favourites uf
            JOIN Events e ON uf.Event_id = e.Event_id
            WHERE uf.User_id = @uid";

                using (var cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        dt.Load(reader);
                    }
                }
            }
            return dt;
        }

        // Αφαιρεί μια συγκεκριμένη εκδήλωση από τα αγαπημένα
        public static void RemoveFromFavorites(int userId, int eventId)
        {
            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM User_Favourites WHERE User_id = @uid AND Event_id = @eid";
                using (var cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    cmd.Parameters.AddWithValue("@eid", eventId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Καθαρίζει όλα τα αγαπημένα του χρήστη
        public static void ClearAllFavorites(int userId)
        {
            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM User_Favourites WHERE User_id = @uid";
                using (var cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Ελέγχει αν μια εκδήλωση υπάρχει ήδη στα αγαπημένα του χρήστη
        public static bool IsAlreadyFavorite(int userId, int eventId)
        {
            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();
                // Το COUNT(*) μετράει πόσες φορές υπάρχει αυτός ο συνδυασμός
                string query = "SELECT COUNT(*) FROM User_Favourites WHERE User_id = @uid AND Event_id = @eid";
                using (var cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    cmd.Parameters.AddWithValue("@eid", eventId);

                    // Το ExecuteScalar φέρνει πίσω τον αριθμό
                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    // Αν το count είναι μεγαλύτερο από 0, σημαίνει ότι υπάρχει ήδη (true)
                    return count > 0;
                }
            }
        }


        // 4. LogHistory
        public static void LogHistory(int userId, string formTitle)
        {
            if (userId == -1) return;

            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();
                int formId = -1;
                string checkFormQuery = "SELECT Form_id FROM App_Forms WHERE Title = @title";
                using (var cmd = new SqliteCommand(checkFormQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@title", formTitle);
                    var result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        formId = Convert.ToInt32(result);
                    }
                    else
                    {
                        string insertFormQuery = "INSERT INTO App_Forms (Title) VALUES (@title); SELECT last_insert_rowid();";
                        using (var cmdInsert = new SqliteCommand(insertFormQuery, conn))
                        {
                            cmdInsert.Parameters.AddWithValue("@title", formTitle);
                            formId = Convert.ToInt32(cmdInsert.ExecuteScalar());
                        }
                    }
                }

                string insertHistoryQuery = "INSERT INTO User_History (User_id, Form_id, Viewed) VALUES (@uid, @fid, 1);";
                using (var cmd = new SqliteCommand(insertHistoryQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    cmd.Parameters.AddWithValue("@fid", formId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        

        



    }
}
