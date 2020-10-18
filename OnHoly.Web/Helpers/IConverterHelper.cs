using OnHoly.Common.Requests;
using OnHoly.Common.Responses;
using OnHoly.Web.Data.Entities;

namespace OnHoly.Web.Helpers
{
    public interface IConverterHelper
    {

        AssistanceRequest ToAssistanceRequest(Assistance model);
        AssistanceResponse ToAssistanceResponse(Assistance model);

        UserResponse TouserResponse(User model);
    }
}
