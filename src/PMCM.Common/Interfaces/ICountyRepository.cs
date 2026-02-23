using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = PMCM.Common.Entities;
namespace PMCM.Common.Interfaces
{
    public interface ICountyRepository
    {
        Task<int?> InsertAsync(entity.CountyEntity entityToInsert);
        Task<entity.CountyEntity> GetByIdAsync(int id);
        Task<IEnumerable<entity.CountyEntity>> GetAllAsync();
        Task<IEnumerable<entity.CountyEntity>> GetWhereAsync(string query, object filters);
        Task<bool> UpdateAsync(entity.CountyEntity entityToUpdate);
        Task<bool> DeleteByIdAsync(int id);
    }
}