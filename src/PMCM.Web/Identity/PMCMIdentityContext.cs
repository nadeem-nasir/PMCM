using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PMCM.Web.Identity
{
    public class PMCMIdentityContext: IdentityDbContext<PMCMIdentityUser, PMCMIdentityRole, int>
    {
        public DbSet<PMCMIdentityUser> ApplicationUsers { get; set; }
        public DbSet<ApplicationUserPhoto> ApplicationUserPhotos { get; set; }
        public DbSet<PMCMIdentityRole> ApplicationRoles { get; set; }
        public PMCMIdentityContext(DbContextOptions<PMCMIdentityContext> options) : base(options)
        {


        }

    }
}
