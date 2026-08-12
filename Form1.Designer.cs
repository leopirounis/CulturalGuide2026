namespace CulturalGuide2026
{
    partial class AboutForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AboutForm));
            AboutTextBox = new TextBox();
            exitbtn = new Button();
            returntoStart = new Button();
            SuspendLayout();
            // 
            // AboutTextBox
            // 
            AboutTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            AboutTextBox.Enabled = false;
            AboutTextBox.Font = new Font("Segoe UI Semibold", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 161);
            AboutTextBox.Location = new Point(0, 0);
            AboutTextBox.Multiline = true;
            AboutTextBox.Name = "AboutTextBox";
            AboutTextBox.ReadOnly = true;
            AboutTextBox.Size = new Size(1024, 525);
            AboutTextBox.TabIndex = 0;
            AboutTextBox.Text = resources.GetString("AboutTextBox.Text");
            AboutTextBox.TextAlign = HorizontalAlignment.Center;
            // 
            // exitbtn
            // 
            exitbtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            exitbtn.BackColor = Color.MidnightBlue;
            exitbtn.Font = new Font("Manrope Medium", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            exitbtn.ForeColor = Color.Transparent;
            exitbtn.Location = new Point(833, 531);
            exitbtn.Name = "exitbtn";
            exitbtn.Size = new Size(172, 64);
            exitbtn.TabIndex = 1;
            exitbtn.Text = "Exit";
            exitbtn.UseVisualStyleBackColor = false;
            exitbtn.Click += exitbtn_Click;
            // 
            // returntoStart
            // 
            returntoStart.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            returntoStart.FlatStyle = FlatStyle.Popup;
            returntoStart.Font = new Font("Manrope Medium", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 161);
            returntoStart.ForeColor = Color.DarkGoldenrod;
            returntoStart.Location = new Point(22, 538);
            returntoStart.Name = "returntoStart";
            returntoStart.Size = new Size(167, 57);
            returntoStart.TabIndex = 10;
            returntoStart.Text = "Πίσω";
            returntoStart.UseVisualStyleBackColor = true;
            returntoStart.Click += returntoStart_Click;
            // 
            // AboutForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1027, 607);
            Controls.Add(returntoStart);
            Controls.Add(exitbtn);
            Controls.Add(AboutTextBox);
            Name = "AboutForm";
            Text = "Σχετικά με την εφαρμογή";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox AboutTextBox;
        private Button exitbtn;
        private Button returntoStart;
    }
}