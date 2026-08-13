using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CulturalGuide2026
{
    public partial class Favourites : Form
    {
        public Favourites()
        {
            InitializeComponent();
            LoadFavorites(); // Φορτώνει τα αγαπημένα με το που ανοίγει η φόρμα
        }

        // ΝΕΑ ΜΕΘΟΔΟΣ: Φορτώνει τα αγαπημένα από τη βάση και δημιουργεί τις κάρτες
        private void LoadFavorites()
        {
            flowfavourites.Controls.Clear(); // Καθαρίζει το πάνελ

            // Παίρνει τα δεδομένα από τη βάση για αυτόν τον χρήστη
            DataTable dt = DatabaseManager.GetFavorites(SessionManager.CurrentUserId);

            // Διαβάζει κάθε γραμμή και φτιάχνει μια κάρτα
            foreach (DataRow row in dt.Rows)
            {
                int eventId = Convert.ToInt32(row["Event_id"]);
                string title = row["Title"].ToString();
                string location = row["Location"].ToString();
                string time = row["Time"].ToString();
                string date = row["Date"].ToString();
                string desc = row["Short_description"].ToString();

                // Στέλνουμε τα δεδομένα στην CreateFavouritesCard για να φτιάξει το γραφικό
                Panel card = CreateFavouritesCard(eventId, title, location, time, date, desc);
                flowfavourites.Controls.Add(card);
            }
        }

        // ΑΛΛΑΓΜΕΝΗ ΜΕΘΟΔΟΣ: Δέχεται πλέον το eventId για να ξέρει τι διαγράφει
        private Panel CreateFavouritesCard(int eventId, string title, string venues, string time, string date, string description)
        {
            // Σχεδιασμός του Panel
            Panel card = new Panel();
            card.Width = 350;
            // ΑΦΑΙΡΕΘΗΚΕ ΤΟ: card.Height = 160; για να μην κρύβονται τα στοιχεία
            card.BorderStyle = BorderStyle.FixedSingle;
            card.BackColor = Color.WhiteSmoke;
            card.Margin = new Padding(10);
            card.Padding = new Padding(10);

            Font titleFont = new Font("Manrope", 13, FontStyle.Bold);
            Font cardFont = new Font("Manrope", 11);

            List<string> info = new List<string> {
                title,
                "Χώρος: "+ venues,
                "Ώρα: "+ time,
                description
            };

            List<Label> labels = new List<Label>();

            foreach (string s in info)
            {
                Label lbl = new Label();
                lbl.Text = s;
                lbl.AutoSize = true;

                // Το όριο για να αλλάζει γραμμή το κείμενο
                lbl.MaximumSize = new Size(card.Width - 30, 0);

                if (s == title)
                {
                    lbl.Font = titleFont;
                }
                else
                {
                    lbl.Font = cardFont;
                }
                labels.Add(lbl);
                card.Controls.Add(lbl);
            }

            // Δημιουργία του κουμπιού Αφαίρεσης
            Button btnremove = new Button();
            btnremove.Text = "Αφαίρεση";
            btnremove.Font = cardFont;
            btnremove.AutoSize = true;
            btnremove.BackColor = Color.AntiqueWhite;

            btnremove.Click += (sender, e) =>
            {
                DatabaseManager.RemoveFromFavorites(SessionManager.CurrentUserId, eventId);
                flowfavourites.Controls.Remove(card); // Το κρύβει αμέσως από την οθόνη
            };

            card.Controls.Add(btnremove);

            // Στοίχιση όλων των στοιχείων (το ένα κάτω από το άλλο)
            labels[1].Top = labels[0].Bottom + 5;
            labels[2].Top = labels[1].Bottom + 5;
            labels[3].Top = labels[2].Bottom + 5;

            // Το κουμπί μπαίνει κάτω από την περιγραφή
            btnremove.Top = labels[3].Bottom + 10;

            // ΝΕΑ ΛΟΓΙΚΗ: Προσαρμόζουμε το ύψος της κάρτας δυναμικά!
            // Το ύψος της κάρτας θα είναι ακριβώς εκεί που τελειώνει το κουμπί συν λίγο περιθώριο (15 pixels)
            card.Height = btnremove.Bottom + 15;

            return card;
        }




        // Καθαρίζει όλα τα αγαπημένα από τη βάση
        private void clearfavourites_Click(object sender, EventArgs e)
        {
            var confirmResult = MessageBox.Show("Είστε σίγουροι ότι θέλετε να διαγράψετε όλα τα αγαπημένα;",
                                                "Επιβεβαίωση", MessageBoxButtons.YesNo);
            if (confirmResult == DialogResult.Yes)
            {
                DatabaseManager.ClearAllFavorites(SessionManager.CurrentUserId);
                flowfavourites.Controls.Clear();
            }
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


        
    }
}
