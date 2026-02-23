using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PMCM.Service.Interfaces;
using PMCM.Web.Identity;
using entity = PMCM.Common.Entities;
namespace PMCM.Web.Controllers.ApiControllers
{
    [Produces("application/json")]
    [Route("api/country")]
    public class CountryController : BaseApiController
    {
        private readonly UserManager<PMCMIdentityUser> _userManager;
        private readonly IMapper _mapper;
        private readonly ICountryService _countryService;
        public CountryController(UserManager<PMCMIdentityUser> userManager,
            IMapper mapper,
            ICountryService countryService) : base(userManager)
        {
            _userManager = userManager;
            this._mapper = mapper;
            this._countryService = countryService;
        }

        [HttpGet]
        [Authorize]
        public async Task<IEnumerable<entity.CountryEntity>> Get()
        {
           // User.Identity.Name
             var user = await GetCurrentUserAsync();
            
            return await this._countryService.GetAllAsync();
        }
    }
}

/* 
 ["User"] = HttpContext.User.Identity.Name,
                ["Authenticated"] = HttpContext.User.Identity.IsAuthenticated,
                ["Authentication Type"] = HttpContext.User.Identity.AuthenticationType,
                ["In SuperAdmins Role"] = HttpContext.User.IsInRole("SuperAdmins"),
                ["In Staff Role"] = HttpContext.User.IsInRole("Staff"),
                ["In Customers Role"] = HttpContext.User.IsInRole("Customers"),
                ["Continent"] = CurrentUser.Result.Continent,
                ["ExperienceLevels"] = CurrentUser.Result.ExperienceLevel
     */
