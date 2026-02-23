using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace PMCM.Web.Identity
{
    public class PMCMIdentityRole : IdentityRole<int>
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public override int Id { get; set; }

        public PMCMIdentityRole()
        {

        }
        /// <summary>
        /// Initializes a new instance of <see cref="ApplicationRole"/>.
        /// </summary>
        /// <param name="roleName">The role name.</param>
        /// <remarks>
        /// The Id property is initialized to from a new GUID string value.
        /// </remarks>
        public PMCMIdentityRole(string roleName) : base(roleName)
        {

        }


        /// <summary>
        /// Initializes a new instance of <see cref="ApplicationRole"/>.
        /// </summary>
        /// <param name="roleName">The role name.</param>
        /// <param name="description">Description of the role.</param>
        /// <remarks>
        /// The Id property is initialized to from a new GUID string value.
        /// </remarks>
        public PMCMIdentityRole(string roleName, string description) : base(roleName)
        {
            Description = description;
        }

        [StringLength(250)]
        public string Description { get; set; }


        /// <summary>
        /// Navigation property for the users in this role.
        /// </summary>
        [NotMapped]
        public virtual ICollection<PMCMIdentityRole> Users { get; set; }

        /// <summary>
        /// Navigation property for claims in this role.
        /// </summary>
        [NotMapped]
        public virtual ICollection<IdentityRoleClaim<string>> Claims { get; set; }
    }
}
