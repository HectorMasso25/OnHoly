using OnHoly.Common.Responses;
using System.ComponentModel.DataAnnotations;

namespace OnHoly.Common.Requests
{
    public class AssistanceRequest
    {
        public int Id { get; set; }

        [Required]
        public UserResponse User { get; set; }

        [Required]
        public MeetingResponse Meeting { get; set; }

        public bool IsPresent { get; set; }
    }
}
