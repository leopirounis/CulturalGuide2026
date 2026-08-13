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
            clearfavourites = new Button();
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
            flowfavourites.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flowfavourites.AutoScroll = true;
            flowfavourites.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowfavourites.FlowDirection = FlowDirection.TopDown;
            flowfavourites.Location = new Point(0, 0);
            flowfavourites.Margin = new Padding(2);
            flowfavourites.Name = "flowfavourites";
            flowfavourites.Size = new Size(533, 454);
            flowfavourites.TabIndex = 0;
            flowfavourites.WrapContents = false;
            // 
            // buttonspanel
            // 
            buttonspanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            buttonspanel.BackColor = Color.Ivory;
            buttonspanel.Controls.Add(AboutBtn);
            buttonspanel.Controls.Add(ExitBtn);
            buttonspanel.Controls.Add(clearfavourites);
            buttonspanel.Dock = DockStyle.Bottom;
            buttonspanel.Location = new Point(0, 458);
            buttonspanel.Margin = new Padding(2);
            buttonspanel.Name = "buttonspanel";
            buttonspanel.Size = new Size(533, 54);
            buttonspanel.TabIndex = 1;
            // 
            // AboutBtn
            // 
            AboutBtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            AboutBtn.BackColor = SystemColors.Info;
            AboutBtn.FlatStyle = FlatStyle.System;
            AboutBtn.Font = new Font("Microsoft Sans Serif", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AboutBtn.Image = Properties.Resources.infoButton;
            AboutBtn.ImageAlign = ContentAlignment.MiddleLeft;
            AboutBtn.Location = new Point(316, 15);
            AboutBtn.Margin = new Padding(2);
            AboutBtn.Name = "AboutBtn";
            AboutBtn.Size = new Size(103, 30);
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
            ExitBtn.Font = new Font("Microsoft Sans Serif", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 161);
            ExitBtn.ForeColor = Color.Transparent;
            ExitBtn.Location = new Point(427, 14);
            ExitBtn.Margin = new Padding(2);
            ExitBtn.Name = "ExitBtn";
            ExitBtn.Size = new Size(84, 32);
            ExitBtn.TabIndex = 11;
            ExitBtn.Text = "Έξοδος";
            ExitBtn.UseVisualStyleBackColor = false;
            ExitBtn.Click += ExitBtn_Click;
            // 
            // clearfavourites
            // 
            clearfavourites.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            clearfavourites.AutoSize = true;
            clearfavourites.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            clearfavourites.Font = new Font("Microsoft Sans Serif", 10.875F);
            clearfavourites.ForeColor = Color.DarkGoldenrod;
            clearfavourites.Location = new Point(16, 12);
            clearfavourites.Margin = new Padding(2);
            clearfavourites.Name = "clearfavourites";
            clearfavourites.Padding = new Padding(6, 0, 6, 0);
            clearfavourites.Size = new Size(251, 34);
            clearfavourites.TabIndex = 10;
            clearfavourites.Text = "Καθαρισμός Αγαπημένων";
            clearfavourites.UseVisualStyleBackColor = true;
            clearfavourites.Click += clearfavourites_Click;
            // 
            // Favourites
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(533, 512);
            Controls.Add(buttonspanel);
            Controls.Add(flowfavourites);
            Margin = new Padding(2);
            Name = "Favourites";
            Text = "Αγαπημένα";
            buttonspanel.ResumeLayout(false);
            buttonspanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Microsoft.Data.Sqlite.SqliteCommand sqliteCommand1;
        private FlowLayoutPanel flowfavourites;
        private Panel buttonspanel;
        private Button ExitBtn;
        private Button AboutBtn;
        private Button clearfavourites;
    }
}