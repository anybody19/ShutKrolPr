using ReadWriteApp.Models;

namespace ReadWriteApp.Services
{
    public static class UserService
    {
        public static User CurrentUser = new User
        {
            Name = "Марина",
            Login = "marina_dev",
            Email = "marina@mail.com",
            Role = "Admin",
            IsFrozen = false,
            FreezeReason = ""
        };
    }
}