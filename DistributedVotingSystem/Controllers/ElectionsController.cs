using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using DistributedVoting.Infrastructure.Data;
using DistributedVoting.Domain.Entities;
using DistributedVoting.Application.DTOs;
using Microsoft.EntityFrameworkCore;

namespace DistributedVotingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ElectionsController : ControllerBase
    {
        private readonly VotingDbContext _context;

        public ElectionsController(VotingDbContext context)
        {
            _context = context;
        }

        // 🔹 GET: api/elections
        // Anyone can view elections
        [HttpGet]
        public async Task<IActionResult> GetElections()
        {
            var elections = await _context.Elections.ToListAsync();
            return Ok(elections);
        }

        // 🔹 POST: api/elections
        // Admin only
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateElection(ElectionCreateDto dto)
        {
            var election = new Election
            {
                Title = dto.Title,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                IsActive = true
            };

            _context.Elections.Add(election);
            await _context.SaveChangesAsync();

            return Ok(election);
        }

        // 🔹 PUT: api/elections/{id}/close
        // Admin only
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}/close")]
        public async Task<IActionResult> CloseElection(int id)
        {
            var election = await _context.Elections.FindAsync(id);

            if (election == null)
                return NotFound("Election not found");

            election.IsActive = false;
            await _context.SaveChangesAsync();

            return Ok("Election closed successfully");
        }
    }
}

