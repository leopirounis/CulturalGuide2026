namespace CulturalGuide2026
{
    public enum UserRole
    {
        Guest,
        Registered
    }

    public static class SessionManager
    {
        public static UserRole CurrentRole { get; private set; } = UserRole.Guest;

        public static int CurrentUserId { get; private set; } = -1;

        public static string CurrentUsername { get; private set; } = "Guest";

        public static void LoginAsRegistered(int userId, string username)
        {
            CurrentRole = UserRole.Registered;
            CurrentUserId = userId;
            CurrentUsername = username;
        }

        public static void ContinueasGuest()
        {
            CurrentRole=UserRole.Guest;
            CurrentUserId = -1;
            CurrentUsername = "Guest"; 
        }

        public static void Logout()
        {
            CurrentRole = UserRole.Guest;
            CurrentUserId = -1;
            CurrentUsername = "Guest";
        }
    }
}

