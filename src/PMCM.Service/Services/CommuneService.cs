using PMCM.Common.Interfaces;
using PMCM.Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = PMCM.Common.Entities;

namespace PMCM.Service.Services
{
    public class CommuneService: ServiceBase, ICommuneService
    {
        private readonly ICommuneRepository _CommuneRepository;
        public CommuneService(ICommuneRepository CommuneRepository)
        {
            _CommuneRepository = CommuneRepository;
        }
        
        #region Get and Find 

        /// <summary>
        /// get by Id 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<entity.CommuneEntity> GetByIdAsync(int id)
        {
            return await this._CommuneRepository.GetByIdAsync(id);
        }
        public async Task<IEnumerable<entity.CommuneEntity>> GetWhereAsync(string query, object filters)
        {
            return await this._CommuneRepository.GetWhereAsync(query,filters);
        }
        /// <summary>
        /// get all 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IEnumerable<entity.CommuneEntity>> GetAllAsync()
        {
            return await this._CommuneRepository.GetAllAsync();

        }

        #endregion
        #region Insert 
        /// <summary>
        /// Insert new record 
        /// </summary>
        /// <param name="entityToInsert"></param>
        /// <returns></returns>
        public async Task<int?> InsertAsync(entity.CommuneEntity entityToInsert)
        {
            try
            {
                await this._CommuneRepository.InsertAsync(entityToInsert);
                return entityToInsert.CommuneId;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
        #region update 
        public async Task<bool> UpdateAsync(entity.CommuneEntity entityToUpdate)
        {
            try
            {
                return await this._CommuneRepository.UpdateAsync(entityToUpdate);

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
                return await this._CommuneRepository.DeleteByIdAsync(id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

    }
}
