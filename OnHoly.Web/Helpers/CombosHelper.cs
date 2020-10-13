using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OnHoly.Web.Data;
using OnHoly.Web.Data.Entities;
using System.Collections.Generic;
using System.Linq;

namespace OnHoly.Web.Helpers
{
    public class CombosHelper : ICombosHelper
    {
        private readonly DataContext _context;

        public CombosHelper(DataContext context)
        {
            _context = context;
        }

        public IEnumerable<SelectListItem> GetComboProfessions()
        {
            List<SelectListItem> list = _context.Professions.Select(t => new SelectListItem
            {
                Text = t.Name,
                Value = $"{t.Id}"
            })
                .OrderBy(t => t.Text)
                .ToList();

            list.Insert(0, new SelectListItem
            {
                Text = "[Select a Profession...]",
                Value = "0"
            });
            return list;
        }

        public IEnumerable<SelectListItem> GetComboChurches(int districtId)
        {
            List<SelectListItem> list = new List<SelectListItem>();
            District district = _context.Districts
            .Include(d => d.Churches)
            .FirstOrDefault(d => d.Id == districtId);
            if (district != null)
            {
                list = district.Churches.Select(t => new SelectListItem
                {
                    Text = t.Name,
                    Value = $"{t.Id}"
                })

            .OrderBy(t => t.Text)
            .ToList();
            }
            list.Insert(0, new SelectListItem
            {
                Text = "[Select a Church...]",
                Value = "0"
            });
            return list;
        }
        public IEnumerable<SelectListItem> GetComboCamps()
        {
            List<SelectListItem> list = _context.Camps.Select(t => new SelectListItem
            {
                Text = t.Name,
                Value = $"{t.Id}"
            })
            .OrderBy(t => t.Text)
            .ToList();
            list.Insert(0, new SelectListItem
            {
                Text = "[Select a Camp...]",
                Value = "0"
            });
            return list;
        }
        public IEnumerable<SelectListItem> GetComboDistricts(int campId)
        {
            List<SelectListItem> list = new List<SelectListItem>();
            Camp camp = _context.Camps
            .Include(c => c.Districts)
            .FirstOrDefault(c => c.Id == campId);
            if (camp != null)
            {
                list = camp.Districts.Select(t => new SelectListItem
                {
                    Text = t.Name,

                    Value = $"{t.Id}"
                })
                .OrderBy(t => t.Text)
                .ToList();
            }
            list.Insert(0, new SelectListItem
            {
                Text = "[Select a District...]",
                Value = "0"
            });
            return list;
        }
    }
}
