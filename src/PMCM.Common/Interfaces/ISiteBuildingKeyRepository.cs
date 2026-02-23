using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = PMCM.Common.Entities;
namespace PMCM.Common.Interfaces
{
    public interface ISiteBuildingKeyRepository
    {
        Task<int?> InsertAsync(entity.SiteBuildingKeyEntity entityToInsert);
        Task<entity.SiteBuildingKeyEntity> GetByIdAsync(int id);
        Task<IEnumerable<entity.SiteBuildingKeyEntity>> GetAllAsync();
        Task<IEnumerable<entity.SiteBuildingKeyEntity>> GetWhereAsync(string query, object filters);
        Task<bool> UpdateAsync(entity.SiteBuildingKeyEntity entityToUpdate);
        Task<bool> DeleteByIdAsync(int id);
    }
}