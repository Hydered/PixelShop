namespace PixelShop.Services
{
    public static class Session
    {
        public static bool IsGuest { get; private set; }

        public static string FullName { get; private set; } = string.Empty;

        public static string RoleName { get; private set; } = string.Empty;

        public static string DisplayName
        {
            get
            {
                if (IsGuest)
                {
                    return "Гость";
                }

                return FullName;
            }
        }

        public static void SignInAsGuest()
        {
            IsGuest = true;
            FullName = string.Empty;
            RoleName = "Гость";
        }

        public static void SignIn(Models.UserAccount account)
        {
            IsGuest = false;
            FullName = account.FullName;
            RoleName = account.RoleName;
        }

        public static void SignOut()
        {
            IsGuest = false;
            FullName = string.Empty;
            RoleName = string.Empty;
        }
    }
}
