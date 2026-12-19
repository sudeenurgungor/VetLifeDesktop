namespace VetLifeDesktop.Models
{
    public static class Session
    {
        public static User? CurrentUser { get; set; }
        public static Owner? CurrentOwner { get; set; }

        public static bool IsAdmin => CurrentUser != null && CurrentUser.Role == "Admin";
        public static bool IsStaff => CurrentUser != null;
        public static bool IsCustomer => CurrentOwner != null;

        public static void Clear()
        {
            CurrentUser = null;
            CurrentOwner = null;
        }
    }
}