using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = PMCM.Common.Entities;

namespace PMCM.Common.Interfaces
{
    public interface ISitePlanningYearRepository
    {
        Task<int?> InsertAsync(entity.SitePlanningYearEntity entityToInsert);
        Task<entity.SitePlanningYearEntity> GetByIdAsync(int id);
        Task<IEnumerable<entity.SitePlanningYearEntity>> GetAllAsync();
        Task<IEnumerable<entity.SitePlanningYearEntity>> GetWhereAsync(string query, object filters);
        Task<bool> UpdateAsync(entity.SitePlanningYearEntity entityToUpdate);
        Task<bool> DeleteByIdAsync(int id);
    }
}
