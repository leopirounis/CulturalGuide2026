using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CulturalGuide2026
{
    public partial class LogoutConfirm : Form
    {
        public bool UserConfirmed { get; set; }

        public LogoutConfirm()
        {
            InitializeComponent();
        }
        private void LogoutBtn_Click(object sender, EventArgs e)
        {
            UserConfirmed = true;

            this.Close();
        }

        private void CancelBtn_Click(object sender, EventArgs e)
        {
            UserConfirmed = false;
            this.Close();
        }
    }
}
