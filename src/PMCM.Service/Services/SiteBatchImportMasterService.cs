using PMCM.Common.Interfaces;
using PMCM.Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = PMCM.Common.Entities;
namespace PMCM.Service.Services
{
    public class SiteBatchImportMasterService : ServiceBase, ISiteBatchImportMasterService
    {
        public readonly ISiteBatchImportMasterRepository _siteBatchImportMasterRepository;
        public SiteBatchImportMasterService(ISiteBatchImportMasterRepository siteBatchImportMasterRepository)
        {
            this._siteBatchImportMasterRepository = siteBatchImportMasterRepository;
        }

        #region Get and Find 

        /// <summary>
        /// get by Id 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<entity.SiteBatchImportMasterEntity> GetByIdAsync(int id)
        {
            return await this._siteBatchImportMasterRepository.GetByIdAsync(id);
        }
        public async Task<IEnumerable<entity.SiteBatchImportMasterEntity>> GetWhereAsync(string query, object filters)
        {
            return await this._siteBatchImportMasterRepository.GetWhereAsync(query, filters);
        }
        /// <summary>
        /// get all 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IEnumerable<entity.SiteBatchImportMasterEntity>> GetAllAsync()
        {
            return await this._siteBatchImportMasterRepository.GetAllAsync();

        }

        #endregion
        #region Insert 
        /// <summary>
        /// Insert new record 
        /// </summary>
        /// <param name="entityToInsert"></param>
        /// <returns></returns>
        public async Task<int?> InsertAsync(entity.SiteBatchImportMasterEntity entityToInsert)
        {
            try
            {
                await this._siteBatchImportMasterRepository.InsertAsync(entityToInsert);
                return entityToInsert.SiteBatchImportId;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
        #region update 
        public async Task<bool> UpdateAsync(entity.SiteBatchImportMasterEntity entityToUpdate)
        {
            try
            {
                return await this._siteBatchImportMasterRepository.UpdateAsync(entityToUpdate);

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
                return await this._siteBatchImportMasterRepository.DeleteByIdAsync(id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }
}
