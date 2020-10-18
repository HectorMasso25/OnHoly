using OnHoly.Common.Requests;
using OnHoly.Common.Responses;
using OnHoly.Web.Data;
using OnHoly.Web.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OnHoly.Web.Helpers
{
    public class ConverterHelper : IConverterHelper
    {
        private readonly DataContext _context;
        private readonly IConverterHelper _converterHelper;

        public ConverterHelper(DataContext context, IConverterHelper converterHelper)
        {
            _context = context;
            _converterHelper = converterHelper;
        }

        public AssistanceRequest ToAssistanceRequest(Assistance assistance)
        {
            return new AssistanceRequest
            {
                Id = assistance.Id,
                User = _converterHelper.TouserResponse(assistance.User),
                IsPresent = assistance.IsPresent
            };
        }

        public AssistanceResponse ToAssistanceResponse(Assistance assistance)
        {
            return new AssistanceResponse
            {
                Id = assistance.Id,
                User = _converterHelper.TouserResponse(assistance.User),
                IsPresent = assistance.IsPresent
            };        
         }

        public UserResponse TouserResponse(User user)
        {
            return new UserResponse
            {
                Id = user.Id,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Document = user.Document,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Address = user.Address,
                ImageId = user.ImageId,
                UserType = user.UserType
               
            };

        }
    }
}
