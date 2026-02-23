using PMCM.Common.Interfaces;
using PMCM.Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = PMCM.Common.Entities;

namespace PMCM.Service.Services
{
    public class SiteStatusService: ServiceBase, ISiteStatusService
    {
        private readonly ISiteStatusRepository _siteStatusRepository;
        public SiteStatusService(ISiteStatusRepository siteStatusRepository)
        {
            _siteStatusRepository = siteStatusRepository;
        }
        
        #region Get and Find 

        /// <summary>
        /// get by Id 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<entity.SiteStatusEntity> GetByIdAsync(int id)
        {
            return await this._siteStatusRepository.GetByIdAsync(id);
        }
        public async Task<IEnumerable<entity.SiteStatusEntity>> GetWhereAsync(string query, object filters)
        {
            return await this._siteStatusRepository.GetWhereAsync(query,filters);
        }
        /// <summary>
        /// get all 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IEnumerable<entity.SiteStatusEntity>> GetAllAsync()
        {
            return await this._siteStatusRepository.GetAllAsync();

        }

        #endregion
        #region Insert 
        /// <summary>
        /// Insert new record 
        /// </summary>
        /// <param name="entityToInsert"></param>
        /// <returns></returns>
        public async Task<int?> InsertAsync(entity.SiteStatusEntity entityToInsert)
        {
            try
            {
                await this._siteStatusRepository.InsertAsync(entityToInsert);
                return entityToInsert.SiteStatusId;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
        #region update 
        public async Task<bool> UpdateAsync(entity.SiteStatusEntity entityToUpdate)
        {
            try
            {
                return await this._siteStatusRepository.UpdateAsync(entityToUpdate);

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
                return await this._siteStatusRepository.DeleteByIdAsync(id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

    }
}
