using PMCM.Common.Interfaces;
using PMCM.Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = PMCM.Common.Entities;

namespace PMCM.Service.Services
{
    public class OrganizationService: ServiceBase, IOrganizationService
    {
        private readonly IOrganizationRepository _organizationRepository;
        public OrganizationService(IOrganizationRepository organizationRepository)
        {
            _organizationRepository = organizationRepository;
        }
        
        #region Get and Find 

        /// <summary>
        /// get by Id 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<entity.OrganizationEntity> GetByIdAsync(int id)
        {
            return await this._organizationRepository.GetByIdAsync(id);
        }
        public async Task<IEnumerable<entity.OrganizationEntity>> GetWhereAsync(string query, object filters)
        {
            return await this._organizationRepository.GetWhereAsync(query,filters);
        }
        /// <summary>
        /// get all 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IEnumerable<entity.OrganizationEntity>> GetAllAsync()
        {
            return await this._organizationRepository.GetAllAsync();

        }

        #endregion
        #region Insert 
        /// <summary>
        /// Insert new record 
        /// </summary>
        /// <param name="entityToInsert"></param>
        /// <returns></returns>
        public async Task<int?> InsertAsync(entity.OrganizationEntity entityToInsert)
        {
            try
            {
                await this._organizationRepository.InsertAsync(entityToInsert);
                return entityToInsert.OrganizationId;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
        #region update 
        public async Task<bool> UpdateAsync(entity.OrganizationEntity entityToUpdate)
        {
            try
            {
                return await this._organizationRepository.UpdateAsync(entityToUpdate);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

        #region Delete 
        public async Task<bool> DeleteByIdAsync(int id)
        {
            try
            {
                return await this._organizationRepository.DeleteByIdAsync(id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

    }
}
