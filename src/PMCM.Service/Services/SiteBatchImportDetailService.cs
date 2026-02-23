using PMCM.Common.Interfaces;
using PMCM.Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = PMCM.Common.Entities;

namespace PMCM.Service.Services
{
    public class SiteBatchImportDetailService : ServiceBase, ISiteBatchImportDetailService
    {
        public readonly ISiteBatchImportDetailRepository _siteBatchImportDetailRepository;

        public SiteBatchImportDetailService(ISiteBatchImportDetailRepository siteBatchImportDetailRepository)
        {
            this._siteBatchImportDetailRepository = siteBatchImportDetailRepository;

        }

        #region Get and Find 

        /// <summary>
        /// get by Id 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<entity.SiteBatchImportDetailEntity> GetByIdAsync(int id)
        {
            return await this._siteBatchImportDetailRepository.GetByIdAsync(id);
        }
        public async Task<IEnumerable<entity.SiteBatchImportDetailEntity>> GetWhereAsync(string query, object filters)
        {
            return await this._siteBatchImportDetailRepository.GetWhereAsync(query, filters);
        }
        /// <summary>
        /// get all 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IEnumerable<entity.SiteBatchImportDetailEntity>> GetAllAsync()
        {
            return await this._siteBatchImportDetailRepository.GetAllAsync();

        }

        #endregion
        #region Insert 
        /// <summary>
        /// Insert new record 
        /// </summary>
        /// <param name="entityToInsert"></param>
        /// <returns></returns>
        public async Task<int?> InsertAsync(entity.SiteBatchImportDetailEntity entityToInsert)
        {
            try
            {
                await this._siteBatchImportDetailRepository.InsertAsync(entityToInsert);
                return entityToInsert.SiteBatchImportId;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
        #region update 
        public async Task<bool> UpdateAsync(entity.SiteBatchImportDetailEntity entityToUpdate)
        {
            try
            {
                return await this._siteBatchImportDetailRepository.UpdateAsync(entityToUpdate);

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
                return await this._siteBatchImportDetailRepository.DeleteByIdAsync(id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }
}
