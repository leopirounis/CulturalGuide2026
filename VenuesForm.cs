using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CulturalGuide2026
{
    public partial class VenuesForm : Form

    {
        private Events parent;
        public VenuesForm()
        {
            InitializeComponent();
        }
        public VenuesForm(Events parentForm, int tabIndex)
        {
            InitializeComponent();
            parent = parentForm;
            venuetabs.SelectedIndex = tabIndex;
        }

        public void SelectedTab(int index)
        {
            venuetabs.SelectedIndex = index;

        }

        //Αντιστοιχία κουμπιών με τα tabs (υπάρχει tabControl που δεν είναι ορατό)
        private void buttonnk_Click(object sender, EventArgs e)
        {
            venuetabs.SelectedIndex = 0;
        }

        private void buttonnh_Click(object sender, EventArgs e)
        {
            venuetabs.SelectedIndex = 1;
        }

        private void buttonbeth_Click(object sender, EventArgs e)
        {
            venuetabs.SelectedIndex = 2;
        }

        private void buttoncinema_Click(object sender, EventArgs e)
        {
            venuetabs.SelectedIndex = 3;
        }

        //Πρόσβαση στην φόρμα about
        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var abt = new AboutForm();
            abt.Show();
            this.Close();
        }

        //Κλείνουμε την εφαρμογή 
        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        //αντιστηχία ονομάτων με tabs

        private string GetVenuename(int index)
        {
            switch (index)
            {
                case 0: return "Κηποθέατρο Νίκος Καζαντζάκης";
                case 1: return "Κηποθέατρο Μάνος Χατζιδάκις";
                case 2: return "Ανοικτό Θέατρο Μίκης Θεοδωράκης (Πύλη Βηθλεέμ)";
                case 3: return "Θερινός Κινηματογράφος Βηθλεέμ";
                default: return null;

            }

        }


        private void button1_Click(object sender, EventArgs e)
        {
            string venuename = GetVenuename(venuetabs.SelectedIndex);
            if (parent != null)
            {
                parent.preselectVenue(venuename);
                parent.Show();
                parent.BringToFront();
            }
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string venuename = GetVenuename(venuetabs.SelectedIndex);
            if (parent != null)
            {
                parent.preselectVenue(venuename);
                parent.Show();
                parent.BringToFront();
            }
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string venuename = GetVenuename(venuetabs.SelectedIndex);
            if (parent != null)
            {
                parent.preselectVenue(venuename);
                parent.Show();
                parent.BringToFront();
            }
            this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string venuename = GetVenuename(venuetabs.SelectedIndex);
            if (parent != null)
            {
                parent.preselectVenue(venuename);
                parent.Show();
                parent.BringToFront();
            }
            this.Close();
        }

    }
}
