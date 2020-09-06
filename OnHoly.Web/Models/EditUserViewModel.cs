using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OnHoly.Web.Models
{
    public class EditUserViewModel
    {
        public string Id { get; set; }
        [MaxLength(20)]
        [Required]
        public string Document { get; set; }
        [Display(Name = "First Name")]
        [MaxLength(50)]
        [Required]
        public string FirstName { get; set; }

        [Display(Name = "Last Name")]
        [MaxLength(50)]
        [Required]
        public string LastName { get; set; }
        [MaxLength(100)]
        public string Address { get; set; }
        [Display(Name = "Phone Number")]
        [MaxLength(20)]
        public string PhoneNumber { get; set; }
        [Display(Name = "Image")]
        public Guid ImageId { get; set; }
        [Display(Name = "Image")]
        public string ImageFullPath => ImageId == Guid.Empty
        ? $"https://OnSalemasso.azurewebsites.net/images/noimage.png"
        : $"https://onsalemasso.blob.core.windows.net/users/{ImageId}";
        [Display(Name = "Image")]
        public IFormFile ImageFile { get; set; }

        [Required]
        [Display(Name = "Camp")]
        [Range(1, int.MaxValue, ErrorMessage = "You must select a Camp.")]
        public int CampId { get; set; }
        public IEnumerable<SelectListItem> Camps { get; set; }

        [Required]
        [Display(Name = "District")]
        [Range(1, int.MaxValue, ErrorMessage = "You must select a District.")]
        public int DistrictId { get; set; }
        public IEnumerable<SelectListItem> Districts { get; set; }

        [Required]
        [Display(Name = "Church")]
        [Range(1, int.MaxValue, ErrorMessage = "You must select a Church.")]
        public int ChurchId { get; set; }
        public IEnumerable<SelectListItem> Churches { get; set; }

        [Required]
        [Display(Name = "Profession")]
        [Range(1, int.MaxValue, ErrorMessage = "You must select a Profession.")]
        public int ProfessionId { get; set; }
        public IEnumerable<SelectListItem> Professions { get; set; }

    }
}
