using System;

namespace ECommerce.Core.Security
{
    public class TokenUser
    {
        public string UserName { get; set; }
        public int UserId { get; set; }
        public string Email { get; set; }

        public TokenUser (string userName, int userId, string email)
        {
            UserName = userName;
            UserId = userId;
            Email = email;
        }
    }

    public class AccessToken
    {
        public TokenUser User { get; set; }
        public string Token { get; set; }
        public DateTime Expiration { get; set; }
    }
}