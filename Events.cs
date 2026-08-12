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
        private Fvourites favsform;

        public Events()
        {
            InitializeComponent();
            ShowmoreButtonColumn();
            LoadCategories();
            LoadVenues();
        }

        public Events(MainForm main)
        {
            InitializeComponent();
            ShowmoreButtonColumn();
            _main = main;
            Events_Load();
            LoadCategories();
            LoadVenues();
        }

        private void ShowmoreButtonColumn()
        {  //για τα αποτελέσματα της αναζήτησης 
            List<DataGridView> tables = new List<DataGridView>() {
            todaysEvents,
            tomorrowsevents

           };

            foreach (var table in tables)
            {
                DataGridViewButtonColumn moreColumn = new DataGridViewButtonColumn();
                moreColumn.Name = "colMore";
                moreColumn.HeaderText = "Περισσότερα";
                moreColumn.Text = "Πληροφορίες";
                moreColumn.UseColumnTextForButtonValue = true;
                table.Columns.Add(moreColumn);

            }


        }

        private void Events_Load()
        {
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




        }

        private void Searchbtn_Click(object sender, EventArgs e)
        {
            //αναζήτηση
            string category = comboBox1.SelectedItem?.ToString();
            string venue = comboBox2.SelectedItem?.ToString();
            string keyword = textBox1.Text.Trim();
            string date = null;
            if (monthCalendar1.SelectionRange != null && monthCalendar1.SelectionStart != DateTime.MinValue)
            {
                date = monthCalendar1.SelectionStart.ToString("yyyy-MM-dd");
            }
            
            

            DataTable results = DatabaseManager.GetFilteredEvents(category, venue, date, keyword);
            SearchResults.DataSource = results;
            FormatResultsGrid();

            if (results.Rows.Count == 0)
            {
                MessageBox.Show("Δεν βρέθηκαν αποτελέσματα");
            }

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
                favsform = new Fvourites();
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

        private void προσεχώςToolStripMenuItem_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage1; 
        }
    }
}
            
           
            
        
    

