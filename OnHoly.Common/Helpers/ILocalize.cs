using System.Globalization;

namespace OnHoly.Common.Helpers
{
    public interface ILocalize
    {
        CultureInfo GetCurrentCultureInfo();
        void SetLocale(CultureInfo ci);
    }
}
