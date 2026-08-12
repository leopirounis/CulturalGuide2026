namespace CulturalGuide2026
{
    partial class Events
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
            AboutBtn = new Button();
            ExitBtn = new Button();
            EventsmenuStrip1 = new MenuStrip();
            toolStripTextBox1 = new ToolStripTextBox();
            αρχικήΣελίδαToolStripMenuItem = new ToolStripMenuItem();
            εκδηλώσειςToolStripMenuItem = new ToolStripMenuItem();
            όλεςΟιΕκδηλώσειςToolStripMenuItem = new ToolStripMenuItem();
            προσεχώςToolStripMenuItem = new ToolStripMenuItem();
            αναζήτησηΕκδηλώσεωνToolStripMenuItem = new ToolStripMenuItem();
            πολιτιστικοίΧώροιToolStripMenuItem = new ToolStripMenuItem();
            κηποθέατροΝΚαζαντζάκηςToolStripMenuItem = new ToolStripMenuItem();
            κηποθέατροΜάνοςΧατζιδάκηςToolStripMenuItem = new ToolStripMenuItem();
            πύληΒηθλεέμToolStripMenuItem = new ToolStripMenuItem();
            θερινόςΚινηματογράφοςΒηθλεέμToolStripMenuItem = new ToolStripMenuItem();
            αγαπημέναToolStripMenuItem = new ToolStripMenuItem();
            ιστορικόToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem3 = new ToolStripMenuItem();
            panel1 = new Panel();
            LoginBtn = new Button();
            searchPanel = new Panel();
            Searchbtn = new Button();
            textBox1 = new TextBox();
            monthCalendar1 = new MonthCalendar();
            label4 = new Label();
            comboBox2 = new ComboBox();
            comboBox1 = new ComboBox();
            label3 = new Label();
            label2 = new Label();
            category_label = new Label();
            label1 = new Label();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            tomorrowsevents = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            todaysEvents = new DataGridView();
            today_Title = new DataGridViewTextBoxColumn();
            today_time = new DataGridViewTextBoxColumn();
            todayVenue = new DataGridViewTextBoxColumn();
            label6 = new Label();
            label5 = new Label();
            tabPage2 = new TabPage();
            SearchResults = new DataGridView();
            checkBox1 = new CheckBox();
            EventsmenuStrip1.SuspendLayout();
            panel1.SuspendLayout();
            searchPanel.SuspendLayout();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tomorrowsevents).BeginInit();
            ((System.ComponentModel.ISupportInitialize)todaysEvents).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)SearchResults).BeginInit();
            SuspendLayout();
            // 
            // AboutBtn
            // 
            AboutBtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            AboutBtn.BackColor = SystemColors.Info;
            AboutBtn.FlatStyle = FlatStyle.System;
            AboutBtn.Font = new Font("Manrope Medium", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AboutBtn.Image = Properties.Resources.infoButton;
            AboutBtn.ImageAlign = ContentAlignment.MiddleLeft;
            AboutBtn.Location = new Point(1203, 14);
            AboutBtn.Name = "AboutBtn";
            AboutBtn.Size = new Size(168, 48);
            AboutBtn.TabIndex = 0;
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
            ExitBtn.Location = new Point(1394, 14);
            ExitBtn.Name = "ExitBtn";
            ExitBtn.Size = new Size(126, 49);
            ExitBtn.TabIndex = 1;
            ExitBtn.Text = "Έξοδος";
            ExitBtn.UseVisualStyleBackColor = false;
            ExitBtn.Click += ExitBtn_Click;
            // 
            // EventsmenuStrip1
            // 
            EventsmenuStrip1.AllowClickThrough = true;
            EventsmenuStrip1.AutoSize = false;
            EventsmenuStrip1.BackColor = Color.Transparent;
            EventsmenuStrip1.Font = new Font("Manrope SemiBold", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 161);
            EventsmenuStrip1.ImageScalingSize = new Size(32, 32);
            EventsmenuStrip1.Items.AddRange(new ToolStripItem[] { toolStripTextBox1, αρχικήΣελίδαToolStripMenuItem, εκδηλώσειςToolStripMenuItem, πολιτιστικοίΧώροιToolStripMenuItem, αγαπημέναToolStripMenuItem, ιστορικόToolStripMenuItem, toolStripMenuItem3 });
            EventsmenuStrip1.Location = new Point(0, 0);
            EventsmenuStrip1.Name = "EventsmenuStrip1";
            EventsmenuStrip1.Size = new Size(1561, 48);
            EventsmenuStrip1.TabIndex = 2;
            EventsmenuStrip1.Text = "menuStrip1";
            // 
            // toolStripTextBox1
            // 
            toolStripTextBox1.Name = "toolStripTextBox1";
            toolStripTextBox1.ReadOnly = true;
            toolStripTextBox1.Size = new Size(350, 44);
            toolStripTextBox1.Text = "Φεστιβάλ Ηράκλειου 2026";
            toolStripTextBox1.Click += toolStripTextBox1_Click;
            // 
            // αρχικήΣελίδαToolStripMenuItem
            // 
            αρχικήΣελίδαToolStripMenuItem.Name = "αρχικήΣελίδαToolStripMenuItem";
            αρχικήΣελίδαToolStripMenuItem.Size = new Size(224, 44);
            αρχικήΣελίδαToolStripMenuItem.Text = "Αρχική Σελίδα";
            αρχικήΣελίδαToolStripMenuItem.Click += αρχικήΣελίδαToolStripMenuItem_Click;
            // 
            // εκδηλώσειςToolStripMenuItem
            // 
            εκδηλώσειςToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { όλεςΟιΕκδηλώσειςToolStripMenuItem, προσεχώςToolStripMenuItem, αναζήτησηΕκδηλώσεωνToolStripMenuItem });
            εκδηλώσειςToolStripMenuItem.Name = "εκδηλώσειςToolStripMenuItem";
            εκδηλώσειςToolStripMenuItem.Size = new Size(193, 44);
            εκδηλώσειςToolStripMenuItem.Text = "Εκδηλώσεις";
            // 
            // όλεςΟιΕκδηλώσειςToolStripMenuItem
            // 
            όλεςΟιΕκδηλώσειςToolStripMenuItem.Name = "όλεςΟιΕκδηλώσειςToolStripMenuItem";
            όλεςΟιΕκδηλώσειςToolStripMenuItem.Size = new Size(471, 46);
            όλεςΟιΕκδηλώσειςToolStripMenuItem.Text = "Όλες οι Εκδηλώσεις";
            // 
            // προσεχώςToolStripMenuItem
            // 
            προσεχώςToolStripMenuItem.Name = "προσεχώςToolStripMenuItem";
            προσεχώςToolStripMenuItem.Size = new Size(471, 46);
            προσεχώςToolStripMenuItem.Text = "Προσεχώς";
            προσεχώςToolStripMenuItem.Click += προσεχώςToolStripMenuItem_Click;
            // 
            // αναζήτησηΕκδηλώσεωνToolStripMenuItem
            // 
            αναζήτησηΕκδηλώσεωνToolStripMenuItem.Name = "αναζήτησηΕκδηλώσεωνToolStripMenuItem";
            αναζήτησηΕκδηλώσεωνToolStripMenuItem.Size = new Size(471, 46);
            αναζήτησηΕκδηλώσεωνToolStripMenuItem.Text = "Αναζήτηση Εκδηλώσεων";
            αναζήτησηΕκδηλώσεωνToolStripMenuItem.Click += αναζήτησηΕκδηλώσεωνToolStripMenuItem_Click;
            // 
            // πολιτιστικοίΧώροιToolStripMenuItem
            // 
            πολιτιστικοίΧώροιToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { κηποθέατροΝΚαζαντζάκηςToolStripMenuItem, κηποθέατροΜάνοςΧατζιδάκηςToolStripMenuItem, πύληΒηθλεέμToolStripMenuItem, θερινόςΚινηματογράφοςΒηθλεέμToolStripMenuItem });
            πολιτιστικοίΧώροιToolStripMenuItem.Name = "πολιτιστικοίΧώροιToolStripMenuItem";
            πολιτιστικοίΧώροιToolStripMenuItem.Size = new Size(295, 44);
            πολιτιστικοίΧώροιToolStripMenuItem.Text = "Πολιτιστικοί Χώροι";
            // 
            // κηποθέατροΝΚαζαντζάκηςToolStripMenuItem
            // 
            κηποθέατροΝΚαζαντζάκηςToolStripMenuItem.Name = "κηποθέατροΝΚαζαντζάκηςToolStripMenuItem";
            κηποθέατροΝΚαζαντζάκηςToolStripMenuItem.Size = new Size(608, 46);
            κηποθέατροΝΚαζαντζάκηςToolStripMenuItem.Text = "Κηποθέατρο Ν. Καζαντζάκης";
            κηποθέατροΝΚαζαντζάκηςToolStripMenuItem.Click += κηποθέατροΝΚαζαντζάκηςToolStripMenuItem_Click;
            // 
            // κηποθέατροΜάνοςΧατζιδάκηςToolStripMenuItem
            // 
            κηποθέατροΜάνοςΧατζιδάκηςToolStripMenuItem.Name = "κηποθέατροΜάνοςΧατζιδάκηςToolStripMenuItem";
            κηποθέατροΜάνοςΧατζιδάκηςToolStripMenuItem.Size = new Size(608, 46);
            κηποθέατροΜάνοςΧατζιδάκηςToolStripMenuItem.Text = "Κηποθέατρο Μάνος Χατζιδάκης";
            κηποθέατροΜάνοςΧατζιδάκηςToolStripMenuItem.Click += κηποθέατροΜάνοςΧατζιδάκηςToolStripMenuItem_Click;
            // 
            // πύληΒηθλεέμToolStripMenuItem
            // 
            πύληΒηθλεέμToolStripMenuItem.Name = "πύληΒηθλεέμToolStripMenuItem";
            πύληΒηθλεέμToolStripMenuItem.Size = new Size(608, 46);
            πύληΒηθλεέμToolStripMenuItem.Text = "Πύλη Βηθλεέμ";
            πύληΒηθλεέμToolStripMenuItem.Click += πύληΒηθλεέμToolStripMenuItem_Click;
            // 
            // θερινόςΚινηματογράφοςΒηθλεέμToolStripMenuItem
            // 
            θερινόςΚινηματογράφοςΒηθλεέμToolStripMenuItem.Name = "θερινόςΚινηματογράφοςΒηθλεέμToolStripMenuItem";
            θερινόςΚινηματογράφοςΒηθλεέμToolStripMenuItem.Size = new Size(608, 46);
            θερινόςΚινηματογράφοςΒηθλεέμToolStripMenuItem.Text = "Θερινός Κινηματογράφος Βηθλεέμ";
            θερινόςΚινηματογράφοςΒηθλεέμToolStripMenuItem.Click += θερινόςΚινηματογράφοςΒηθλεέμToolStripMenuItem_Click;
            // 
            // αγαπημέναToolStripMenuItem
            // 
            αγαπημέναToolStripMenuItem.Name = "αγαπημέναToolStripMenuItem";
            αγαπημέναToolStripMenuItem.Size = new Size(185, 44);
            αγαπημέναToolStripMenuItem.Text = "Αγαπημένα";
            αγαπημέναToolStripMenuItem.Click += αγαπημέναToolStripMenuItem_Click;
            // 
            // ιστορικόToolStripMenuItem
            // 
            ιστορικόToolStripMenuItem.Name = "ιστορικόToolStripMenuItem";
            ιστορικόToolStripMenuItem.Size = new Size(150, 44);
            ιστορικόToolStripMenuItem.Text = "Ιστορικό";
            ιστορικόToolStripMenuItem.Click += ιστορικόToolStripMenuItem_Click;
            // 
            // toolStripMenuItem3
            // 
            toolStripMenuItem3.Name = "toolStripMenuItem3";
            toolStripMenuItem3.Size = new Size(95, 44);
            toolStripMenuItem3.Text = "Help";
            // 
            // panel1
            // 
            panel1.BackColor = Color.Ivory;
            panel1.Controls.Add(LoginBtn);
            panel1.Controls.Add(AboutBtn);
            panel1.Controls.Add(ExitBtn);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 886);
            panel1.Name = "panel1";
            panel1.Size = new Size(1561, 66);
            panel1.TabIndex = 3;
            // 
            // LoginBtn
            // 
            LoginBtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            LoginBtn.AutoSize = true;
            LoginBtn.BackColor = Color.Moccasin;
            LoginBtn.FlatAppearance.BorderSize = 0;
            LoginBtn.FlatStyle = FlatStyle.Flat;
            LoginBtn.Font = new Font("Manrope Medium", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 161);
            LoginBtn.Location = new Point(12, 14);
            LoginBtn.Name = "LoginBtn";
            LoginBtn.Size = new Size(418, 47);
            LoginBtn.TabIndex = 2;
            LoginBtn.Text = "Είσοδος Εγγεγραμένου χρήστη";
            LoginBtn.UseVisualStyleBackColor = false;
            LoginBtn.Click += LoginBtn_Click;
            // 
            // searchPanel
            // 
            searchPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            searchPanel.BackColor = Color.Transparent;
            searchPanel.Controls.Add(checkBox1);
            searchPanel.Controls.Add(Searchbtn);
            searchPanel.Controls.Add(textBox1);
            searchPanel.Controls.Add(monthCalendar1);
            searchPanel.Controls.Add(label4);
            searchPanel.Controls.Add(comboBox2);
            searchPanel.Controls.Add(comboBox1);
            searchPanel.Controls.Add(label3);
            searchPanel.Controls.Add(label2);
            searchPanel.Controls.Add(category_label);
            searchPanel.Controls.Add(label1);
            searchPanel.Dock = DockStyle.Left;
            searchPanel.Location = new Point(0, 48);
            searchPanel.Name = "searchPanel";
            searchPanel.Padding = new Padding(10);
            searchPanel.Size = new Size(503, 838);
            searchPanel.TabIndex = 4;
            searchPanel.Visible = false;
            // 
            // Searchbtn
            // 
            Searchbtn.Font = new Font("Manrope Medium", 8.999999F, FontStyle.Bold, GraphicsUnit.Point, 161);
            Searchbtn.Location = new Point(327, 762);
            Searchbtn.Name = "Searchbtn";
            Searchbtn.Size = new Size(163, 46);
            Searchbtn.TabIndex = 9;
            Searchbtn.Text = "Αναζήτηση";
            Searchbtn.UseVisualStyleBackColor = true;
            Searchbtn.Click += Searchbtn_Click;
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Manrope", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(12, 301);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(308, 44);
            textBox1.TabIndex = 8;
            // 
            // monthCalendar1
            // 
            monthCalendar1.Enabled = false;
            monthCalendar1.Location = new Point(50, 408);
            monthCalendar1.Name = "monthCalendar1";
            monthCalendar1.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Manrope SemiBold", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 161);
            label4.ForeColor = Color.MidnightBlue;
            label4.Location = new Point(10, 362);
            label4.Name = "label4";
            label4.Size = new Size(363, 37);
            label4.TabIndex = 6;
            label4.Text = "ΗΜΕΡΟΜΗΝΙΑ ΕΚΔΗΛΩΣΗΣ";
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(12, 196);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(442, 40);
            comboBox2.TabIndex = 5;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(12, 96);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(442, 40);
            comboBox1.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Manrope SemiBold", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 161);
            label3.ForeColor = Color.MidnightBlue;
            label3.Location = new Point(12, 261);
            label3.Name = "label3";
            label3.Size = new Size(214, 37);
            label3.TabIndex = 3;
            label3.Text = "ΛΕΞΕΙΣ ΚΛΕΙΔΙΑ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Manrope SemiBold", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 161);
            label2.ForeColor = Color.MidnightBlue;
            label2.Location = new Point(12, 156);
            label2.Name = "label2";
            label2.Size = new Size(108, 37);
            label2.TabIndex = 2;
            label2.Text = "ΧΩΡΟΣ";
            // 
            // category_label
            // 
            category_label.AutoSize = true;
            category_label.Font = new Font("Manrope SemiBold", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 161);
            category_label.ForeColor = Color.MidnightBlue;
            category_label.Location = new Point(22, 57);
            category_label.Name = "category_label";
            category_label.Size = new Size(164, 37);
            category_label.TabIndex = 1;
            category_label.Text = "ΚΑΤΗΓΟΡΙΑ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Manrope", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 161);
            label1.ForeColor = Color.DarkGoldenrod;
            label1.Location = new Point(10, 10);
            label1.Name = "label1";
            label1.Size = new Size(180, 37);
            label1.TabIndex = 0;
            label1.Text = "ΑΝΑΖΗΤΗΣΗ";
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(503, 48);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1058, 838);
            tabControl1.TabIndex = 5;
            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(tomorrowsevents);
            tabPage1.Controls.Add(todaysEvents);
            tabPage1.Controls.Add(label6);
            tabPage1.Controls.Add(label5);
            tabPage1.Font = new Font("Manrope Medium", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 161);
            tabPage1.ForeColor = Color.DarkGoldenrod;
            tabPage1.Location = new Point(8, 46);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1042, 784);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "ΠΡΟΣΕΧΩΣ";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tomorrowsevents
            // 
            tomorrowsevents.AllowUserToAddRows = false;
            tomorrowsevents.AllowUserToDeleteRows = false;
            tomorrowsevents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tomorrowsevents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tomorrowsevents.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3 });
            tomorrowsevents.Location = new Point(21, 371);
            tomorrowsevents.Name = "tomorrowsevents";
            tomorrowsevents.ReadOnly = true;
            tomorrowsevents.RowHeadersWidth = 82;
            tomorrowsevents.Size = new Size(888, 258);
            tomorrowsevents.TabIndex = 3;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "Τίτλος";
            dataGridViewTextBoxColumn1.MinimumWidth = 10;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "Ώρα";
            dataGridViewTextBoxColumn2.MinimumWidth = 10;
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "Χώρος";
            dataGridViewTextBoxColumn3.MinimumWidth = 10;
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // todaysEvents
            // 
            todaysEvents.AllowUserToAddRows = false;
            todaysEvents.AllowUserToDeleteRows = false;
            todaysEvents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            todaysEvents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            todaysEvents.Columns.AddRange(new DataGridViewColumn[] { today_Title, today_time, todayVenue });
            todaysEvents.Location = new Point(21, 64);
            todaysEvents.Name = "todaysEvents";
            todaysEvents.ReadOnly = true;
            todaysEvents.RowHeadersWidth = 82;
            todaysEvents.Size = new Size(888, 258);
            todaysEvents.TabIndex = 2;
            // 
            // today_Title
            // 
            today_Title.HeaderText = "Τίτλος";
            today_Title.MinimumWidth = 10;
            today_Title.Name = "today_Title";
            today_Title.ReadOnly = true;
            // 
            // today_time
            // 
            today_time.HeaderText = "Ώρα";
            today_time.MinimumWidth = 10;
            today_time.Name = "today_time";
            today_time.ReadOnly = true;
            // 
            // todayVenue
            // 
            todayVenue.HeaderText = "Χώρος";
            todayVenue.MinimumWidth = 10;
            todayVenue.Name = "todayVenue";
            todayVenue.ReadOnly = true;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(21, 325);
            label6.Name = "label6";
            label6.Size = new Size(94, 37);
            label6.TabIndex = 1;
            label6.Text = "ΑΥΡΙΟ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(21, 24);
            label5.Name = "label5";
            label5.Size = new Size(126, 37);
            label5.TabIndex = 0;
            label5.Text = "ΣΗΜΕΡΑ";
            // 
            // tabPage2
            // 
            tabPage2.AutoScroll = true;
            tabPage2.Controls.Add(SearchResults);
            tabPage2.Font = new Font("Manrope Medium", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 161);
            tabPage2.ForeColor = Color.DarkGoldenrod;
            tabPage2.Location = new Point(8, 46);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1042, 784);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "ΑΝΑΖΗΤΗΣΗ - ΑΠΟΤΕΛΕΣΜΑΤΑ";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // SearchResults
            // 
            SearchResults.AllowUserToAddRows = false;
            SearchResults.AllowUserToDeleteRows = false;
            SearchResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            SearchResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            SearchResults.Dock = DockStyle.Fill;
            SearchResults.Location = new Point(3, 3);
            SearchResults.Name = "SearchResults";
            SearchResults.ReadOnly = true;
            SearchResults.RowHeadersVisible = false;
            SearchResults.RowHeadersWidth = 82;
            SearchResults.Size = new Size(1036, 778);
            SearchResults.TabIndex = 0;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(477, 462);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(159, 36);
            checkBox1.TabIndex = 10;
            checkBox1.Text = "checkBox1";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // Events
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(1561, 952);
            Controls.Add(tabControl1);
            Controls.Add(searchPanel);
            Controls.Add(EventsmenuStrip1);
            Controls.Add(panel1);
            MainMenuStrip = EventsmenuStrip1;
            Name = "Events";
            Text = "Πολιτιστικός Οδηγός";
            EventsmenuStrip1.ResumeLayout(false);
            EventsmenuStrip1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            searchPanel.ResumeLayout(false);
            searchPanel.PerformLayout();
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)tomorrowsevents).EndInit();
            ((System.ComponentModel.ISupportInitialize)todaysEvents).EndInit();
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)SearchResults).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button AboutBtn;
        private Button ExitBtn;
        private MenuStrip EventsmenuStrip1;
        private ToolStripMenuItem αρχικήΣελίδαToolStripMenuItem;
        private ToolStripMenuItem εκδηλώσειςToolStripMenuItem;
        private ToolStripMenuItem πολιτιστικοίΧώροιToolStripMenuItem;
        private ToolStripTextBox toolStripTextBox1;
        private ToolStripMenuItem κηποθέατροΝΚαζαντζάκηςToolStripMenuItem;
        private ToolStripMenuItem κηποθέατροΜάνοςΧατζιδάκηςToolStripMenuItem;
        private ToolStripMenuItem πύληΒηθλεέμToolStripMenuItem;
        private ToolStripMenuItem θερινόςΚινηματογράφοςΒηθλεέμToolStripMenuItem;
        private Panel panel1;
        private Button LoginBtn;
        private Panel searchPanel;
        private Label label1;
        private ComboBox comboBox1;
        private Label label3;
        private Label label2;
        private Label category_label;
        private Label label4;
        private ComboBox comboBox2;
        private TextBox textBox1;
        private MonthCalendar monthCalendar1;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private ToolStripMenuItem όλεςΟιΕκδηλώσειςToolStripMenuItem;
        private ToolStripMenuItem προσεχώςToolStripMenuItem;
        private ToolStripMenuItem αναζήτησηΕκδηλώσεωνToolStripMenuItem;
        private Button Searchbtn;
        private Label label6;
        private Label label5;
        private DataGridView todaysEvents;
        private DataGridViewTextBoxColumn today_Title;
        private DataGridViewTextBoxColumn today_time;
        private DataGridViewTextBoxColumn todayVenue;
        private DataGridView tomorrowsevents;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private ToolStripMenuItem αγαπημέναToolStripMenuItem;
        private ToolStripMenuItem ιστορικόToolStripMenuItem;
        private ToolStripMenuItem toolStripMenuItem3;
        private DataGridView SearchResults;
        private CheckBox checkBox1;
    }
}