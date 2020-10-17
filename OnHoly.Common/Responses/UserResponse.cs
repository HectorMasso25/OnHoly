using OnHoly.Common.Enums;
using System;

namespace OnHoly.Common.Responses
{
    public class UserResponse
    {
        public string Id { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Document { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Address { get; set; }
        public Guid ImageId { get; set; }
        public string ImageFullPath => ImageId == Guid.Empty
            ? $"https://onholy.azurewebsites.net/images/noimage.png"
            : $"https://onholy.blob.core.windows.net/users/{ImageId}";
        public UserType UserType { get; set; }
        public ChurchResponse Church { get; set; }
        public ProfessionResponse Profession { get; set; }
        public string FullName => $"{FirstName} {LastName}";
        public string FullNameWithDocument => $"{FirstName} {LastName} - {Document}";
    }
}
