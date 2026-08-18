using System;
using System.Drawing;
using System.Windows.Forms;

namespace CulturalGuide2026
{
    public partial class HelpForm : Form
    {
        // Δηλώνουμε τα εργαλεία που θα φτιαχτούν αυτόματα
        private TreeView helpTreeView;
        private RichTextBox contentTextBox; 

        public HelpForm()
        {
            InitializeComponent();
            SetupUI();
            LoadHelpTopics();
        }

        private void SetupUI()
        {
            // 1. Ρυθμίσεις του παραθύρου
            this.Text = "Βοήθεια & Οδηγίες Χρήσης";
            this.Size = new Size(850, 550);
            this.StartPosition = FormStartPosition.CenterScreen;

            // --- ΝΕΟ: Δημιουργία του Κάτω Πάνελ και του Κουμπιού Έξοδος ---
            Panel bottomPanel = new Panel();
            bottomPanel.Dock = DockStyle.Bottom;
            bottomPanel.Height = 60;
            // Του δίνουμε από την αρχή το σωστό πλάτος (850 όλη η φόρμα - 250 το μενού)
            bottomPanel.Width = 600;
            bottomPanel.BackColor = Color.White;

            Button exitBtn = new Button();
            exitBtn.Text = "Έξοδος";
            exitBtn.Size = new Size(95, 30);
            exitBtn.BackColor = Color.MidnightBlue;
            exitBtn.ForeColor = Color.White;

            // Γραμματοσειρά σε Microsoft Sans Serif, μέγεθος 10
            exitBtn.Font = new Font("Microsoft Sans Serif", 10, FontStyle.Bold);

            exitBtn.FlatStyle = FlatStyle.Flat;
            exitBtn.Cursor = Cursors.Hand;

            // Τοποθετούμε το κουμπί 20 pixels από δεξιά, και 15 pixels από πάνω για να κεντραριστεί κάθετα
            exitBtn.Location = new Point(bottomPanel.Width - exitBtn.Width - 20, 15);
            exitBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;


            exitBtn.Click += (sender, e) => Application.Exit();

            bottomPanel.Controls.Add(exitBtn);
            // -------------------------------------------------------------
            // -------------------------------------------------------------

            // 2. Το αόρατο κουτί (Padding) και το κείμενο
            Panel textContainer = new Panel();
            textContainer.Dock = DockStyle.Fill;
            textContainer.Padding = new Padding(30, 20, 20, 20);
            textContainer.BackColor = Color.White;

            contentTextBox = new RichTextBox();
            contentTextBox.Dock = DockStyle.Fill;
            contentTextBox.ReadOnly = true;
            contentTextBox.BackColor = Color.White;
            contentTextBox.BorderStyle = BorderStyle.None;

            textContainer.Controls.Add(contentTextBox);

            // 3. Δημιουργία του Μενού Κατηγοριών (Αριστερά)
            helpTreeView = new TreeView();
            helpTreeView.Dock = DockStyle.Left;
            helpTreeView.Width = 250;
            helpTreeView.Font = new Font("Segoe UI", 12);
            helpTreeView.BackColor = Color.FromArgb(240, 240, 240);
            helpTreeView.ItemHeight = 35;
            helpTreeView.AfterSelect += HelpTreeView_AfterSelect;

            // 4. Προσθήκη των στοιχείων στη φόρμα
            // (Η σειρά εδώ λέει στο πρόγραμμα πώς να τα τακτοποιήσει στο χώρο!)
            this.Controls.Add(textContainer);
            this.Controls.Add(bottomPanel);
            this.Controls.Add(helpTreeView);
        }

        // Εδώ βάζουμε τις κατηγορίες που θα εμφανίζονται στο αριστερό μενού
        private void LoadHelpTopics()
        {
            helpTreeView.Nodes.Add("General", "Γενικές Πληροφορίες");
            helpTreeView.Nodes.Add("Account", "Λογαριασμός & Σύνδεση");
            helpTreeView.Nodes.Add("Events", "Εύρεση Εκδηλώσεων");
            helpTreeView.Nodes.Add("HistoryFavs", "Ιστορικό & Αγαπημένα");
            helpTreeView.Nodes.Add("Venues", "Χώροι Πολιτισμού");

            // Επιλέγει αυτόματα την πρώτη κατηγορία όταν ανοίγει η φόρμα
            helpTreeView.SelectedNode = helpTreeView.Nodes[0];
        }

