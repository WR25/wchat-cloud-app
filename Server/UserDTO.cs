

using System.ComponentModel;

public class UserDTO
    {
        public string Email { get; set; } = string.Empty;
        [PasswordPropertyText]
        public string PasswordHash { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
}

