using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using model = PMCM.Common.Models;
using entity = PMCM.Common.Entities;
using PMCM.Web.Identity;
using PMCM.Web.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace PMCM.Web.Mapper
{
    public class PMCMProfile: Profile
    {

        public PMCMProfile()
        {
            //Organization
            CreateMap<model.OrganizationCreateModel, entity.OrganizationEntity>();
            CreateMap<model.OrganizationUpdateModel, entity.OrganizationEntity>();
            CreateMap<entity.OrganizationEntity, model.OrganizationViewModel>();


            #region Users 
            CreateMap<PMCMIdentityUser, UserViewModel>()
                   .ForMember(d => d.Roles, map => map.Ignore());
            CreateMap<UserViewModel, PMCMIdentityUser>()
                .ForMember(d => d.Roles, map => map.Ignore());

            CreateMap<PMCMIdentityUser, UserEditViewModel>()
                .ForMember(d => d.Roles, map => map.Ignore());
            CreateMap<UserEditViewModel, PMCMIdentityUser>()
                .ForMember(d => d.Roles, map => map.Ignore());

            CreateMap<PMCMIdentityUser, UserPatchViewModel>()
                .ReverseMap();

            CreateMap<PMCMIdentityRole, RoleViewModel>()
                .ForMember(d => d.Permissions, map => map.MapFrom(s => s.Claims))
                .ForMember(d => d.UsersCount, map => map.ResolveUsing(s => s.Users?.Count ?? 0))
                .ReverseMap();
            CreateMap<RoleViewModel, PMCMIdentityRole>();

            CreateMap<IdentityRoleClaim<string>, ClaimViewModel>()
                .ForMember(d => d.Type, map => map.MapFrom(s => s.ClaimType))
                .ForMember(d => d.Value, map => map.MapFrom(s => s.ClaimValue))
                .ReverseMap();

            CreateMap<ApplicationPermission, PermissionViewModel>()
                .ReverseMap();

            //CreateMap<IdentityRoleClaim<string>, PermissionViewModel>()
            //    .ConvertUsing(s => Mapper.Map<PermissionViewModel>(ApplicationPermissions.GetPermissionByValue(s.ClaimValue)));

           
            #endregion
        }
    }
}
