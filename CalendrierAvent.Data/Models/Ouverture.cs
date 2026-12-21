using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CalendrierAvent.Data.Models
{
    [PrimaryKey(nameof(ParticipantId), nameof(CaseId))]
    public class Ouverture
    {
        public int CaseId { get; set; }

        public Case? Cases{ get; set; }

        public int ParticipantId { get; set; }

        public Participant? Participant { get; set; }


        public DateTime date => date.Date;

        public TimeSpan temps => date.TimeOfDay;
    
    }
}
