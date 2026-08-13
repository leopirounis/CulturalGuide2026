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
        }

        private void clearfavourites_Click(object sender, EventArgs e)
        {

        }
        private Panel CreateFavouritesCard(string title, string venues, string time, string date, string description)
        {

            //panel design 
            Panel card = new Panel();
            card.Width = 350;
            card.Height = 160;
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
            Button btnremove = new Button();
            btnremove.Text = "Αφαίρεση";
            btnremove.Font = cardFont;
            btnremove.AutoSize = true;
            btnremove.BackColor = Color.AntiqueWhite;
            btnremove.Click += (sender, e) =>
            {
                flowfavourites.Controls.Remove(card);
            };
            card.Controls.Add(btnremove);

            labels[1].Top = labels[0].Bottom + 5;
            labels[2].Top = labels[1].Bottom + 5;
            labels[3].Top = labels[2].Bottom + 5;
            btnremove.Top = labels[3].Bottom + 10;

            return card;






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
