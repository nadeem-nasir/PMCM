using Microsoft.Extensions.DependencyInjection;
using PMCM.Common.Interfaces;
using PMCM.Repository.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace PMCM.Repository.Extensions
{
    public static class PMCMRepository
    {
        public static IServiceCollection AddPMCMRepository(this IServiceCollection services)
        {
            services.AddTransient<IRepositoryBase, RepositoryBase>();
            services.AddTransient<IOrganizationRepository, OrganizationRepository>();



            services.AddTransient<ISiteBatchImportMasterRepository, SiteBatchImportMasterRepository>();

            services.AddTransient<ISiteBatchImportDetailRepository, SiteBatchImportDetailRepository>();


            return services;
        }

    }
}
