using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = PMCM.Common.Entities;
namespace PMCM.Common.Interfaces
{
    public interface IOrganizationRepository : IRepositoryBase
    {
        Task<int?> InsertAsync(entity.OrganizationEntity entityToInsert);
        Task<entity.OrganizationEntity> GetByIdAsync(int id);
        Task<IEnumerable<entity.OrganizationEntity>> GetAllAsync();
        Task<IEnumerable<entity.OrganizationEntity>> GetWhereAsync(string query, object filters);
        Task<bool> UpdateAsync(entity.OrganizationEntity entityToUpdate);
        Task<bool> DeleteByIdAsync(int id);
    }
}
