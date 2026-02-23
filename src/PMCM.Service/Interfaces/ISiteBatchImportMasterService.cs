using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = PMCM.Common.Entities;

namespace PMCM.Service.Interfaces
{
    public interface ISiteBatchImportMasterService
    {
        Task<int?> InsertAsync(entity.SiteBatchImportMasterEntity entityToInsert);
        Task<entity.SiteBatchImportMasterEntity> GetByIdAsync(int id);
        Task<IEnumerable<entity.SiteBatchImportMasterEntity>> GetAllAsync();
        Task<IEnumerable<entity.SiteBatchImportMasterEntity>> GetWhereAsync(string query, object filters);
        Task<bool> UpdateAsync(entity.SiteBatchImportMasterEntity entityToUpdate);
        Task<bool> DeleteByIdAsync(int id);
    }
}
