using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PMCM.Web.Identity;

namespace PMCM.Web.Controllers.ApiControllers
{
    
    public class BaseApiController : Controller
    {
        private readonly UserManager<PMCMIdentityUser> _userManager;

        public BaseApiController(UserManager<PMCMIdentityUser> userManager)
        {
            this._userManager = userManager;
        }

        [NonAction]
        public Task<PMCMIdentityUser> GetCurrentUserAsync()
        {
            return _userManager.GetUserAsync(HttpContext.User);
        }
    }
}