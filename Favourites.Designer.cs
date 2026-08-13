namespace CulturalGuide2026
{
    partial class Favourites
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
            sqliteCommand1 = new Microsoft.Data.Sqlite.SqliteCommand();
            flowfavourites = new FlowLayoutPanel();
            buttonspanel = new Panel();
            AboutBtn = new Button();
            ExitBtn = new Button();
            button4 = new Button();
            buttonspanel.SuspendLayout();
            SuspendLayout();
            // 
            // sqliteCommand1
            // 
            sqliteCommand1.CommandTimeout = 30;
            sqliteCommand1.Connection = null;
            sqliteCommand1.Transaction = null;
            sqliteCommand1.UpdatedRowSource = System.Data.UpdateRowSource.None;
            // 
            // flowfavourites
            // 
            flowfavourites.AutoScroll = true;
            flowfavourites.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowfavourites.Dock = DockStyle.Fill;
            flowfavourites.FlowDirection = FlowDirection.TopDown;
            flowfavourites.Location = new Point(0, 0);
            flowfavourites.Name = "flowfavourites";
            flowfavourites.Size = new Size(1201, 733);
            flowfavourites.TabIndex = 0;
            // 
            // buttonspanel
            // 
            buttonspanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            buttonspanel.BackColor = Color.Ivory;
            buttonspanel.Controls.Add(AboutBtn);
            buttonspanel.Controls.Add(ExitBtn);
            buttonspanel.Controls.Add(button4);
            buttonspanel.Dock = DockStyle.Bottom;
            buttonspanel.Location = new Point(0, 647);
            buttonspanel.Name = "buttonspanel";
            buttonspanel.Size = new Size(1201, 86);
            buttonspanel.TabIndex = 1;
            // 
            // AboutBtn
            // 
            AboutBtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            AboutBtn.BackColor = SystemColors.Info;
            AboutBtn.FlatStyle = FlatStyle.System;
            AboutBtn.Font = new Font("Manrope Medium", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AboutBtn.Image = Properties.Resources.infoButton;
            AboutBtn.ImageAlign = ContentAlignment.MiddleLeft;
            AboutBtn.Location = new Point(848, 24);
            AboutBtn.Name = "AboutBtn";
            AboutBtn.Size = new Size(168, 48);
            AboutBtn.TabIndex = 12;
            AboutBtn.Text = "About";
            AboutBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            AboutBtn.UseVisualStyleBackColor = false;
            AboutBtn.Click += AboutBtn_Click;
            // 
            // ExitBtn
            // 
            ExitBtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            ExitBtn.AutoSize = true;
            ExitBtn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ExitBtn.BackColor = Color.MidnightBlue;
            ExitBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 128, 128);
            ExitBtn.FlatStyle = FlatStyle.Flat;
            ExitBtn.Font = new Font("Manrope Medium", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 161);
            ExitBtn.ForeColor = Color.Transparent;
            ExitBtn.Location = new Point(1039, 25);
            ExitBtn.Name = "ExitBtn";
            ExitBtn.Size = new Size(126, 49);
            ExitBtn.TabIndex = 11;
            ExitBtn.Text = "Έξοδος";
            ExitBtn.UseVisualStyleBackColor = false;
            ExitBtn.Click += ExitBtn_Click;
            // 
            // button4
            // 
            button4.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            button4.AutoSize = true;
            button4.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            button4.Font = new Font("Manrope", 10.875F);
            button4.ForeColor = Color.DarkGoldenrod;
            button4.Location = new Point(26, 24);
            button4.Name = "button4";
            button4.Padding = new Padding(10, 0, 10, 0);
            button4.Size = new Size(392, 50);
            button4.TabIndex = 10;
            button4.Text = "Καθαρισμός Αγαπημένων";
            button4.UseVisualStyleBackColor = true;
            // 
            // Fvourites
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1201, 733);
            Controls.Add(buttonspanel);
            Controls.Add(flowfavourites);
            Name = "Fvourites";
            Text = "Αγαπημένα";
            buttonspanel.ResumeLayout(false);
            buttonspanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Microsoft.Data.Sqlite.SqliteCommand sqliteCommand1;
        private FlowLayoutPanel flowfavourites;
        private Panel buttonspanel;
        private Button button4;
        private Button ExitBtn;
        private Button AboutBtn;
    }
}