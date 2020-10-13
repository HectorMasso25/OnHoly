using System.Collections.Generic;
using System.Linq;

namespace OnHoly.Common.Responses
{
    public class DistrictResponse
    {
        public int Id { get; set; }


        public string Name { get; set; }


        public int IdCamp { get; set; }


        public CampResponse Camp { get; set; }

        public ICollection<ChurchResponse> Churches { get; set; }

        public int ChurchesNumber => Churches == null
            ? 0 : Churches.Count;

        public int UsersNumber => Churches == null ? 0 : Churches.Sum(c => c.UsersNumber);
    }
}
