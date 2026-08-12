namespace CulturalGuide2026
{
    partial class LoginForm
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
            loginImage = new PictureBox();
            label1 = new Label();
            subtitle2 = new Label();
            Username = new Label();
            Password = new Label();
            User_textBox = new TextBox();
            Psswrd_textBox = new TextBox();
            login = new Button();
            returntoStart = new Button();
            ((System.ComponentModel.ISupportInitialize)loginImage).BeginInit();
            SuspendLayout();
            // 
            // loginImage
            // 
            loginImage.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            loginImage.Image = Properties.Resources.loginImange;
            loginImage.Location = new Point(446, 31);
            loginImage.Name = "loginImage";
            loginImage.Size = new Size(125, 117);
            loginImage.SizeMode = PictureBoxSizeMode.StretchImage;
            loginImage.TabIndex = 0;
            loginImage.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(469, 218);
            label1.Name = "label1";
            label1.Size = new Size(0, 32);
            label1.TabIndex = 1;
            // 
            // subtitle2
            // 
            subtitle2.BackColor = Color.Transparent;
            subtitle2.Font = new Font("Manrope SemiBold", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 161);
            subtitle2.ForeColor = Color.DimGray;
            subtitle2.Location = new Point(266, 151);
            subtitle2.Name = "subtitle2";
            subtitle2.Size = new Size(512, 231);
            subtitle2.TabIndex = 3;
            subtitle2.Text = "Καλώς ήλθατε στον ψηφιακό πολιτιστικό οδηγό σας";
            subtitle2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Username
            // 
            Username.AutoSize = true;
            Username.Font = new Font("Manrope Medium", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Username.ForeColor = Color.DarkGoldenrod;
            Username.Location = new Point(425, 345);
            Username.Name = "Username";
            Username.Size = new Size(146, 37);
            Username.TabIndex = 4;
            Username.Text = "Username";
            // 
            // Password
            // 
            Password.AutoSize = true;
            Password.Font = new Font("Manrope Medium", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Password.ForeColor = Color.DarkGoldenrod;
            Password.Location = new Point(425, 471);
            Password.Name = "Password";
            Password.Size = new Size(137, 37);
            Password.TabIndex = 5;
            Password.Text = "Password";
            // 
            // User_textBox
            // 
            User_textBox.Location = new Point(356, 398);
            User_textBox.Name = "User_textBox";
            User_textBox.PlaceholderText = "Όνομα Χρήστη";
            User_textBox.Size = new Size(314, 39);
            User_textBox.TabIndex = 6;
            // 
            // Psswrd_textBox
            // 
            Psswrd_textBox.Location = new Point(356, 522);
            Psswrd_textBox.Name = "Psswrd_textBox";
            Psswrd_textBox.PlaceholderText = "Ο κωδικός σας";
            Psswrd_textBox.Size = new Size(314, 39);
            Psswrd_textBox.TabIndex = 7;
            Psswrd_textBox.UseSystemPasswordChar = true;
            // 
            // login
            // 
            login.BackColor = Color.MidnightBlue;
            login.FlatStyle = FlatStyle.System;
            login.Font = new Font("Manrope Medium", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 161);
            login.ForeColor = SystemColors.ButtonFace;
            login.Location = new Point(822, 640);
            login.Name = "login";
            login.Size = new Size(180, 52);
            login.TabIndex = 8;
            login.Text = "Είσοδος";
            login.UseVisualStyleBackColor = false;
            login.Click += login_Click;
            // 
            // returntoStart
            // 
            returntoStart.FlatStyle = FlatStyle.Popup;
            returntoStart.Font = new Font("Manrope Medium", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 161);
            returntoStart.ForeColor = Color.DarkGoldenrod;
            returntoStart.Location = new Point(25, 640);
            returntoStart.Name = "returntoStart";
            returntoStart.Size = new Size(369, 52);
            returntoStart.TabIndex = 9;
            returntoStart.Text = "Επιστροφή στην Αρχική";
            returntoStart.UseVisualStyleBackColor = true;
            returntoStart.Click += returntoStart_Click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FloralWhite;
            ClientSize = new Size(1031, 728);
            Controls.Add(returntoStart);
            Controls.Add(login);
            Controls.Add(Psswrd_textBox);
            Controls.Add(User_textBox);
            Controls.Add(Password);
            Controls.Add(Username);
            Controls.Add(subtitle2);
            Controls.Add(label1);
            Controls.Add(loginImage);
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Σύνδεση Χρήστη";
            ((System.ComponentModel.ISupportInitialize)loginImage).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox loginImage;
        private Label label1;
        private Label subtitle2;
        private Label Username;
        private Label Password;
        private TextBox User_textBox;
        private TextBox Psswrd_textBox;
        private Button login;
        private Button returntoStart;
    }
}