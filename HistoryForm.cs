using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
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

        private void HistoryForm_Load(object sender, EventArgs e)
        {
            LoadHistory();
        }

        private void LoadHistory()
        {
            // Φέρνουμε τα νέα, αναβαθμισμένα δεδομένα
            DataTable dt = DatabaseManager.GetHistoryCols(SessionManager.CurrentUserId);
            visitedforms.DataSource = dt;

            // Μετονομάζουμε τις επικεφαλίδες στα νέα μας πεδία
            if (visitedforms.Columns.Contains("Form_Name"))
            {
                visitedforms.Columns["Form_Name"].HeaderText = "Ενέργεια";
            }
            if (visitedforms.Columns.Contains("Event_Title"))
            {
                visitedforms.Columns["Event_Title"].HeaderText = "Σχετική Εκδήλωση";
            }
            if (visitedforms.Columns.Contains("Visited_on"))
            {
                visitedforms.Columns["Visited_on"].HeaderText = "Ημερομηνία & Ώρα";
            }

            // Απλώνουμε τις στήλες ομοιόμορφα
            visitedforms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }


        // ΚΟΥΜΠΙ: Καθαρισμός Ιστορικού
        private void button4_Click(object sender, EventArgs e)
        {
            // Αν είναι ήδη άδειο, μην κάνεις τίποτα
            if (visitedforms.Rows.Count == 0)
            {
                MessageBox.Show("Το ιστορικό σας είναι ήδη άδειο.", "Ενημέρωση", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Επιβεβαίωση διαγραφής από τον χρήστη
            var confirmResult = MessageBox.Show("Είστε σίγουροι ότι θέλετε να διαγράψετε όλο το ιστορικό πλοήγησής σας;",
                                             "Επιβεβαίωση Διαγραφής", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirmResult == DialogResult.Yes)
            {
                DatabaseManager.ClearHistory(SessionManager.CurrentUserId); // Διαγραφή από DB
                LoadHistory(); // Ξαναφορτώνει τον πίνακα (ο οποίος τώρα θα είναι άδειος)
                MessageBox.Show("Το ιστορικό καθαρίστηκε επιτυχώς!", "Επιτυχία", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {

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

        // Για τις βοηθητικές φόρμες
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

        }

        private void βοήθειαToolStripMenuItem_Click(object sender, EventArgs e)
        {

            HelpForm help = new HelpForm();
            help.ShowDialog();
        }
    }
}
