using OnHoly.Common.Responses;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace OnHoly.Common.Requests
{
    public class MeetingRequest
    {
        public int Id { get; set; }

        [Required]
        public ChurchResponse Church { get; set; }

        
        public DateTime Date { get; set; }

       
        public DateTime DateLocal => Date.ToLocalTime();
        public ICollection<AssistanceResponse> Assistances { get; set; }

        public int AssistancesNumber => Assistances == null ? 0 : Assistances.Count;
    }
}
