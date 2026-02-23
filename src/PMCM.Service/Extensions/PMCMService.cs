using Microsoft.Extensions.DependencyInjection;
using PMCM.Repository.Extensions;
using PMCM.Service.Interfaces;
using PMCM.Service.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace PMCM.Service.Extensions
{
    public static class PMCMService
    {
        public static IServiceCollection AddPMCMService(this IServiceCollection services)
        {
            services.AddPMCMRepository();

            services.AddTransient<IOrganizationService, OrganizationService>();


            services.AddTransient<ISiteBatchImportMasterService, SiteBatchImportMasterService>();

            services.AddTransient<ISiteBatchImportDetailService, SiteBatchImportDetailService>();


            return services;
        }
    }
}
