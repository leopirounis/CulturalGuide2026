namespace CulturalGuide2026
{
    partial class HistoryForm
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
            menuStrip1 = new MenuStrip();
            βοήθειαToolStripMenuItem = new ToolStripMenuItem();
            visitedforms = new DataGridView();
            ExitBtn = new Button();
            button4 = new Button();
            historypanel = new Panel();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)visitedforms).BeginInit();
            historypanel.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Font = new Font("Microsoft Sans Serif", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 161);
            menuStrip1.ImageScalingSize = new Size(32, 32);
            menuStrip1.Items.AddRange(new ToolStripItem[] { βοήθειαToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(4, 1, 0, 1);
            menuStrip1.Size = new Size(654, 26);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // βοήθειαToolStripMenuItem
            // 
            βοήθειαToolStripMenuItem.Name = "βοήθειαToolStripMenuItem";
            βοήθειαToolStripMenuItem.Size = new Size(62, 24);
            βοήθειαToolStripMenuItem.Text = "Help";
            βοήθειαToolStripMenuItem.Click += βοήθειαToolStripMenuItem_Click;
            // 
            // visitedforms
            // 
            visitedforms.AllowUserToAddRows = false;
            visitedforms.AllowUserToDeleteRows = false;
            visitedforms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            visitedforms.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            visitedforms.Dock = DockStyle.Fill;
            visitedforms.Location = new Point(0, 26);
            visitedforms.Margin = new Padding(2);
            visitedforms.Name = "visitedforms";
            visitedforms.RowHeadersWidth = 82;
            visitedforms.Size = new Size(654, 261);
            visitedforms.TabIndex = 3;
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
            ExitBtn.Location = new Point(549, 15);
            ExitBtn.Margin = new Padding(2);
            ExitBtn.Name = "ExitBtn";
            ExitBtn.Size = new Size(84, 32);
            ExitBtn.TabIndex = 2;
            ExitBtn.Text = "Έξοδος";
            ExitBtn.UseVisualStyleBackColor = false;
            ExitBtn.Click += ExitBtn_Click;
            // 
            // button4
            // 
            button4.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            button4.AutoSize = true;
            button4.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            button4.Font = new Font("Microsoft Sans Serif", 10.875F);
            button4.ForeColor = Color.DarkGoldenrod;
            button4.Location = new Point(7, 13);
            button4.Margin = new Padding(2);
            button4.Name = "button4";
            button4.Padding = new Padding(6, 0, 6, 0);
            button4.Size = new Size(224, 34);
            button4.TabIndex = 9;
            button4.Text = "Καθαρισμός Ιστορικού";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // historypanel
            // 
            historypanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            historypanel.Controls.Add(button4);
            historypanel.Controls.Add(ExitBtn);
            historypanel.Dock = DockStyle.Bottom;
            historypanel.Location = new Point(0, 287);
            historypanel.Margin = new Padding(2);
            historypanel.Name = "historypanel";
            historypanel.Size = new Size(654, 54);
            historypanel.TabIndex = 1;
            // 
            // HistoryForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(654, 341);
            Controls.Add(visitedforms);
            Controls.Add(historypanel);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(2);
            Name = "HistoryForm";
            Text = "Ιστορικό Πλοήγησης";
            Load += HistoryForm_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)visitedforms).EndInit();
            historypanel.ResumeLayout(false);
            historypanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem βοήθειαToolStripMenuItem;
        private DataGridView visitedforms;
        private Button ExitBtn;
        private Button button4;
        private Panel historypanel;
    }
}