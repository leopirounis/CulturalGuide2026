using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CulturalGuide2026
{
    public partial class LoginForm : Form
    {
        private MainForm _main;

        // Η "σημαία" μας! Ξεκινάει ως false (που σημαίνει ότι δεν έχουμε πατήσει κάποιο κουμπί ακόμα)
        private bool isNavigating = false;

        public LoginForm()
        {
            InitializeComponent();
        }

        public LoginForm(MainForm main)
        {
            InitializeComponent();
            _main = main;
        }

        private void returntoStart_Click(object sender, EventArgs e)
        {
            isNavigating = true; // Σηκώνουμε τη σημαία: Φεύγουμε σκόπιμα!
            _main.Show();
            this.Close();
        }

        private void login_Click(object sender, EventArgs e)
        {
            // login with credentials
            string username = User_textBox.Text.Trim();
            string password = Psswrd_textBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Παρακαλώ Συμπληρώστε τα πεδία");
                return; // ΠΡΟΣΘΗΚΗ: Το return σταματάει εδώ τον κώδικα για να μην ψάχνει τζάμπα στη βάση
            }

            int userId;
            bool success = DatabaseManager.ValidateLogin(username, password, out userId);

            if (success)
            {
                SessionManager.LoginAsRegistered(userId, username);
                MessageBox.Show($"Καλωςήρθες {username}");

                isNavigating = true; // Σηκώνουμε τη σημαία: Φεύγουμε σκόπιμα λόγω επιτυχούς login!

                var eventsform = new Events(_main);
                eventsform.Show();
                this.Close(); // Προτίμησα να βάλω το Close() ΜΕΤΑ το Show() για να είναι πιο ομαλή η μετάβαση
            }
            else
            {
                MessageBox.Show("Λανθασμένα στοιχεία. Παρακαλώ Προσπαθήστε ξανά!");
            }
        }

        private void LoginForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Αν η σημαία είναι ΚΑΤΩ (false), σημαίνει ότι πατήθηκε το Χ πάνω δεξιά
            if (!isNavigating)
            {
                Application.Exit(); // Κλείνουμε όλη την εφαρμογή οριστικά
            }
        }
    }
}
