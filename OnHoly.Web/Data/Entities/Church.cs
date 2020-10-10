using Newtonsoft.Json;
using OnHoly.Web.Data.Entities;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnHoly.Common.Entities
{
    public class Church
    {
        public int Id { get; set; }

        [Display(Name = "Church")]
        [MaxLength(50)]
        [Required]
        public string Name { get; set; }

        [JsonIgnore]
        [NotMapped]
        public int IdDistrict { get; set; }

        [JsonIgnore]
        [Required]
        public District District { get; set; }

        [JsonIgnore]
        public ICollection<User> Users { get; set; }

        [JsonIgnore] 
        public ICollection<Meeting> Meetings { get; set; }
        
        [Display(Name = "# Users")]
        public int UsersNumber => Users == null ? 0 : Users.Count;
    }

}
