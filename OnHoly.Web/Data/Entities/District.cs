using Newtonsoft.Json;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace OnHoly.Common.Entities
{
    public class District
    {
        public int Id { get; set; }
        
        [Display(Name = "District")] 
        [MaxLength(50)] 
        [Required] 
        public string Name { get; set; }

        [JsonIgnore]
        [NotMapped]
        public int IdCamp { get; set; }

        [JsonIgnore] 
        [Required] 
        public Camp Camp { get; set; }
        
        public ICollection<Church> Churches { get; set; }
        
        [Display(Name = "# Churches")] 
        public int ChurchesNumber => Churches == null 
            ? 0 : Churches.Count;
        
        [Display(Name = "# Users")] 
        public int UsersNumber => Churches == null ? 0 : Churches.Sum(c => c.UsersNumber);
    }
}
