using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DistributedVoting.Domain.Entities
{
    public class Vote
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public int CandidateId { get; set; }
        public Candidate Candidate { get; set; } = null!;

        public int ElectionId { get; set; }
        public Election Election { get; set; } = null!;

        public DateTime VoteDate { get; set; } = DateTime.UtcNow;
    }
}

