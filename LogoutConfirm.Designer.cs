namespace CulturalGuide2026
{
    partial class LogoutConfirm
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
            logoutconf = new TextBox();
            LogoutBtn = new Button();
            CancelBtn = new Button();
            SuspendLayout();
            // 
            // logoutconf
            // 
            logoutconf.BorderStyle = BorderStyle.None;
            logoutconf.Font = new Font("Microsoft Sans Serif", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 161);
            logoutconf.ForeColor = SystemColors.Desktop;
            logoutconf.Location = new Point(7, 107);
            logoutconf.Margin = new Padding(2, 2, 2, 2);
            logoutconf.Multiline = true;
            logoutconf.Name = "logoutconf";
            logoutconf.ReadOnly = true;
            logoutconf.Size = new Size(474, 44);
            logoutconf.TabIndex = 0;
            logoutconf.Text = "Θέλετε να εξέλθετε από την Εφαρμογή; ";
            logoutconf.TextAlign = HorizontalAlignment.Center;
            // 
            // LogoutBtn
            // 
            LogoutBtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            LogoutBtn.BackColor = Color.MidnightBlue;
            LogoutBtn.FlatAppearance.BorderSize = 0;
            LogoutBtn.FlatAppearance.MouseOverBackColor = Color.Linen;
            LogoutBtn.FlatStyle = FlatStyle.Flat;
            LogoutBtn.ForeColor = Color.Transparent;
            LogoutBtn.Location = new Point(327, 238);
            LogoutBtn.Margin = new Padding(2, 2, 2, 2);
            LogoutBtn.Name = "LogoutBtn";
            LogoutBtn.Size = new Size(146, 29);
            LogoutBtn.TabIndex = 4;
            LogoutBtn.Text = "Logout";
            LogoutBtn.UseVisualStyleBackColor = false;
            LogoutBtn.Click += LogoutBtn_Click;
            // 
            // CancelBtn
            // 
            CancelBtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            CancelBtn.BackColor = Color.Snow;
            CancelBtn.FlatStyle = FlatStyle.Popup;
            CancelBtn.Font = new Font("Microsoft Sans Serif", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 161);
            CancelBtn.ForeColor = Color.Black;
            CancelBtn.Location = new Point(7, 232);
            CancelBtn.Margin = new Padding(2, 2, 2, 2);
            CancelBtn.Name = "CancelBtn";
            CancelBtn.Size = new Size(222, 34);
            CancelBtn.TabIndex = 5;
            CancelBtn.Text = "Cancel";
            CancelBtn.UseVisualStyleBackColor = false;
            CancelBtn.Click += CancelBtn_Click;
            // 
            // LogoutConfirm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.None;
            ClientSize = new Size(492, 281);
            Controls.Add(CancelBtn);
            Controls.Add(LogoutBtn);
            Controls.Add(logoutconf);
            Margin = new Padding(2, 2, 2, 2);
            Name = "LogoutConfirm";
            Text = "LogoutConfirm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox logoutconf;
        private Button LogoutBtn;
        private Button CancelBtn;
    }
}