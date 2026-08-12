using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Windows.Forms;

namespace CulturalGuide2026
{
    public partial class HistoryForm : Form

    {
        private MainForm _main;
        private Form venuesform;
        private Form aboutfrm;
        public HistoryForm()
        {
            InitializeComponent();
        }

        public HistoryForm(MainForm main)
        {
            InitializeComponent();
            _main = main;

        }


        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }


        private void button4_Click(object sender, EventArgs e)
        { //καθαρισμός ιστορικού 


        }

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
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

            this.Owner?.Close();
            _main.Show();
            this.Close();
        }

        private void εκδηλώσειςToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Owner?.Show();
            this.Close();
        }

        //για τισ βοηθητικές φόρμες.

        private void Openhelperforms(ref Form instance, Form newInstance)
        {
            if (instance == null || instance.IsDisposed)
            {
                instance = newInstance;
                newInstance.Show();

            }
            else
            {

                instance.Show();
            }
        }





        private void χώροιΠολιτισμούToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Openhelperforms(ref venuesform, new VenuesForm());
        }



        private void σχετικάΜεΤονΟδηγόToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Openhelperforms(ref aboutfrm, new AboutForm());
        }

        private void αποθήκευσηToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //saving 
        }

        private void HistoryForm_Load(object sender, EventArgs e)
        {
            visitedforms.DataSource = DatabaseManager.GetHistoryCols();
            visitedforms.Columns["Title"].HeaderText = "Tίτλος";
            visitedforms.Columns["Viewed"].HeaderText = "Έχει δει";
            visitedforms.Columns["Visited_on"].HeaderText = "Ημερομηνία";


        }
    }
}
