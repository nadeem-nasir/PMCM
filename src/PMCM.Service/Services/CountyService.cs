using PMCM.Common.Interfaces;
using PMCM.Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = PMCM.Common.Entities;

namespace PMCM.Service.Services
{
    public class CountyService: ServiceBase, ICountyService
    {
        private readonly ICountyRepository _countyRepository;
        public CountyService(ICountyRepository countyRepository)
        {
            _countyRepository = countyRepository;
        }
        
        #region Get and Find 

        /// <summary>
        /// get by Id 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<entity.CountyEntity> GetByIdAsync(int id)
        {
            return await this._countyRepository.GetByIdAsync(id);
        }
        public async Task<IEnumerable<entity.CountyEntity>> GetWhereAsync(string query, object filters)
        {
            return await this._countyRepository.GetWhereAsync(query,filters);
        }
        /// <summary>
        /// get all 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IEnumerable<entity.CountyEntity>> GetAllAsync()
        {
            return await this._countyRepository.GetAllAsync();

        }

        #endregion
        #region Insert 
        /// <summary>
        /// Insert new record 
        /// </summary>
        /// <param name="entityToInsert"></param>
        /// <returns></returns>
        public async Task<int?> InsertAsync(entity.CountyEntity entityToInsert)
        {
            try
            {
                await this._countyRepository.InsertAsync(entityToInsert);
                return entityToInsert.CountyId;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
        #region update 
        public async Task<bool> UpdateAsync(entity.CountyEntity entityToUpdate)
        {
            try
            {
                return await this._countyRepository.UpdateAsync(entityToUpdate);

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
                return await this._countyRepository.DeleteByIdAsync(id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

    }
}
