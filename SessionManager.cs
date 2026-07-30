namespace CulturalGuide2026
{
    // Ορίζουμε έναν τύπο (enum) για τους ρόλους που μπορεί να έχει ένας χρήστης.
    public enum UserRole
    {
        Guest,      // Επισκέπτης 
        Registered  // Εγγεγραμμένος χρήστης
    }

    // Η κλάση είναι 'static', που σημαίνει ότι υπάρχει μόνο μία φορά στη μνήμη 
    // και τα δεδομένα της είναι κοινά και προσβάσιμα από όλες τις φόρμες της εφαρμογής.
    public static class SessionManager
    {
        // Κρατάει τον ρόλο του χρήστη. Ξεκινάει πάντα ως Guest.
        // Το 'private set' σημαίνει ότι μόνο αυτή η κλάση μπορεί να αλλάξει την τιμή.
        public static UserRole CurrentRole { get; private set; } = UserRole.Guest;

        // Κρατάει το ID του χρήστη (από τη βάση). Το -1 σημαίνει ότι δεν υπάρχει συνδεδεμένος χρήστης.
        public static int CurrentUserId { get; private set; } = -1;

        // Κρατάει το όνομα του χρήστη (Username). Ξεκινάει με την τιμή "Guest".
        public static string CurrentUsername { get; private set; } = "Guest";

        // Μέθοδος που καλείται όταν ο χρήστης βάλει σωστά στοιχεία στο Login.
        public static void LoginAsRegistered(int userId, string username)
        {
            CurrentRole = UserRole.Registered; // Αλλάζει ο ρόλος σε Εγγεγραμμένος
            CurrentUserId = userId;            // Αποθηκεύεται το ID του
            CurrentUsername = username;        // Αποθηκεύεται το Username του
        }

        // Μέθοδος που καλείται όταν ο χρήστης κάνει Logout.
        public static void Logout()
        {
            CurrentRole = UserRole.Guest; // Ο ρόλος επιστρέφει σε Guest
            CurrentUserId = -1;           // Το ID μηδενίζεται (γίνεται -1)
            CurrentUsername = "Guest";    // Το όνομα επιστρέφει στο "Guest"
        }
    }
}
