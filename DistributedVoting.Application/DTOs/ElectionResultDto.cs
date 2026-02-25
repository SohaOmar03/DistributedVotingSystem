using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DistributedVoting.Application.DTOs
{
    public class ElectionResultDto
    {
        public string CandidateName { get; set; } = string.Empty;
        public int VotesCount { get; set; }
    }
}

