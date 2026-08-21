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
            Welcome.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Welcome.AutoSize = true;
            Welcome.BackColor = Color.Linen;
            Welcome.BorderStyle = BorderStyle.Fixed3D;
            Welcome.FlatStyle = FlatStyle.Popup;
            Welcome.Font = new Font("Microsoft Sans Serif", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 161);
            Welcome.ForeColor = Color.Tan;
            Welcome.Location = new Point(444, 66);
            Welcome.Name = "Welcome";
            Welcome.Size = new Size(279, 39);
            Welcome.TabIndex = 0;
            Welcome.Text = "Καλώς Ήλθατε  ";
            Welcome.TextAlign = ContentAlignment.TopCenter;
            // 
            // Subtitle
            // 
            Subtitle.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Subtitle.AutoSize = true;
            Subtitle.BackColor = Color.Transparent;
            Subtitle.Font = new Font("Microsoft Sans Serif", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 161);
            Subtitle.ForeColor = Color.Transparent;
            Subtitle.Location = new Point(296, 150);
            Subtitle.Name = "Subtitle";
            Subtitle.Size = new Size(734, 42);
            Subtitle.TabIndex = 1;
            Subtitle.Text = "Πολιτιστικός Οδηγός Ηρακλείου Κρήτης";
            Subtitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // subtitle2
            // 
            subtitle2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            subtitle2.BackColor = Color.Transparent;
            subtitle2.Font = new Font("Microsoft Sans Serif", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 161);
            subtitle2.ForeColor = Color.White;
            subtitle2.Location = new Point(132, 349);
            subtitle2.Name = "subtitle2";
            subtitle2.Size = new Size(879, 177);
            subtitle2.TabIndex = 2;
            subtitle2.Text = "Ανακαλύψτε την τέχνη και τις εκδηλώσειες που διαμορφώνονυν την πολιτιστική ταυτότητα της πόλης μας";
            subtitle2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ContinueAsGuest
            // 
            ContinueAsGuest.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ContinueAsGuest.BackColor = Color.MidnightBlue;
            ContinueAsGuest.FlatStyle = FlatStyle.Popup;
            ContinueAsGuest.Font = new Font("Microsoft Sans Serif", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 161);
            ContinueAsGuest.ForeColor = SystemColors.ButtonFace;
            ContinueAsGuest.Location = new Point(629, 550);
            ContinueAsGuest.Name = "ContinueAsGuest";
            ContinueAsGuest.Size = new Size(351, 59);
            ContinueAsGuest.TabIndex = 3;
            ContinueAsGuest.Text = "Συνέχεια ως Επισκέπτης";
            ContinueAsGuest.UseVisualStyleBackColor = false;
            ContinueAsGuest.Click += ContinueAsGuest_Click;
            // 
            // RegisteredUser
            // 
            RegisteredUser.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            RegisteredUser.BackColor = Color.Snow;
            RegisteredUser.FlatStyle = FlatStyle.Popup;
            RegisteredUser.Font = new Font("Microsoft Sans Serif", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 161);
            RegisteredUser.ForeColor = Color.Black;
            RegisteredUser.Location = new Point(202, 550);
            RegisteredUser.Name = "RegisteredUser";
            RegisteredUser.Size = new Size(362, 59);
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
            WelcomePanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            WelcomePanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            WelcomePanel.Controls.Add(HelpButton);
            WelcomePanel.Controls.Add(Aboutbtn);
            WelcomePanel.Controls.Add(ExitBtn);
            WelcomePanel.FlowDirection = FlowDirection.TopDown;
            WelcomePanel.ForeColor = SystemColors.GrayText;
            WelcomePanel.Location = new Point(0, 0);
            WelcomePanel.Name = "WelcomePanel";
            WelcomePanel.Size = new Size(253, 801);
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
            HelpButton.Font = new Font("Microsoft Sans Serif", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            HelpButton.Location = new Point(0, 0);
            HelpButton.Margin = new Padding(0);
            HelpButton.Name = "HelpButton";
            HelpButton.Size = new Size(244, 66);
            HelpButton.TabIndex = 1;
            HelpButton.Text = "Help";
            HelpButton.UseVisualStyleBackColor = false;
            HelpButton.Click += HelpButton_Click;
            // 
            // Aboutbtn
            // 
            Aboutbtn.AutoSize = true;
            Aboutbtn.FlatAppearance.BorderSize = 0;
            Aboutbtn.FlatAppearance.MouseOverBackColor = Color.Linen;
            Aboutbtn.FlatStyle = FlatStyle.Flat;
            Aboutbtn.Location = new Point(3, 69);
            Aboutbtn.Name = "Aboutbtn";
            Aboutbtn.Size = new Size(237, 67);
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
            ExitBtn.Location = new Point(3, 142);
            ExitBtn.Name = "ExitBtn";
            ExitBtn.Size = new Size(237, 46);
            ExitBtn.TabIndex = 3;
            ExitBtn.Text = "Exit";
            ExitBtn.UseVisualStyleBackColor = false;
            ExitBtn.Click += ExitBtn_Click;
            // 
            // menubtn
            // 
            menubtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            menubtn.BackColor = Color.White;
            menubtn.BackgroundImage = Properties.Resources.menu;
            menubtn.BackgroundImageLayout = ImageLayout.Zoom;
            menubtn.FlatAppearance.BorderSize = 0;
            menubtn.FlatStyle = FlatStyle.Popup;
            menubtn.Location = new Point(0, 0);
            menubtn.Name = "menubtn";
            menubtn.Size = new Size(72, 66);
            menubtn.TabIndex = 11;
            menubtn.UseVisualStyleBackColor = false;
            menubtn.Click += menubtn_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackgroundImage = Properties.Resources.liontariaHer1;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1165, 804);
            Controls.Add(menubtn);
            Controls.Add(WelcomePanel);
            Controls.Add(RegisteredUser);
            Controls.Add(ContinueAsGuest);
            Controls.Add(Subtitle);
            Controls.Add(Welcome);
            Controls.Add(subtitle2);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Πολιτιστικός Οδηγός";
            FormClosed += MainForm_FormClosed;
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
