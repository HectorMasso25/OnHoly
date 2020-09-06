using Microsoft.AspNetCore.Identity;
using OnHoly.Common.Entities;
using OnHoly.Common.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace OnHoly.Web.Data.Entities
{
    public class User : IdentityUser
    {
        //Documento
        [MaxLength(20)]
        [Required]
        public string Document { get; set; }

        //Nombre
        [Display(Name = "First Name")]
        [MaxLength(50)]
        [Required]
        public string FirstName { get; set; }

        //Apellido
        [Display(Name = "Last Name")]
        [MaxLength(50)]
        [Required]
        public string LastName { get; set; }

        //Direccion
        [MaxLength(100)]
        public string Address { get; set; }

        //Foto
        [Display(Name = "Image")]
        public Guid ImageId { get; set; }
        //TODO: Pending to put the correct paths
        [Display(Name = "Image")]
        public string ImageFullPath => ImageId == Guid.Empty
        ? $"https://localhost:44390/images/noimage.png"
        : $"https://onholy.blob.core.windows.net/users/{ImageId}";
        [Display(Name = "User Type")]
        public UserType UserType { get; set; }

        //Iglesia
        public Church Church { get; set; }

        //profesion
        public Profession Profession { get; set; }
        [Display(Name = "User")]
        public string FullName => $"{FirstName} {LastName}";
        [Display(Name = "User")]
        public string FullNameWithDocument => $"{FirstName} {LastName} - {Document}";
    }

}
