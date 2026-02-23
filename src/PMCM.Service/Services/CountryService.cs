using PMCM.Common.Interfaces;
using PMCM.Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = PMCM.Common.Entities;

namespace PMCM.Service.Services
{
    public class CountryService: ServiceBase, ICountryService
    {
        private readonly ICountryRepository _countryRepository;
        public CountryService(ICountryRepository countryRepository)
        {
            _countryRepository = countryRepository;
        }
        
        #region Get and Find 

        /// <summary>
        /// get by Id 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<entity.CountryEntity> GetByIdAsync(int id)
        {
            return await this._countryRepository.GetByIdAsync(id);
        }
        public async Task<IEnumerable<entity.CountryEntity>> GetWhereAsync(string query, object filters)
        {
            return await this._countryRepository.GetWhereAsync(query,filters);
        }
        /// <summary>
        /// get all 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IEnumerable<entity.CountryEntity>> GetAllAsync()
        {
            return await this._countryRepository.GetAllAsync();

        }

        #endregion
        #region Insert 
        /// <summary>
        /// Insert new record 
        /// </summary>
        /// <param name="entityToInsert"></param>
        /// <returns></returns>
        public async Task<int?> InsertAsync(entity.CountryEntity entityToInsert)
        {
            try
            {
                await this._countryRepository.InsertAsync(entityToInsert);
                return entityToInsert.CountryId;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
        #region update 
        public async Task<bool> UpdateAsync(entity.CountryEntity entityToUpdate)
        {
            try
            {
                return await this._countryRepository.UpdateAsync(entityToUpdate);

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
                return await this._countryRepository.DeleteByIdAsync(id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

    }
}