        // Αυτό τρέχει κάθε φορά που ο χρήστης πατάει μια κατηγορία αριστερά
        private void HelpTreeView_AfterSelect(object sender, TreeViewEventArgs e)
        {
            switch (e.Node.Name)
            {
                case "General":
                    contentTextBox.Text = " Καλώς ήρθατε στον Πολιτιστικό Οδηγό Ηρακλείου 2026!\n\n" +
                                          "Αυτή η εφαρμογή δημιουργήθηκε για να σας βοηθήσει να ανακαλύψετε εύκολα και γρήγορα " +
                                          "όλες τις πολιτιστικές δράσεις, συναυλίες, και θεατρικές παραστάσεις της πόλης.\n\n" +
                                          "Στα αριστερά της οθόνης σας, χρησιμοποιήστε το μενού πλοήγησης (οι 3 γραμμές) για να " +
                                          "περιηγηθείτε στις διάφορες λειτουργίες της εφαρμογής.";
                    break;

                case "Account":
                    contentTextBox.Text = "Λογαριασμός Χρήστη\n\n" +
                                          "Περιήγηση ως Επισκέπτης:\nΜπορείτε να δείτε τις εκδηλώσεις και τους χώρους, αλλά " +
                                          "δεν αποθηκεύεται το ιστορικό σας ούτε μπορείτε να προσθέσετε αγαπημένα.\n\n" +
                                          "Εγγεγραμμένο Μέλος:\nΜε τη σύνδεσή σας, ξεκλειδώνετε όλες τις δυνατότητες του οδηγού. " +
                                          "Μπορείτε να αποθηκεύετε το ιστορικό πλοήγησής σας και να φτιάχνετε τη δική σας λίστα με αγαπημένες εκδηλώσεις!";
                    break;

                case "Events":
                    contentTextBox.Text = "Αναζήτηση & Φίλτρα\n\n" +
                                          "Στην ενότητα 'Εκδηλώσεις', μπορείτε να βρείτε όσα συμβαίνουν στην πόλη του Ηρακλείου.\n\n" +
                                          "Χρήση Φίλτρων:\n" +
                                          "• Κατηγορία: Επιλέξτε είδος (π.χ. Θέατρο, Συναυλία).\n" +
                                          "• Χώρος: Δείτε τι παίζει σε ένα συγκεκριμένο θέατρο.\n" +
                                          "• Λέξεις-Κλειδιά: Αναζητήστε με βάση τον τίτλο ή τον καλλιτέχνη.\n\n" +
                                          "💡 Συμβουλή: Κάντε κλικ πάνω σε οποιαδήποτε εκδήλωση στον πίνακα για να διαβάσετε την αναλυτική της περιγραφή!";
                    break;

                case "HistoryFavs":
                    contentTextBox.Text = "Ιστορικό & Αγαπημένα\n\n" +
                                          "Αγαπημένα (⭐):\nΜπορείτε να προσθέσετε οποιαδήποτε εκδήλωση στα αγαπημένα σας. " +
                                          "Έτσι, δεν θα χάσετε ποτέ τις παραστάσεις που σας ενδιαφέρουν.\n\n" +
                                          "Ιστορικό:\nΤο ιστορικό καταγράφει αυτόματα τις αναζητήσεις που κάνετε και τις " +
                                          "εκδηλώσεις που βλέπετε. Αν πατήσετε 'Καθαρισμός', διαγράφεται οριστικά και με ασφάλεια " +
                                          "από τη βάση δεδομένων.";
                    break;

                case "Venues":
                    contentTextBox.Text = "Χώροι Πολιτισμού\n\n" +
                                          "Εδώ μπορείτε να δείτε τους κυριότερους πολιτιστικούς χώρους του Δήμου Ηρακλείου, " +
                                          "όπως το Κηποθέατρο Νίκος Καζαντζάκης, το Μάνος Χατζιδάκις και άλλα.\n\n" +
                                          "Βρείτε πληροφορίες πρόσβασης, χωρητικότητα και ιστορικά στοιχεία για το πού " +
                                          "πραγματοποιούνται οι μεγάλες διοργανώσεις του 2026.";
                    break;
            }

            // --- Επαγγελματικό Design Κειμένου ---
            // Επιλέγουμε όλο το κείμενο και του βάζουμε ωραία γραμματοσειρά
            contentTextBox.SelectAll();
            contentTextBox.SelectionFont = new Font("Segoe UI", 12);
            contentTextBox.SelectionColor = Color.Black;

            // Παίρνουμε την 1η γραμμή (Τίτλος) και την κάνουμε Μεγάλη, Έντονη (Bold) και Μπλε!
            int firstNewline = contentTextBox.Text.IndexOf('\n');
            if (firstNewline > 0)
            {
                contentTextBox.Select(0, firstNewline);
                contentTextBox.SelectionFont = new Font("Segoe UI", 16, FontStyle.Bold);
                contentTextBox.SelectionColor = Color.DarkBlue;
            }

            // Αποεπιλογή κειμένου
            contentTextBox.Select(0, 0);
        }
    }
}