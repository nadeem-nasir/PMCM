using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace PMCM.Web.ViewModels
{
    public class UserViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Username is required"), StringLength(200, MinimumLength = 2, ErrorMessage = "Username must be between 2 and 200 characters")]
        public string UserName { get; set; }
        public virtual string FirstName { get; set; }
        public virtual string LastName { get; set; }
        public string FullName {
            get
            {
                return this.FirstName + " " + this.LastName;
            }
        }

        [Required(ErrorMessage = "Email is required"), StringLength(200, ErrorMessage = "Email must be at most 200 characters"), EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; }
        public string JobTitle { get; set; }
        public string PhoneNumber { get; set; }
        public string Configuration { get; set; }
        public bool IsEnabled { get; set; }
        public bool IsLockedOut { get; set; }
        public  DateTime CreatedDate { get; set; }
        public virtual int? OrganizationId { get; set; }
        public virtual int? CountryId { get; set; }
        public virtual DateTime? ExpiryDateTime { get; set; }
        public virtual DateTime? LastLoginDateTime { get; set; }
        public string[] Roles { get; set; }
        
    }

    //User Invite view models 

    public class UserInviteViewModel
    {
        //public UserInviteViewModel()
        //{
        //    Emails = new List<string>();
        //}
        [Required(ErrorMessage = "Emails are required")]
        public List<string> Emails { get; set; }

    }
}





