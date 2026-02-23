using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = PMCM.Common.Entities;
namespace PMCM.Service.Interfaces
{
    public interface ISiteService
    {
        Task<int?> InsertAsync(entity.SiteEntity entityToInsert);
        Task<entity.SiteEntity> GetByIdAsync(int id);
        Task<IEnumerable<entity.SiteEntity>> GetAllAsync();
        Task<IEnumerable<entity.SiteEntity>> GetWhereAsync(string query, object filters);
        Task<bool> UpdateAsync(entity.SiteEntity entityToUpdate);
        Task<bool> DeleteByIdAsync(int id);

    }
}
