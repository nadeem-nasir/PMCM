using Microsoft.AspNetCore.Identity;
using PMCM.Common.CommonEnums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using entity = PMCM.Common.Entities;
namespace PMCM.Web.Identity
{
    public class PMCMIdentityUser: IdentityUser<int>
    {
        public virtual bool IsEnabled { get; set; }     
        [DataType(DataType.DateTime)]
        public virtual DateTime CreatedDate { get; set; }
        [StringLength(250)]
        public virtual string FirstName { get; set; }
        [StringLength(250)]
        public virtual string LastName { get; set; }
        public virtual ApplicationUserPhoto ProfilePhoto { get; set; }
        public virtual int?  OrganizationId { get; set; }
        public virtual int? CountryId { get; set; }
        public virtual DateTime? ExpiryDateTime { get; set; }
        public virtual UserDeviceType? UserDeviceType { get; set; }
        public virtual string JobTitle { get; set; }
        public virtual string Configuration { get; set; }
        public virtual DateTime? LastLoginDateTime { get; set; }

        [NotMapped]
        [ForeignKey("OrganizationId")]
        public virtual entity.OrganizationEntity Organization { get; set; }
        /// <summary>
        /// Navigation property for the roles this user belongs to.
        /// </summary>
       
        [ForeignKey("Id")]
        public virtual ICollection<PMCMIdentityRole> Roles { get; set; }
        
        /// <summary>
        /// Navigation property for the claims this user possesses.
        /// </summary>
        
        [ForeignKey("Id")]
        public virtual ICollection<IdentityUserClaim<string>> Claims { get; set; }

        [NotMapped]
        public string Name
        {
            get
            {
                return this.FirstName + " " + this.LastName;
            }
        }

        [NotMapped]
        public bool IsLockedOut => this.LockoutEnabled && this.LockoutEnd >= DateTimeOffset.UtcNow;

    }
}
