using Newtonsoft.Json;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OnHoly.Web.Data.Entities
{
    public class Profession
    {
        public int Id { get; set; }

        [Display(Name = "Profession")]
        [MaxLength(50)]
        [Required]
        public string Name { get; set; }

        [JsonIgnore]
        public ICollection<User> Users { get; set; }

        [Display(Name = "# Users")]
        public int UsersNumber => Users == null ? 0 : Users.Count;

    }
}
