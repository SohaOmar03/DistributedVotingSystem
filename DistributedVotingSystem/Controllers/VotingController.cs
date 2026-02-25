using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using DistributedVoting.Infrastructure.Data;
using DistributedVoting.Domain.Entities;
using DistributedVoting.Application.DTOs;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace DistributedVotingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Voter")]
    public class VotingController : ControllerBase
    {
        private readonly VotingDbContext _context;

        public VotingController(VotingDbContext context)
        {
            _context = context;
        }

        // 🔹 POST: api/voting
        [HttpPost]
        public async Task<IActionResult> Vote(VoteDto dto)
        {
            // 1️⃣ جلب المستخدم من التوكن
            var username = User.FindFirstValue(ClaimTypes.Name);

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username);

            if (user == null)
                return Unauthorized();

            // 2️⃣ جلب المرشح + الانتخابات
            var candidate = await _context.Candidates
                .Include(c => c.Election)
                .FirstOrDefaultAsync(c => c.Id == dto.CandidateId);

            if (candidate == null)
                return NotFound("Candidate not found");

            var election = candidate.Election;

            // 3️⃣ التحقق من حالة الانتخابات
            if (!election.IsActive ||
DateTime.Now < election.StartDate ||
DateTime.Now > election.EndDate)
            {
    return BadRequest("Election is not active");
}

// 4️⃣ منع التصويت المكرر
bool alreadyVoted = await _context.Votes.AnyAsync(v =>
    v.UserId == user.Id &&
    v.ElectionId == election.Id);

if (alreadyVoted)
    return BadRequest("You have already voted in this election");

// 5️⃣ تسجيل التصويت
var vote = new Vote
{
    UserId = user.Id,
    CandidateId = candidate.Id,
    ElectionId = election.Id,
    VoteDate = DateTime.Now
};

_context.Votes.Add(vote);
await _context.SaveChangesAsync();

return Ok("Vote submitted successfully");
        }
    }
}

