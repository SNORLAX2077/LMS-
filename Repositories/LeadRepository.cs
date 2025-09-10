using LMSBackend.Data;
using LMSBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace LMSBackend.Repositories
{
    public class LeadRepository : ILeadRepository
    {
        private readonly AppDbContext _context;

        public LeadRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Lead>> GetAllLeads()
        {
            return await _context.Leads.ToListAsync();
        }

        public async Task<Lead?> GetLeadById(int id)
        {
            return await _context.Leads.FindAsync(id);
        }

        public async Task AddLead(Lead lead)
        {
            _context.Leads.Add(lead);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateLead(Lead lead)
        {
            _context.Leads.Update(lead);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteLead(int id)
        {
            var lead = await _context.Leads.FindAsync(id);
            if (lead != null)
            {
                _context.Leads.Remove(lead);
                await _context.SaveChangesAsync();
            }
        }
    }
}
