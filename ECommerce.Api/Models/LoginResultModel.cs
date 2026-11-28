using System.Reflection;
using ECommerce.Core.Security;
using ECommerce.Service.Dto;

namespace ECommerce.Api.Models
{


    public class LoginResultModel
    {
        public class User
        {
            public string UserName { get; set; }
            public int UserId { get; set; }
            public string EMail { get; set; }

            public User(string userName, int userId, string email)
            {
                UserName = userName;
                UserId = userId;
                EMail = email;
            }

        }

        public AccessToken AccessToken { get; set; }
        public User AppUser { get; set; }

        public LoginResultModel(AccessToken accessToken, string userName, int userId, string email)
        {
            AccessToken = accessToken;
            AppUser = new User(userName, userId, email);

        }
        
    }
}