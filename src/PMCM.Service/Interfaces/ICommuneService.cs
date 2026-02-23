using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = PMCM.Common.Entities;
namespace PMCM.Service.Interfaces
{
    public interface ICommuneService
    {
        Task<int?> InsertAsync(entity.CommuneEntity entityToInsert);
        Task<entity.CommuneEntity> GetByIdAsync(int id);
        Task<IEnumerable<entity.CommuneEntity>> GetAllAsync();
        Task<IEnumerable<entity.CommuneEntity>> GetWhereAsync(string query, object filters);
        Task<bool> UpdateAsync(entity.CommuneEntity entityToUpdate);
        Task<bool> DeleteByIdAsync(int id);

    }
}
