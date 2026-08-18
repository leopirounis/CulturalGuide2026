using CulturalGuide2026;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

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

            // --- ΑΛΛΑΓΗ: Επιλογή του Tab Καλωσορίσματος και απόκρυψη του searchPanel ---
            tabControl1.SelectedTab = tabPage1; // Επιλέγει το Καλωσόρισμα
            searchPanel.Visible = false;        // Κρύβει το πάνελ αναζήτησης αρχικά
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

        private void αναζήτησηΕκδηλώσεωνToolStripMenuItem_Click(object sender, EventArgs e)
        {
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
        {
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
            var dt = DatabaseManager.GetVenue();
            comboBox2.Items.Clear();

            foreach (DataRow row in dt.Rows)
            {
                comboBox2.Items.Add(row["Venue"].ToString());
            }
            comboBox2.SelectedIndex = -1;
        }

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

        public void preselectVenue(string venueName)
        {
            comboBox2.SelectedItem = venueName;
            tabControl1.SelectedTab = tabPage2;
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

        // --- Διαχείριση εμφάνισης SearchPanel με βάση την επιλεγμένη καρτέλα ---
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
            dateTimePicker1.Visible = chkUseDate.Checked;
        }

        private void όλεςΟιΕκδηλώσειςToolStripMenuItem_Click(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            textBox1.Clear();
            chkUseDate.Checked = false;

            DataTable allEvents = DatabaseManager.GetFilteredEvents(null, null, null, null);
            SearchResults.DataSource = allEvents;
            FormatResultsGrid();

            tabControl1.SelectedTab = tabPage2;
        }

        private void Events_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void SearchResults_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                if (SearchResults.Columns[e.ColumnIndex].Name == "AddFav")
                {
                    if (SessionManager.CurrentRole == UserRole.Guest)
                    {
                        MessageBox.Show("Πρέπει να συνδεθείτε για να προσθέσετε στα αγαπημένα!");
                        return;
                    }

                    int eventId = Convert.ToInt32(SearchResults.Rows[e.RowIndex].Cells["Event_id"].Value);

                    if (DatabaseManager.IsAlreadyFavorite(SessionManager.CurrentUserId, eventId))
                    {
                        MessageBox.Show("Η εκδήλωση βρίσκεται ήδη στα αγαπημένα σας!", "Ενημέρωση", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    DatabaseManager.AddToFavorites(SessionManager.CurrentUserId, eventId);
                    MessageBox.Show("Η εκδήλωση προστέθηκε στα αγαπημένα!");
                }
                else
                {
                    string title = SearchResults.Rows[e.RowIndex].Cells["Title"].Value.ToString();
                    string desc = SearchResults.Rows[e.RowIndex].Cells["Short_description"].Value.ToString();
                    string time = SearchResults.Rows[e.RowIndex].Cells["Time"].Value.ToString();
                    string location = SearchResults.Rows[e.RowIndex].Cells["Location"].Value.ToString();

                    int clickedEventId = Convert.ToInt32(SearchResults.Rows[e.RowIndex].Cells["Event_id"].Value);
                    DatabaseManager.AddHistoryEntry(SessionManager.CurrentUserId, 2, clickedEventId);

                    string infoText = $"Χώρος: {location}\nΏρα: {time}\n\nΠεριγραφή:\n{desc}";
                    MessageBox.Show(infoText, "Πληροφορίες: " + title, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void HelpBtn_Click_1(object sender, EventArgs e)
        {
            HelpForm help = new HelpForm();
            help.ShowDialog();
        }

        private void Searchbtn_Click_1(object sender, EventArgs e)
        {
            string category = comboBox1.SelectedItem?.ToString();
            string venue = comboBox2.SelectedItem?.ToString();
            string keyword = textBox1.Text.Trim();
            string date = null;

            if (chkUseDate.Checked)
            {
                date = dateTimePicker1.Value.ToString("yyyy-MM-dd");
            }

            DataTable results = DatabaseManager.GetFilteredEvents(category, venue, date, keyword);
            SearchResults.DataSource = results;
            FormatResultsGrid();

            if (results.Rows.Count == 0)
            {
                MessageBox.Show("Δεν βρέθηκαν αποτελέσματα με αυτά τα κριτήρια.");
            }

            List<string> criteria = new List<string>();
            if (!string.IsNullOrEmpty(keyword)) criteria.Add($"Λέξη: '{keyword}'");
            if (!string.IsNullOrEmpty(category)) criteria.Add($"Κατ: {category}");
            if (!string.IsNullOrEmpty(venue)) criteria.Add($"Χώρος: {venue}");

            string searchDetails = criteria.Count > 0 ? string.Join(", ", criteria) : "Όλες οι εκδηλώσεις";
            DatabaseManager.AddHistoryEntry(SessionManager.CurrentUserId, 1, 0, searchDetails);
        }
    }
}