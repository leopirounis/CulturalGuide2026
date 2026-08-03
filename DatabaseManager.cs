using System;
using System.Data;
using Microsoft.Data.Sqlite; // Η βιβλιοθήκη για την επικοινωνία με την SQLite

namespace CulturalGuide2026
{
    public static class DatabaseManager
    {
        // Το path για να ξέρει το πρόγραμμα πού βρίσκεται το αρχείο της βάσης
        private static string connectionString = "Data Source=CulturalApp_DB.db;";

        // 1. InitializeDatabase: Ελέγχει αν η βάση είναι προσβάσιμη
        public static void InitializeDatabase()
        {
            // Το 'using' φροντίζει να κλείσει αυτόματα η σύνδεση με τη βάση όταν τελειώσει το μπλοκ κώδικα
            using (var connection = new SqliteConnection(connectionString))
            {
                try
                {
                    connection.Open(); // Προσπαθεί να ανοίξει τη βάση
                }
                catch (Exception ex)
                {
                    // Αν αποτύχει (π.χ. λείπει το αρχείο), πετάει σφάλμα με μήνυμα
                    throw new Exception("Πρόβλημα με τη βάση δεδομένων: " + ex.Message);
                }
            }
        }

        // 2. ValidateLogin: Ελέγχει αν το username και password υπάρχουν στη βάση
        // Χρησιμοποιεί 'out int userId' για να επιστρέψει (εκτός από true/false) και το ID του χρήστη
        public static bool ValidateLogin(string username, string password, out int userId)
        {
            userId = -1; // Αρχική τιμή σε περίπτωση αποτυχίας
            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();
                // SQL εντολή: Φέρε το User_id όπου το username και το password ταιριάζουν
                // Χρησιμοποιούμε παραμέτρους @ για προστασία από SQL Injection 
                string query = "SELECT User_id FROM UserLogin WHERE Username = @username AND Password = @password";
                using (var cmd = new SqliteCommand(query, conn))
                {
                    // Αντικατάσταση των @ με τις πραγματικές λέξεις που έδωσε ο χρήστης
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);

                    // Το ExecuteScalar ουσιαστικά ελέγχει αν υπάρχει το User_id (επιστρέφει ΜΟΝΟ ΕΝΑ ΚΕΛΙ,εδώ έναν αριθμό) που επιστρέφει η βάση από το παραπάνω query 
                    var result = cmd.ExecuteScalar();
                    if (result != null) // Αν το αποτέλεσμα δεν είναι άδειο (βρέθηκε χρήστης)
                    {
                        userId = Convert.ToInt32(result); // Μετατροπή του αποτελέσματος σε ακέραιο αριθμό
                        return true; // Επιστρέφει επιτυχία
                    }
                }
            }
            return false; // Αν δεν βρέθηκε, επιστρέφει αποτυχία
        }

        // 3. GetFilteredEvents: Αναζήτηση και φιλτράρισμα εκδηλώσεων
        public static DataTable GetFilteredEvents(string categoryName, string location, string date, string keyword)
        {
            DataTable dt = new DataTable(); // Δημιουργία ενός πίνακα στη μνήμη για να κρατήσει τα αποτελέσματα
            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();
                // Βασικό SQL Query: Ενώνει τον πίνακα Events (e) με τον Event_type (t) για να φέρει το όνομα κατηγορίας
                // Το 'WHERE 1=1' είναι ένα κόλπο για να προσθέτουμε εύκολα 'AND...' από κάτω
                string query = @"
                    SELECT e.Event_id, e.Title, t.Type_name as Category, e.Date, e.Time, e.Location, e.Short_description, e.Image_path
                    FROM Events e
                    LEFT JOIN Event_type t ON e.Type_id = t.Type_id
                    WHERE 1=1";

                // Χτίσιμο του ερωτήματος δυναμικά: Αν ο χρήστης έδωσε φίλτρο, το προσθέτουμε στο SQL Query
                if (!string.IsNullOrEmpty(categoryName)) query += " AND t.Type_name = @category";
                if (!string.IsNullOrEmpty(location)) query += " AND e.Location LIKE @location";
                if (!string.IsNullOrEmpty(date)) query += " AND e.Date = @date";
                if (!string.IsNullOrEmpty(keyword)) query += " AND (e.Title LIKE @keyword OR e.Short_description LIKE @keyword)";

                using (var cmd = new SqliteCommand(query, conn))
                {
                    // Πέρασμα των τιμών με ασφάλεια (ως παράμετροι)
                    if (!string.IsNullOrEmpty(categoryName)) cmd.Parameters.AddWithValue("@category", categoryName);
                    // Το '%' γύρω από το location/keyword σημαίνει "να περιέχει αυτή τη λέξη οπουδήποτε μέσα στο κείμενο" 
                    if (!string.IsNullOrEmpty(location)) cmd.Parameters.AddWithValue("@location", "%" + location + "%");
                    if (!string.IsNullOrEmpty(date)) cmd.Parameters.AddWithValue("@date", date);
                    if (!string.IsNullOrEmpty(keyword)) cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                    // Το ExecuteReader διαβάζει τα αποτελέσματα γραμμή-γραμμή
                    using (var reader = cmd.ExecuteReader())
                    {
                        dt.Load(reader); // Γεμίζει τον πίνακα DataTable (dt) με τα δεδομένα που βρήκε
                    }
                }
            }
            return dt; // Επιστρέφει τον γεμάτο πίνακα (Θα τον βάλουμε στο DataGridView στο Frontend της Λουίζας)
        }

        // 4. AddToFavorites: Προσθήκη εκδήλωσης στα αγαπημένα
        public static void AddToFavorites(int userId, int eventId)
        {
            if (userId == -1) return; // Προστασία: Αν είναι -1 (Επισκέπτης), ακυρώνει την ενέργεια

            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();
                // SQL: Εισαγωγή νέας γραμμής στον πίνακα User_Favourites
                string query = "INSERT INTO User_Favourites (User_id, Event_id) VALUES (@uid, @eid);";
                using (var cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    cmd.Parameters.AddWithValue("@eid", eventId);
                    cmd.ExecuteNonQuery(); // Το ExecuteNonQuery εκτελεί την εντολή χωρίς να περιμένει δεδομένα πίσω
                }
            }
        }

        // 5. LogHistory: Καταγραφή της σελίδας φόρμας που επισκέφθηκε ο χρήστης
        public static void LogHistory(int userId, string formTitle)
        {
            if (userId == -1) return; // Καταγράφει ιστορικό ΜΟΝΟ για εγγεγραμμένους χρήστες

            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();
                int formId = -1;
                // Βήμα Α: Έλεγχος αν η φόρμα υπάρχει ήδη στον πίνακα App_Forms
                string checkFormQuery = "SELECT Form_id FROM App_Forms WHERE Title = @title";
                using (var cmd = new SqliteCommand(checkFormQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@title", formTitle);
                    var result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        formId = Convert.ToInt32(result); // Αν βρέθηκε, κρατάμε το Form_id της
                    }
                    else // αυτό το else το έβαλα γιατί δεν έχουμε βάλει στον πίνακα App_Forms εξ αρχής τις φόρμες
                    {
                        // Αν δεν βρέθηκε, την προσθέτουμε στον πίνακα App_Forms
                        // Το 'SELECT last_insert_rowid()' επιστρέφει το ID που μόλις δημιουργήθηκε για αυτή τη φόρμα
                        string insertFormQuery = "INSERT INTO App_Forms (Title) VALUES (@title); SELECT last_insert_rowid();";
                        using (var cmdInsert = new SqliteCommand(insertFormQuery, conn))
                        {
                            cmdInsert.Parameters.AddWithValue("@title", formTitle);
                            formId = Convert.ToInt32(cmdInsert.ExecuteScalar()); // Κρατάμε το νέο Form_id
                        }
                    }
                }

                // Βήμα Β: Αποθηκεύουμε στο ιστορικό τον Χρήστη, τη Φόρμα και ότι την είδε (Viewed = 1)
                string insertHistoryQuery = "INSERT INTO User_History (User_id, Form_id, Viewed) VALUES (@uid, @fid, 1);";
                using (var cmd = new SqliteCommand(insertHistoryQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    cmd.Parameters.AddWithValue("@fid", formId);
                    cmd.ExecuteNonQuery(); // Εκτέλεση εγγραφής
                }
            }
        }

        // 6. ClearHistory: Διαγραφή του ιστορικού για έναν χρήστη
        public static void ClearHistory(int userId)
        {
            if (userId == -1) return; // Προστασία για Guest

            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();
                // SQL: Διέγραψε τα πάντα από το User_History αλλά ΜΟΝΟ για τον συγκεκριμένο χρήστη (@uid)
                string query = "DELETE FROM User_History WHERE User_id = @uid;";
                using (var cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    cmd.ExecuteNonQuery(); // Εκτέλεση διαγραφής
                }
            }
        }
    }
}
