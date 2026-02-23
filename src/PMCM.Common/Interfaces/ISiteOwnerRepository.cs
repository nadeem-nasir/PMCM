using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = PMCM.Common.Entities;
namespace PMCM.Common.Interfaces
{
    public interface ISiteOwnerRepository
    {
        Task<int?> InsertAsync(entity.SiteOwnerEntity entityToInsert);
        Task<entity.SiteOwnerEntity> GetByIdAsync(int id);
        Task<IEnumerable<entity.SiteOwnerEntity>> GetAllAsync();
        Task<IEnumerable<entity.SiteOwnerEntity>> GetWhereAsync(string query, object filters);
        Task<bool> UpdateAsync(entity.SiteOwnerEntity entityToUpdate);
        Task<bool> DeleteByIdAsync(int id);
    }
}