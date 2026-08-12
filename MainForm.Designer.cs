namespace CulturalGuide2026
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            Welcome = new Label();
            Subtitle = new Label();
            subtitle2 = new Label();
            ContinueAsGuest = new Button();
            RegisteredUser = new Button();
            SlideShow = new System.Windows.Forms.Timer(components);
            WelcomePanel = new FlowLayoutPanel();
            HelpButton = new Button();
            Aboutbtn = new Button();
            ExitBtn = new Button();
            menubtn = new Button();
            WelcomePanel.SuspendLayout();
            SuspendLayout();
            // 
            // Welcome
            // 
            Welcome.AutoSize = true;
            Welcome.BackColor = Color.Linen;
            Welcome.BorderStyle = BorderStyle.Fixed3D;
            Welcome.FlatStyle = FlatStyle.Popup;
            Welcome.Font = new Font("Manrope SemiBold", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 161);
            Welcome.ForeColor = Color.Tan;
            Welcome.Location = new Point(444, 65);
            Welcome.Name = "Welcome";
            Welcome.Size = new Size(261, 46);
            Welcome.TabIndex = 0;
            Welcome.Text = "Καλώς Ήλθατε  ";
            Welcome.TextAlign = ContentAlignment.TopCenter;
            Welcome.Click += label1_Click;
            // 
            // Subtitle
            // 
            Subtitle.BackColor = Color.Transparent;
            Subtitle.Font = new Font("Manrope ExtraBold", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 161);
            Subtitle.ForeColor = Color.Transparent;
            Subtitle.Location = new Point(295, 150);
            Subtitle.Name = "Subtitle";
            Subtitle.Size = new Size(534, 183);
            Subtitle.TabIndex = 1;
            Subtitle.Text = "Πολιτιστικός Οδηγός Ηρακλείου Κρήτης";
            Subtitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // subtitle2
            // 
            subtitle2.BackColor = Color.Transparent;
            subtitle2.Font = new Font("Manrope SemiBold", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 161);
            subtitle2.ForeColor = Color.Transparent;
            subtitle2.Location = new Point(132, 349);
            subtitle2.Name = "subtitle2";
            subtitle2.Size = new Size(887, 185);
            subtitle2.TabIndex = 2;
            subtitle2.Text = "Ανακαλύψτε την τέχνη και τις εκδηλώσειες που διαμορφώνονυν την πολιτιστική ταυτότητα της πόλης μας";
            subtitle2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ContinueAsGuest
            // 
            ContinueAsGuest.BackColor = Color.MidnightBlue;
            ContinueAsGuest.FlatStyle = FlatStyle.Popup;
            ContinueAsGuest.Font = new Font("Manrope", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 161);
            ContinueAsGuest.ForeColor = SystemColors.ButtonFace;
            ContinueAsGuest.Location = new Point(629, 550);
            ContinueAsGuest.Name = "ContinueAsGuest";
            ContinueAsGuest.Size = new Size(360, 55);
            ContinueAsGuest.TabIndex = 3;
            ContinueAsGuest.Text = "Συνέχεια ως Επισκέπτης";
            ContinueAsGuest.UseVisualStyleBackColor = false;
            ContinueAsGuest.Click += ContinueAsGuest_Click;
            // 
            // RegisteredUser
            // 
            RegisteredUser.BackColor = Color.Snow;
            RegisteredUser.FlatStyle = FlatStyle.Popup;
            RegisteredUser.Font = new Font("Manrope", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 161);
            RegisteredUser.ForeColor = Color.Black;
            RegisteredUser.Location = new Point(201, 550);
            RegisteredUser.Name = "RegisteredUser";
            RegisteredUser.Size = new Size(360, 55);
            RegisteredUser.TabIndex = 4;
            RegisteredUser.Text = "Σύνδεση Μέλους";
            RegisteredUser.UseVisualStyleBackColor = false;
            RegisteredUser.Click += RegisteredUser_Click;
            // 
            // SlideShow
            // 
            SlideShow.Enabled = true;
            SlideShow.Interval = 10000;
            SlideShow.Tick += SlideShow_Tick;
            // 
            // WelcomePanel
            // 
            WelcomePanel.Controls.Add(HelpButton);
            WelcomePanel.Controls.Add(Aboutbtn);
            WelcomePanel.Controls.Add(ExitBtn);
            WelcomePanel.FlowDirection = FlowDirection.TopDown;
            WelcomePanel.ForeColor = SystemColors.GrayText;
            WelcomePanel.Location = new Point(0, 0);
            WelcomePanel.Name = "WelcomePanel";
            WelcomePanel.Size = new Size(289, 812);
            WelcomePanel.TabIndex = 5;
            WelcomePanel.WrapContents = false;
            // 
            // HelpButton
            // 
            HelpButton.AutoSize = true;
            HelpButton.BackColor = SystemColors.Info;
            HelpButton.Dock = DockStyle.Fill;
            HelpButton.FlatAppearance.BorderSize = 0;
            HelpButton.FlatAppearance.MouseOverBackColor = Color.Linen;
            HelpButton.FlatStyle = FlatStyle.Flat;
            HelpButton.Font = new Font("Manrope", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            HelpButton.Location = new Point(0, 0);
            HelpButton.Margin = new Padding(0);
            HelpButton.Name = "HelpButton";
            HelpButton.Size = new Size(243, 49);
            HelpButton.TabIndex = 1;
            HelpButton.Text = "Help";
            HelpButton.UseVisualStyleBackColor = false;
            // 
            // Aboutbtn
            // 
            Aboutbtn.AutoSize = true;
            Aboutbtn.FlatAppearance.BorderSize = 0;
            Aboutbtn.FlatAppearance.MouseOverBackColor = Color.Linen;
            Aboutbtn.FlatStyle = FlatStyle.Flat;
            Aboutbtn.Location = new Point(3, 52);
            Aboutbtn.Name = "Aboutbtn";
            Aboutbtn.Size = new Size(237, 46);
            Aboutbtn.TabIndex = 2;
            Aboutbtn.Text = "About";
            Aboutbtn.UseVisualStyleBackColor = true;
            Aboutbtn.Click += Aboutbtn_Click;
            // 
            // ExitBtn
            // 
            ExitBtn.BackColor = Color.MidnightBlue;
            ExitBtn.FlatAppearance.BorderSize = 0;
            ExitBtn.FlatAppearance.MouseOverBackColor = Color.Linen;
            ExitBtn.FlatStyle = FlatStyle.Flat;
            ExitBtn.ForeColor = Color.Transparent;
            ExitBtn.Location = new Point(3, 104);
            ExitBtn.Name = "ExitBtn";
            ExitBtn.Size = new Size(237, 46);
            ExitBtn.TabIndex = 3;
            ExitBtn.Text = "Exit";
            ExitBtn.UseVisualStyleBackColor = false;
            ExitBtn.Click += ExitBtn_Click;
            // 
            // menubtn
            // 
            menubtn.BackColor = Color.White;
            menubtn.FlatAppearance.BorderSize = 0;
            menubtn.FlatStyle = FlatStyle.Popup;
            menubtn.Image = Properties.Resources.menu;
            menubtn.Location = new Point(10, 10);
            menubtn.Name = "menubtn";
            menubtn.Size = new Size(72, 68);
            menubtn.TabIndex = 6;
            menubtn.UseVisualStyleBackColor = false;
            menubtn.Click += menubtn_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.liontariaHer1;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1174, 812);
            Controls.Add(menubtn);
            Controls.Add(WelcomePanel);
            Controls.Add(RegisteredUser);
            Controls.Add(ContinueAsGuest);
            Controls.Add(subtitle2);
            Controls.Add(Subtitle);
            Controls.Add(Welcome);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Πολιτιστικός Οδηγός";
            WelcomePanel.ResumeLayout(false);
            WelcomePanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Welcome;
        private Label Subtitle;
        private Label subtitle2;
        private Button ContinueAsGuest;
        private Button RegisteredUser;
        private System.Windows.Forms.Timer SlideShow;
        private FlowLayoutPanel WelcomePanel;
        private Button HelpButton;
        private Button Aboutbtn;
        private Button ExitBtn;
        private Button menubtn;
    }
}
