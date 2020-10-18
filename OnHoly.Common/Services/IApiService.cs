using OnHoly.Common.Models;
using OnHoly.Common.Requests;
using OnHoly.Common.Responses;
using System.IO;
using System.Threading.Tasks;

namespace OnHoly.Common.Services
{
    public interface IApiService
    {
        Task<Response> GetListAsync<T>(string urlBase, string servicePrefix, string controller);
        Task<Response> GetTokenAsync(string urlBase, string servicePrefix, string controller, TokenRequest request);

        Task<Response> GetMeeting(string urlBase, string servicePrefix, string controller, string token);
        Task<Response> PostMeeting(string urlBase, string servicePrefix, string controller, string token, MeetingRequest meetingRequest);

        Task<Response> RegisterUserAsync(string urlBase, string servicePrefix, string controller, UserRequest userRequest);
        Task<Response> RecoverPasswordAsync(string urlBase, string servicePrefix, string controller, EmailRequest emailRequest);
        Task<Response> ModifyUserAsync(string urlBase, string servicePrefix, string controller, UserRequest userRequest, string token);
        Task<Response> ChangePasswordAsync(string urlBase, string servicePrefix, string controller, ChangePasswordRequest changePasswordRequest, string token);

        Task<RandomUsers> GetRandomUser(string urlBase, string servicePrefix); 
        Task<Stream> GetPictureAsync(string urlBase, string servicePrefix);
    }
}
