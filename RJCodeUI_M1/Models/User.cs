using System;
using System.Collections.Generic;
using System.Drawing;
using RJCodeUI_M1.Data;

namespace RJCodeUI_M1.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public Image ProfilePicture { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string DocumentType { get; set; }
        public string DocumentNumber { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public DateTime Birthdate { get; set; }
        public DateTime? LastAccess { get; set; }

        public User()
        {
            this.ProfilePicture = Properties.Resources.userProfile;
            this.Birthdate = DateTime.Now;
        }

        public User Login(string usernameOrEmail, string pass)
        {
            var userData = new UserData();
            return userData.Login(usernameOrEmail, pass);
        }
    }
}

