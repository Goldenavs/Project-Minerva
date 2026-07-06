using System;
using ASI.Basecode.Services.ServiceModels;
using ASI.Basecode.WebApp.Models.Account;

namespace ASI.Basecode.WebApp.Models.Admin
{
    public class AdminProfileViewModel      
    {
        public UserViewModel ProfileInfo { get; set; }
        public bool IsEditMode { get; set; }
        public ChangePasswordViewModel ChangePasswordForm { get; set; }
    }
}