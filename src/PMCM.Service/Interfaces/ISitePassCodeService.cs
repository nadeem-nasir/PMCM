using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = PMCM.Common.Entities;
namespace PMCM.Service.Interfaces
{
    public interface ISitePassCodeService
    {
        Task<int?> InsertAsync(entity.SitePassCodeEntity entityToInsert);
        Task<entity.SitePassCodeEntity> GetByIdAsync(int id);
        Task<IEnumerable<entity.SitePassCodeEntity>> GetAllAsync();
        Task<IEnumerable<entity.SitePassCodeEntity>> GetWhereAsync(string query, object filters);
        Task<bool> UpdateAsync(entity.SitePassCodeEntity entityToUpdate);
        Task<bool> DeleteByIdAsync(int id);

    }
}
