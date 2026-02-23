using PMCM.Common.Interfaces;
using PMCM.Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = PMCM.Common.Entities;

namespace PMCM.Service.Services
{
    public class SitePassCodeService: ServiceBase, ISitePassCodeService
    {
        private readonly ISitePassCodeRepository _sitePassCodeRepository;
        public SitePassCodeService(ISitePassCodeRepository sitePassCodeRepository)
        {
            _sitePassCodeRepository = sitePassCodeRepository;
        }
        
        #region Get and Find 

        /// <summary>
        /// get by Id 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<entity.SitePassCodeEntity> GetByIdAsync(int id)
        {
            return await this._sitePassCodeRepository.GetByIdAsync(id);
        }
        public async Task<IEnumerable<entity.SitePassCodeEntity>> GetWhereAsync(string query, object filters)
        {
            return await this._sitePassCodeRepository.GetWhereAsync(query,filters);
        }
        /// <summary>
        /// get all 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IEnumerable<entity.SitePassCodeEntity>> GetAllAsync()
        {
            return await this._sitePassCodeRepository.GetAllAsync();

        }

        #endregion
        #region Insert 
        /// <summary>
        /// Insert new record 
        /// </summary>
        /// <param name="entityToInsert"></param>
        /// <returns></returns>
        public async Task<int?> InsertAsync(entity.SitePassCodeEntity entityToInsert)
        {
            try
            {
                await this._sitePassCodeRepository.InsertAsync(entityToInsert);
                return entityToInsert.PassCodeId;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
        #region update 
        public async Task<bool> UpdateAsync(entity.SitePassCodeEntity entityToUpdate)
        {
            try
            {
                return await this._sitePassCodeRepository.UpdateAsync(entityToUpdate);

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
                return await this._sitePassCodeRepository.DeleteByIdAsync(id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

    }
}
