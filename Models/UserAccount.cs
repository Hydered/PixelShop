namespace PixelShop.Models
{
    public sealed class UserAccount
    {
        public UserAccount(string fullName, string roleName)
        {
            FullName = fullName;
            RoleName = roleName;
        }

        public string FullName { get; }

        public string RoleName { get; }
    }
}
