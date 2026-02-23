using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using PMCM.Service.Interfaces;
using PMCM.Common.Entities;
using PMCM.Web.Identity;
using Microsoft.AspNetCore.Identity;

namespace PMCM.Web.Controllers.WebControllers
{
    public class HomeController : BaseWebController
    {
        private readonly IMapper _mapper;
        private readonly IOrganizationService _organizationService;
        private readonly UserManager<PMCMIdentityUser> _userManager;
        public HomeController(IOrganizationService organizationService, UserManager<PMCMIdentityUser> userManager)
        {
            _organizationService = organizationService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            if (ConfirmEmailRequest())
            {
                await ConfirmEmail();
            }

            return View();
        }

        public async  Task<IActionResult> Contact()
        {
            //var tet =  await _organizationService.GetAllAsync();

            // await _organizationService.InsertAsync(new OrganizationEntity
            //{
            //    OrganizationEmail = "test",
            //    OrganizationContactPersonName = "te",
            //    OrganizationName = "Test",
            //    OrganizationPhone = "76"
            //});

            return View();
        }

        private bool ConfirmEmailRequest()
        {
            return Request.Query.ContainsKey("emailConfirmCode") && Request.Query.ContainsKey("userId");
        }

        private async Task ConfirmEmail()
        {
            var userId = Request.Query["userId"].ToString();
            var code = Request.Query["emailConfirmCode"].ToString();
            code = code.Replace(" ", "+");

            var user = await _userManager.FindByIdAsync(userId);
            if (user != null && !user.EmailConfirmed)
            {
                var valid = await _userManager.ConfirmEmailAsync(user, code);
                if (valid.Succeeded)
                {
                    ViewBag.emailConfirmed = true;
                }
            }
        }

        public async Task<IActionResult> About()
        {
            if (ConfirmEmailRequest())
            {
                await ConfirmEmail();
            }
            return View();

        }

        public IActionResult Error()
        {
            ViewData["RequestId"] = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
            return View();
        }
    }
}
