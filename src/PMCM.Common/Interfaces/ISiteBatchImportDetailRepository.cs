using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = PMCM.Common.Entities;

namespace PMCM.Common.Interfaces
{
    public interface ISiteBatchImportDetailRepository : IRepositoryBase
    {
        Task<int?> InsertAsync(entity.SiteBatchImportDetailEntity entityToInsert);
        Task<entity.SiteBatchImportDetailEntity> GetByIdAsync(int id);
        Task<IEnumerable<entity.SiteBatchImportDetailEntity>> GetAllAsync();
        Task<IEnumerable<entity.SiteBatchImportDetailEntity>> GetWhereAsync(string query, object filters);
        Task<bool> UpdateAsync(entity.SiteBatchImportDetailEntity entityToUpdate);
        Task<bool> DeleteByIdAsync(int id);
    }
}
