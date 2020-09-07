using OnHoly.Common.Responses;

namespace OnHoly.Web.Helpers
{
    public interface IMailHelper
    {
        Response SendMail(string to, string subject, string body);
    }
}
