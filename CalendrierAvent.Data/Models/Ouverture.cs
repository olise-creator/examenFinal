using System;
using System.Collections.Generic;
using System.Text;

namespace CalendrierAvent.Data.Models
{
    public class Ouverture
    {
        public int CaseId {  get; set; }
        public int ParticipantId { get; set; }
        public Case? Case { get; set; }
        public Participant? Participant { get; set; }
        public DateTime dateOuverture { get; set; }
       
    }
}
