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
        
        [Display(Name = "User")] 
        public string FullName => $"{FirstName} {LastName}";
        
        [MaxLength(100)] 
        public string Address { get; set; }
        
        [Display(Name = "Image")] 
        public Guid ImageId { get; set; }    //TODO: Change for the correct path    

        [Display(Name = "Image")]
        public string ImageFullPath => ImageId == Guid.Empty
        ? $"https://onholy.azurewebsites.net/images/noimage.png"
        : $"https://onholy.blob.core.windows.net/users/{ImageId}";

        [Display(Name = "User Type")]    
        public UserType UserType { get; set; }    
        
        public Church Church { get; set; }    
        
        [Required]    
        public Profession Profession { get; set; }    
        
        public ICollection<Assistance> Assistances { get; set; }
    }

}
