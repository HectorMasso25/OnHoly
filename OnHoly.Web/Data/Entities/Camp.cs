using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace OnHoly.Web.Data.Entities
{
    public class Camp
    {
        public int Id { get; set; }

        [Display(Name = "Camp")]
        [MaxLength(50)]
        [Required]
        public string Name { get; set; }

        public ICollection<District> Districts { get; set; }

        [Display(Name = "# Districts")]
        public int DistrictsNumber => Districts == null ? 0 : Districts.Count;

        [Display(Name = "# Churches")]
        public int ChurchesNumber => Districts == null ? 0 : Districts.Sum(d => d.ChurchesNumber);

        [Display(Name = "# Users")]
        public int UsersNumber => Districts == null ? 0 : Districts.Sum(d => d.UsersNumber);
    }

}
