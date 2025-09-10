using LMSBackend.Models;

namespace LMSBackend.Repositories
{
    public interface ILeadRepository
    {
        Task<IEnumerable<Lead>> GetAllLeads();
        Task<Lead?> GetLeadById(int id);
        Task AddLead(Lead lead);
        Task UpdateLead(Lead lead);
        Task DeleteLead(int id);
    }
}

