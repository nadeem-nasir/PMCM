using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = PMCM.Common.Entities;
namespace PMCM.Service.Interfaces
{
    public interface ISiteStatusService
    {
        Task<int?> InsertAsync(entity.SiteStatusEntity entityToInsert);
        Task<entity.SiteStatusEntity> GetByIdAsync(int id);
        Task<IEnumerable<entity.SiteStatusEntity>> GetAllAsync();
        Task<IEnumerable<entity.SiteStatusEntity>> GetWhereAsync(string query, object filters);
        Task<bool> UpdateAsync(entity.SiteStatusEntity entityToUpdate);
        Task<bool> DeleteByIdAsync(int id);

    }
}
