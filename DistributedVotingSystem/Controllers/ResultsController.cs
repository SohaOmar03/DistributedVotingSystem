using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using DistributedVoting.Infrastructure.Data;
using DistributedVoting.Application.DTOs;
using Microsoft.EntityFrameworkCore;

namespace DistributedVotingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ResultsController : ControllerBase
    {
        private readonly VotingDbContext _context;

        public ResultsController(VotingDbContext context)
        {
            _context = context;
        }

        // 🔹 GET: api/results/election/{electionId}
        [HttpGet("election/{electionId}")]
        public async Task<IActionResult> GetElectionResults(int electionId)
        {
            var election = await _context.Elections.FindAsync(electionId);

            if (election == null)
                return NotFound("Election not found");

            // (اختياري) منع عرض النتائج قبل إغلاق الانتخابات
            if (election.IsActive)
                return BadRequest("Election is still active");

            var results = await _context.Votes
                .Where(v => v.ElectionId == electionId)
                .GroupBy(v => v.CandidateId)
                .Select(g => new
                {
                    CandidateId = g.Key,
                    VotesCount = g.Count()
                })
                .Join(_context.Candidates,
                    v => v.CandidateId,
                    c => c.Id,
                    (v, c) => new ElectionResultDto
                    {
                        CandidateName = c.Name,
                        VotesCount = v.VotesCount
                    })
                .OrderByDescending(r => r.VotesCount)
                .ToListAsync();

            return Ok(results);
        }
    }
}

