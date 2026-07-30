using System;
using System.Diagnostics; // Απαραίτητο για το Debug.WriteLine
using System.Windows.Forms;

namespace CulturalGuide2026
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // ========================================================================
            //  ΚΡΥΦΟ ΤΕΣΤ ΤΟΥ ΛΕΩΝΙΔΑ ΓΙΑ ΤΟ BACKEND (ΧΩΡΙΣ ΝΑ ΕΠΗΡΕΑΖΕΙ ΤΙΣ ΦΟΡΜΕΣ)
            // ========================================================================
            try
            {
                // 1. Τεστ αν ανοίγει η βάση
                DatabaseManager.InitializeDatabase();
                Debug.WriteLine("ΕΠΙΤΥΧΙΑ: Η βάση συνδέθηκε σωστά!");

                // 2. Τεστ αν φέρνει δεδομένα (χωρίς φίλτρα, φέρνει τα πάντα)
                var dt = DatabaseManager.GetFilteredEvents("", "", "", "");
                Debug.WriteLine($"ΕΠΙΤΥΧΙΑ: Βρέθηκαν {dt.Rows.Count} εκδηλώσεις στη βάση.");

                // 3. Βάζω ένα πραγματικό username/password από τον πίνακά UserLogin για να το τεστάρω
                bool loginOk = DatabaseManager.ValidateLogin("eleni.k", "OliveTree88", out int testId);
                Debug.WriteLine($"ΕΠΙΤΥΧΙΑ: Το test login πέτυχε; {loginOk}");
            }
            catch (Exception ex)  
            {
                Debug.WriteLine("ΣΦΑΛΜΑ ΣΤΗ ΒΑΣΗ: " + ex.Message);
            }
            // ==========================================

            // Αυτό το αφήνω όπως ήταν, για να ανοίγει κανονικά η εφαρμογή της Λουίζας
            Application.Run(new MainForm());
        }
    }
}
