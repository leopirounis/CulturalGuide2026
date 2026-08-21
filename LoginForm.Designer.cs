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
            loginImage.Location = new Point(276, 34);
            loginImage.Margin = new Padding(2);
            loginImage.Name = "loginImage";
            loginImage.Size = new Size(77, 73);
            loginImage.SizeMode = PictureBoxSizeMode.Zoom;
            loginImage.TabIndex = 0;
            loginImage.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(289, 136);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(0, 20);
            label1.TabIndex = 1;
            // 
            // subtitle2
            // 
            subtitle2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            subtitle2.AutoSize = true;
            subtitle2.BackColor = Color.Transparent;
            subtitle2.Font = new Font("Microsoft Sans Serif", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 161);
            subtitle2.ForeColor = Color.DimGray;
            subtitle2.Location = new Point(107, 156);
            subtitle2.Margin = new Padding(2, 0, 2, 0);
            subtitle2.Name = "subtitle2";
            subtitle2.Size = new Size(437, 20);
            subtitle2.TabIndex = 3;
            subtitle2.Text = "Καλώς ήλθατε στον ψηφιακό πολιτιστικό οδηγό σας";
            subtitle2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Username
            // 
            Username.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            Username.AutoSize = true;
            Username.Font = new Font("Microsoft Sans Serif", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Username.ForeColor = Color.DarkGoldenrod;
            Username.Location = new Point(262, 216);
            Username.Margin = new Padding(2, 0, 2, 0);
            Username.Name = "Username";
            Username.Size = new Size(94, 20);
            Username.TabIndex = 4;
            Username.Text = "Username";
            // 
            // Password
            // 
            Password.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            Password.AutoSize = true;
            Password.Font = new Font("Microsoft Sans Serif", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Password.ForeColor = Color.DarkGoldenrod;
            Password.Location = new Point(262, 294);
            Password.Margin = new Padding(2, 0, 2, 0);
            Password.Name = "Password";
            Password.Size = new Size(91, 20);
            Password.TabIndex = 5;
            Password.Text = "Password";
            // 
            // User_textBox
            // 
            User_textBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            User_textBox.Location = new Point(219, 249);
            User_textBox.Margin = new Padding(2);
            User_textBox.Name = "User_textBox";
            User_textBox.PlaceholderText = "Όνομα Χρήστη";
            User_textBox.Size = new Size(195, 27);
            User_textBox.TabIndex = 6;
            // 
            // Psswrd_textBox
            // 
            Psswrd_textBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            Psswrd_textBox.Location = new Point(219, 326);
            Psswrd_textBox.Margin = new Padding(2);
            Psswrd_textBox.Name = "Psswrd_textBox";
            Psswrd_textBox.PlaceholderText = "Ο κωδικός σας";
            Psswrd_textBox.Size = new Size(195, 27);
            Psswrd_textBox.TabIndex = 7;
            Psswrd_textBox.UseSystemPasswordChar = true;
            // 
            // login
            // 
            login.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            login.BackColor = Color.MidnightBlue;
            login.FlatStyle = FlatStyle.System;
            login.Font = new Font("Microsoft Sans Serif", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 161);
            login.ForeColor = SystemColors.ButtonFace;
            login.Location = new Point(506, 400);
            login.Margin = new Padding(2);
            login.Name = "login";
            login.Size = new Size(111, 32);
            login.TabIndex = 8;
            login.Text = "Είσοδος";
            login.UseVisualStyleBackColor = false;
            login.Click += login_Click;
            // 
            // returntoStart
            // 
            returntoStart.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            returntoStart.FlatStyle = FlatStyle.Popup;
            returntoStart.Font = new Font("Microsoft Sans Serif", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 161);
            returntoStart.ForeColor = Color.DarkGoldenrod;
            returntoStart.Location = new Point(15, 400);
            returntoStart.Margin = new Padding(2);
            returntoStart.Name = "returntoStart";
            returntoStart.Size = new Size(227, 32);
            returntoStart.TabIndex = 9;
            returntoStart.Text = "Επιστροφή στην Αρχική";
            returntoStart.UseVisualStyleBackColor = true;
            returntoStart.Click += returntoStart_Click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FloralWhite;
            ClientSize = new Size(634, 455);
            Controls.Add(returntoStart);
            Controls.Add(login);
            Controls.Add(Psswrd_textBox);
            Controls.Add(User_textBox);
            Controls.Add(Password);
            Controls.Add(Username);
            Controls.Add(subtitle2);
            Controls.Add(label1);
            Controls.Add(loginImage);
            Margin = new Padding(2);
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Σύνδεση Χρήστη";
            FormClosed += LoginForm_FormClosed;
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