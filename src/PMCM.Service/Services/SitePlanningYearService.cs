using PMCM.Common.Interfaces;
using PMCM.Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = PMCM.Common.Entities;

namespace PMCM.Service.Services
{
    public class SitePlanningYearService: ServiceBase, ISitePlanningYearService
    {
        private readonly ISitePlanningYearRepository _sitePlanningYearRepository;
        public SitePlanningYearService(ISitePlanningYearRepository sitePlanningYearRepository)
        {
            _sitePlanningYearRepository = sitePlanningYearRepository;
        }
        
        #region Get and Find 

        /// <summary>
        /// get by Id 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<entity.SitePlanningYearEntity> GetByIdAsync(int id)
        {
            return await this._sitePlanningYearRepository.GetByIdAsync(id);
        }
        public async Task<IEnumerable<entity.SitePlanningYearEntity>> GetWhereAsync(string query, object filters)
        {
            return await this._sitePlanningYearRepository.GetWhereAsync(query,filters);
        }
        /// <summary>
        /// get all 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IEnumerable<entity.SitePlanningYearEntity>> GetAllAsync()
        {
            return await this._sitePlanningYearRepository.GetAllAsync();

        }

        #endregion
        #region Insert 
        /// <summary>
        /// Insert new record 
        /// </summary>
        /// <param name="entityToInsert"></param>
        /// <returns></returns>
        public async Task<int?> InsertAsync(entity.SitePlanningYearEntity entityToInsert)
        {
            try
            {
                await this._sitePlanningYearRepository.InsertAsync(entityToInsert);
                return entityToInsert.SitePlanningYearId;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
        #region update 
        public async Task<bool> UpdateAsync(entity.SitePlanningYearEntity entityToUpdate)
        {
            try
            {
                return await this._sitePlanningYearRepository.UpdateAsync(entityToUpdate);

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
                return await this._sitePlanningYearRepository.DeleteByIdAsync(id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

    }
}
