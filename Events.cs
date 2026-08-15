using CulturalGuide2026;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.DirectoryServices;
using System.Drawing;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace CulturalGuide2026
{
    public partial class Events : Form
    {
        private MainForm _main;
        private VenuesForm venuesForm;
        private HistoryForm historyForm;
        private Favourites favsform;

        public Events()
        {
            InitializeComponent();
            LoadCategories();
            LoadVenues();
        }

        public Events(MainForm main)
        {
            InitializeComponent();
            _main = main;
            LoadCategories();
            LoadVenues();
        }




        private void Events_Load(object sender, EventArgs e)
        {
            // Ελέγχουμε τον ρόλο από το SessionManager
            if (SessionManager.CurrentRole == UserRole.Guest)
            {
                αγαπημέναToolStripMenuItem.Visible = false;
                ιστορικόToolStripMenuItem.Visible = false;
            }
            else
            {
                αγαπημέναToolStripMenuItem.Visible = true;
                ιστορικόToolStripMenuItem.Visible = true;
            }

            // --- ΝΕΑ ΠΡΟΣΘΗΚΗ ---
            // Εμφανίζουμε κατευθείαν το πάνελ αναζήτησης όταν ανοίγει η φόρμα!
            searchPanel.Visible = true;
        }

        private void toolStripTextBox1_Click(object sender, EventArgs e)
        {

        }

        private void αρχικήΣελίδαToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (SessionManager.CurrentRole != UserRole.Guest)
            {
                var modal = new LogoutConfirm();
                var result = modal.ShowDialog();
                if (!modal.UserConfirmed)
                {
                    return;
                }
                SessionManager.Logout();

            }
            _main.Show();
            this.Hide();
        }

        private void FormatResultsGrid()
        {
            //για τη σωστή εμφάνιση του πίνακα 
            if (SearchResults.Columns.Contains("Title"))
            {
                SearchResults.Columns["Title"].HeaderText = "Τίτλος";
            }
            if (SearchResults.Columns.Contains("Date"))
            {
                SearchResults.Columns["Date"].HeaderText = "Ημερομηνία";
            }
            if (SearchResults.Columns.Contains("Time"))
            {
                SearchResults.Columns["Time"].HeaderText = "Ώρα";

            }
            if (SearchResults.Columns.Contains("Location"))
            {
                SearchResults.Columns["Location"].HeaderText = "Χώρος";
            }
            if (SearchResults.Columns.Contains("Category"))
            {
                SearchResults.Columns["Category"].HeaderText = "Κατηγορία";
            }
            if (SearchResults.Columns.Contains("Short_description"))
            {
                SearchResults.Columns["Short_description"].Visible = false;
            }
            if (SearchResults.Columns.Contains("Event_id"))
            {
                SearchResults.Columns["Event_id"].Visible = false;
            }
            if (SearchResults.Columns.Contains("Image_path"))
            {
                SearchResults.Columns["Image_path"].Visible = false;
            }

            // Δημιουργεί ένα κουμπί "❤" στον πίνακα αν δεν υπάρχει ήδη
            if (!SearchResults.Columns.Contains("AddFav"))
            {
                DataGridViewButtonColumn btnFav = new DataGridViewButtonColumn();
                btnFav.Name = "AddFav";
                btnFav.HeaderText = "Αγαπημένα";
                btnFav.Text = "❤";
                btnFav.UseColumnTextForButtonValue = true;
                SearchResults.Columns.Add(btnFav);
            }

        }

        private void Searchbtn_Click(object sender, EventArgs e)
        {
            // 1. Παίρνουμε τις τιμές από τα πεδία
            string category = comboBox1.SelectedItem?.ToString();
            string venue = comboBox2.SelectedItem?.ToString();
            string keyword = textBox1.Text.Trim();
            string date = null;

            // 2. Ελέγχουμε ΑΝ το CheckBox είναι τσεκαρισμένο
            if (chkUseDate.Checked)
            {
                // Μόνο τότε παίρνουμε την ημερομηνία από το ημερολόγιο
                date = dateTimePicker1.Value.ToString("yyyy-MM-dd");
            }

            // 3. Στέλνουμε τα δεδομένα στη βάση
            DataTable results = DatabaseManager.GetFilteredEvents(category, venue, date, keyword);
            SearchResults.DataSource = results;
            FormatResultsGrid();

            // 4. Ενημέρωση χρήστη αν δεν βρεθεί κάτι
            if (results.Rows.Count == 0)
            {
                MessageBox.Show("Δεν βρέθηκαν αποτελέσματα με αυτά τα κριτήρια.");
            }
            // --- ΝΕΑ ΠΡΟΣΘΗΚΗ: Φτιάχνουμε το κείμενο για το τι ακριβώς αναζήτησε ---
            List<string> criteria = new List<string>();

            if (!string.IsNullOrEmpty(keyword)) criteria.Add($"Λέξη: '{keyword}'");
            if (!string.IsNullOrEmpty(category)) criteria.Add($"Κατ: {category}");
            if (!string.IsNullOrEmpty(venue)) criteria.Add($"Χώρος: {venue}");

            // Αν διάλεξε φίλτρα τα ενώνουμε με κόμμα, αλλιώς γράφουμε "Όλες οι εκδηλώσεις"
            string searchDetails = criteria.Count > 0 ? string.Join(", ", criteria) : "Όλες οι εκδηλώσεις";

            // Στέλνουμε στο ιστορικό τη Φόρμα 1 (Αναζήτηση), Εκδήλωση 0, και το Κείμενό μας!
            DatabaseManager.AddHistoryEntry(SessionManager.CurrentUserId, 1, 0, searchDetails);
        }

        private void αναζήτησηΕκδηλώσεωνToolStripMenuItem_Click(object sender, EventArgs e)
        {
            searchPanel.Visible = true;
            tabControl1.SelectedTab = tabPage2;
        }

        private void LoginBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            var login = new LoginForm(_main);
            login.Show();
        }

        private void AboutBtn_Click(object sender, EventArgs e)
        {
            var abtform = new AboutForm();
            abtform.Show();
        }

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void LoadCategories()
        {   //Εισάγει τις κατηγορίες στο combobox από τη βάση
            var dt = DatabaseManager.GetCategories();
            comboBox1.Items.Clear();

            foreach (DataRow row in dt.Rows)
            {
                comboBox1.Items.Add(row["Category"].ToString());
            }
            comboBox1.SelectedIndex = -1;

        }

        private void LoadVenues()
        {
            //Εισάγει τους χώρους πολιτισμού στο combobox από τη βάση 
            var dt = DatabaseManager.GetVenue();
            comboBox2.Items.Clear();

            foreach (DataRow row in dt.Rows)
            {
                comboBox2.Items.Add(row["Venue"].ToString());
            }
            comboBox2.SelectedIndex = -1;

        }

        //Για να ανοίξουν οι χώροι πολιτισμού
        private void OpenVenueTab(int tabIndex)
        {
            if (venuesForm == null || venuesForm.IsDisposed)
            {
                venuesForm = new VenuesForm(this, tabIndex);
                venuesForm.Show();

            }
            else
            {
                venuesForm.SelectedTab(tabIndex);
                venuesForm.Show();
            }

        }


        private void κηποθέατροΝΚαζαντζάκηςToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenVenueTab(0);

        }

        private void κηποθέατροΜάνοςΧατζιδάκηςToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenVenueTab(1);
        }

        private void πύληΒηθλεέμToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenVenueTab(2);
        }

        private void θερινόςΚινηματογράφοςΒηθλεέμToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenVenueTab(3);
        }
        //Γρήγορη επιλογή χώρου εκδηλώσεων μέσα από την VenuesForm
        public void preselectVenue(string venueName)
        {
            comboBox2.SelectedItem = venueName;
            tabControl1.SelectedTab = tabPage2;
            searchPanel.Visible = true;
        }

        private void ιστορικόToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (historyForm == null || historyForm.IsDisposed)
            {
                historyForm = new HistoryForm(_main);
                historyForm.Owner = this;
                historyForm.Show();

            }
            else
            {
                historyForm.Show();

            }
        }

        private void αγαπημέναToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (favsform == null || favsform.IsDisposed)
            {
                favsform = new Favourites();
                favsform.Show();

            }
            else
            {
                favsform.Show();

            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedTab == tabPage2)
            {
                searchPanel.Visible = true;
            }
            else
            {
                searchPanel.Visible = false;
            }
        }

        private void chkUseDate_CheckedChanged(object sender, EventArgs e)
        {
            // Η μπάρα με τις ημερομηνίες θα εμφανίζεται μόνο αν το κουτάκι είναι τσεκαρισμένο (Checked = true)
            dateTimePicker1.Visible = chkUseDate.Checked;
        }

        private void όλεςΟιΕκδηλώσειςToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 1. Καθαρίζουμε τα φίλτρα της αναζήτησης για να είναι καθαρό το UI
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            textBox1.Clear();
            chkUseDate.Checked = false; // Το νέο CheckBox 

            // 2. Ζητάμε ΑΠ' ΟΛΕΣ τις εκδηλώσεις από τη βάση (στέλνοντας null στα φίλτρα)
            DataTable allEvents = DatabaseManager.GetFilteredEvents(null, null, null, null);

            // 3. Συνδέουμε τα δεδομένα με τον πίνακα (DataGridView)
            SearchResults.DataSource = allEvents;
            FormatResultsGrid();

            // 4. Ενημερώνουμε το UI για να δείξει το σωστό Tab (ΑΝΑΖΗΤΗΣΗ - ΑΠΟΤΕΛΕΣΜΑΤΑ)
            tabControl1.SelectedTab = tabPage2;
            searchPanel.Visible = true;
        }

        private void Events_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void SearchResults_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ελέγχουμε ότι δεν πατήσαμε στην επικεφαλίδα (RowIndex = -1)
            if (e.RowIndex >= 0)
            {
                // ΠΕΡΙΠΤΩΣΗ Α: Πατήσαμε το κουμπί "Αγαπημένα" (AddFav)
                if (SearchResults.Columns[e.ColumnIndex].Name == "AddFav")
                {
                    if (SessionManager.CurrentRole == UserRole.Guest)
                    {
                        MessageBox.Show("Πρέπει να συνδεθείτε για να προσθέσετε στα αγαπημένα!");
                        return;
                    }

                    int eventId = Convert.ToInt32(SearchResults.Rows[e.RowIndex].Cells["Event_id"].Value);

                    // --- ΝΕΟΣ ΕΛΕΓΧΟΣ: Ρωτάμε τη βάση αν υπάρχει ήδη! ---
                    if (DatabaseManager.IsAlreadyFavorite(SessionManager.CurrentUserId, eventId))
                    {
                        MessageBox.Show("Η εκδήλωση βρίσκεται ήδη στα αγαπημένα σας!", "Ενημέρωση", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return; // Το return διακόπτει τη διαδικασία, άρα αποτρέπει το κρασάρισμα
                    }
                    // -----------------------------------------------------

                    DatabaseManager.AddToFavorites(SessionManager.CurrentUserId, eventId);
                    MessageBox.Show("Η εκδήλωση προστέθηκε στα αγαπημένα!");
                }
                // ΠΕΡΙΠΤΩΣΗ Β: Πατήσαμε οπουδήποτε αλλού πάνω στη γραμμή (Παράθυρο Περιγραφής)
                else
                {
                    string title = SearchResults.Rows[e.RowIndex].Cells["Title"].Value.ToString();
                    string desc = SearchResults.Rows[e.RowIndex].Cells["Short_description"].Value.ToString();
                    string time = SearchResults.Rows[e.RowIndex].Cells["Time"].Value.ToString();
                    string location = SearchResults.Rows[e.RowIndex].Cells["Location"].Value.ToString();

                    // --- ΝΕΑ ΠΡΟΣΘΗΚΗ: Βρίσκουμε το ID της εκδήλωσης και το γράφουμε στο ιστορικό ---
                    int clickedEventId = Convert.ToInt32(SearchResults.Rows[e.RowIndex].Cells["Event_id"].Value);
                    // Το 2 σημαίνει "Προβολή Εκδήλωσης", και το clickedEventId είναι ποια ακριβώς είδε!
                    DatabaseManager.AddHistoryEntry(SessionManager.CurrentUserId, 2, clickedEventId);
                    // ---------------------------------------------------------------------------------

                    string infoText = $"Χώρος: {location}\nΏρα: {time}\n\nΠεριγραφή:\n{desc}";

                    MessageBox.Show(infoText, "Πληροφορίες: " + title, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void HelpBtn_Click_1(object sender, EventArgs e)
        {
            HelpForm help = new HelpForm();
            help.ShowDialog(); // Το ShowDialog την ανοίγει σαν pop-up που πρέπει να κλείσεις για να πας αλλού
        }
    }
}
            
           
            
        
    

