using Microsoft.AspNetCore.Mvc;
using PMCM.Web.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PMCM.Web.Controllers.ApiControllers
{
    public class AppUtils
    {
        internal static IActionResult SignIn(PMCMIdentityUser user, IList<string> roles)
        {
            var userResult = new { User = new { DisplayName = user.UserName, Roles = roles } };
            return new ObjectResult(userResult);
        }
    }
}
