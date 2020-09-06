using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace OnHoly.Web.Helpers
{
    public interface ICombosHelper
    {
        IEnumerable<SelectListItem> GetComboProfessions();

        IEnumerable<SelectListItem> GetComboCamps();

        IEnumerable<SelectListItem> GetComboDistricts(int campId);

        IEnumerable<SelectListItem> GetComboChurches(int districtId);

    }
}
