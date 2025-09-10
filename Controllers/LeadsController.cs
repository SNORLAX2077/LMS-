using Microsoft.AspNetCore.Mvc;
using LMSBackend.Repositories;
using LMSBackend.Models;
using LMSBackend.DTOs;

namespace LMSBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LeadsController : ControllerBase
    {
        private readonly ILeadRepository _leadRepository;

        public LeadsController(ILeadRepository leadRepository)
        {
            _leadRepository = leadRepository;
        }

        // GET: api/leads
        [HttpGet]
        public async Task<IActionResult> GetAllLeads()
            => Ok(await _leadRepository.GetAllLeads());

        // POST: api/leads
        [HttpPost]
        public async Task<IActionResult> CreateLead([FromBody] LeadDto dto)
        {
            if (string.IsNullOrEmpty(dto.Name) || string.IsNullOrEmpty(dto.Email) || string.IsNullOrEmpty(dto.Phone))
            {
                return BadRequest("All fields are required.");
            }

            var allowedStatuses = new[] { "New", "Contacted", "Qualified", "Lost" };
            if (!allowedStatuses.Contains(dto.Status))
            {
                return BadRequest("Invalid status value.");
            }

            var lead = new Lead
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                Status = dto.Status
            };

            await _leadRepository.AddLead(lead);
            return Ok(lead);
        }

        // GET: api/leads/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetLead(int id)
        {
            var lead = await _leadRepository.GetLeadById(id);
            if (lead == null)
            {
                return NotFound();
            }
            return Ok(lead);
        }

        // PUT: api/leads/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateLead(int id, [FromBody] LeadDto dto)
        {
            var existingLead = await _leadRepository.GetLeadById(id);
            if (existingLead == null)
            {
                return NotFound();
            }

            if (string.IsNullOrEmpty(dto.Name) || string.IsNullOrEmpty(dto.Email) || string.IsNullOrEmpty(dto.Phone))
            {
                return BadRequest("All fields are required.");
            }

            var allowedStatuses = new[] { "New", "Contacted", "Qualified", "Lost" };
            if (!allowedStatuses.Contains(dto.Status))
            {
                return BadRequest("Invalid status value.");
            }

            existingLead.Name = dto.Name;
            existingLead.Email = dto.Email;
            existingLead.Phone = dto.Phone;
            existingLead.Status = dto.Status;

            await _leadRepository.UpdateLead(existingLead);
            return Ok(existingLead);
        }

        // DELETE: api/leads/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLead(int id)
        {
            var lead = await _leadRepository.GetLeadById(id);
            if (lead == null)
            {
                return NotFound();
            }

            await _leadRepository.DeleteLead(id);
            return NoContent();
        }
    }
}


