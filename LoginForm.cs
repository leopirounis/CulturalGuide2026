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
    { private MainForm _main;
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
            _main.Show();
            this.Close();
           
        }

        private void login_Click(object sender, EventArgs e)
        { //login with credentials
            string username =User_textBox.Text.Trim();
            string password =Psswrd_textBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Παρακαλώ Συμπληρώστε τα πεδία");
            }
            int userId; 
            bool success= DatabaseManager.ValidateLogin(username, password, out userId );

            if (success) { SessionManager.LoginAsRegistered(userId, username);
                MessageBox.Show($"Καλωςήρθες {username}");
                this.Close();
                var eventsform = new Events(_main);
                eventsform.Show(); 
            }
            else
            {
                MessageBox.Show("Λανθασμένα στοιχεία. Παρακαλώ Προσπαθήστε ξανά!");
            };




        }
    }
}
