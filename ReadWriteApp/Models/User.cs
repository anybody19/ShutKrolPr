namespace ReadWriteApp.Models
{
    public class User
    {
        public string Name { get; set; }

        public string Login { get; set; }

        public string Email { get; set; }

        public string Role { get; set; }

        public bool IsFrozen { get; set; }

        public string FreezeReason { get; set; }
    }
}