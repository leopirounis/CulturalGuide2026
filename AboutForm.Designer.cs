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
            returntoStart = new Button();
            SuspendLayout();
            // 
            // AboutTextBox
            // 
            AboutTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            AboutTextBox.Enabled = false;
            AboutTextBox.Font = new Font("Segoe UI Semibold", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 161);
            AboutTextBox.Location = new Point(0, 0);
            AboutTextBox.Margin = new Padding(2);
            AboutTextBox.Multiline = true;
            AboutTextBox.Name = "AboutTextBox";
            AboutTextBox.ReadOnly = true;
            AboutTextBox.Size = new Size(632, 330);
            AboutTextBox.TabIndex = 0;
            AboutTextBox.Text = resources.GetString("AboutTextBox.Text");
            AboutTextBox.TextAlign = HorizontalAlignment.Center;
            // 
            // returntoStart
            // 
            returntoStart.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            returntoStart.FlatStyle = FlatStyle.Popup;
            returntoStart.Font = new Font("Microsoft Sans Serif", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 161);
            returntoStart.ForeColor = Color.DarkGoldenrod;
            returntoStart.Location = new Point(518, 334);
            returntoStart.Margin = new Padding(2);
            returntoStart.Name = "returntoStart";
            returntoStart.Size = new Size(103, 36);
            returntoStart.TabIndex = 10;
            returntoStart.Text = "Πίσω";
            returntoStart.UseVisualStyleBackColor = true;
            returntoStart.Click += returntoStart_Click;
            // 
            // AboutForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(632, 379);
            Controls.Add(returntoStart);
            Controls.Add(AboutTextBox);
            Margin = new Padding(2);
            Name = "AboutForm";
            Text = "Σχετικά με την εφαρμογή";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox AboutTextBox;
        private Button returntoStart;
    }
}