using Microsoft.VisualBasic.ApplicationServices;
using System.Diagnostics;

namespace CulturalGuide2026
{
    public partial class MainForm : Form
    {
        private string[] images;
        private int index = -1;

        public MainForm()
        {
            InitializeComponent();
            string resourcesPath = Path.Combine(Application.StartupPath, "Resources");

            // Διαβάζει όλα τα αρχεία του φακέλου
            string[] allFiles = Directory.GetFiles(resourcesPath);

            // ΝΕΑ ΛΟΓΙΚΗ: Κρατάει μόνο όσα αρχεία ΔΕΝ ονομάζονται "menu.png"
            images = Array.FindAll(allFiles, file => !Path.GetFileName(file).Equals("menu.png", StringComparison.OrdinalIgnoreCase));

            if (images.Length > 0)
            {
                SlideShow.Start();
            }
            WelcomePanel.Width = 0;
        }



        private void SlideShow_Tick(object sender, EventArgs e)
        {
            index = (index + 1) % images.Length;

            using (var img = Image.FromFile(images[index]))
            {
                var old = BackgroundImage;
                BackgroundImage = new Bitmap(img);
                old?.Dispose();
            }
        }

        private void RegisteredUser_Click(object sender, EventArgs e)
        {
            var login = new LoginForm(this);
            login.Show();
            this.Hide();
        }

        private void menubtn_Click(object sender, EventArgs e)
        {
            if (WelcomePanel.Width == 0)
            {
                WelcomePanel.Width = 150;
            }
            else
            {
                WelcomePanel.Width = 0;
            }
        }

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ContinueAsGuest_Click(object sender, EventArgs e)
        {
            SessionManager.ContinueasGuest();
            var events = new Events(this);
            events.Show();
            this.Hide();
        }

        private void Aboutbtn_Click(object sender, EventArgs e)
        {
            var aboutForm = new AboutForm();
            aboutForm.Show();

        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void HelpButton_Click(object sender, EventArgs e)
        {

            HelpForm help = new HelpForm();
            help.ShowDialog();
        }
    }
}
