namespace PGHostelLocator
{
    public static class SessionManager
    {
        public static int CurrentUserId { get; set; }
        public static string FullName { get; set; }
        public static string Email { get; set; }
        public static string Phone { get; set; }
        public static string UserType { get; set; } // "Owner" or "Student"
        public static string CollegeName { get; set; } = "";
        public static string CourseYear { get; set; } = "";
        public static string ProfileImagePath { get; set; } = "";

        public static void Clear()
        {
            CurrentUserId = 0;
            FullName = string.Empty;
            Email = string.Empty;
            Phone = string.Empty;
            UserType = string.Empty;
            CollegeName = string.Empty;
            CourseYear = string.Empty;
            ProfileImagePath = string.Empty;
        }
    }
}