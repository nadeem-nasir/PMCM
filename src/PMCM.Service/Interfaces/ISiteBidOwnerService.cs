using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = PMCM.Common.Entities;
namespace PMCM.Service.Interfaces
{
    public interface ISiteBidOwnerService
    {
        Task<int?> InsertAsync(entity.SiteBidOwnerEntity entityToInsert);
        Task<entity.SiteBidOwnerEntity> GetByIdAsync(int id);
        Task<IEnumerable<entity.SiteBidOwnerEntity>> GetAllAsync();
        Task<IEnumerable<entity.SiteBidOwnerEntity>> GetWhereAsync(string query, object filters);
        Task<bool> UpdateAsync(entity.SiteBidOwnerEntity entityToUpdate);
        Task<bool> DeleteByIdAsync(int id);

    }
}
