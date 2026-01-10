using System.Globalization;

namespace Postcards.Utility.Services
{
    public interface ICultureService
    {
        CultureInfo GetCulture(string? lang);
        void ApplyCulture(CultureInfo culture);
    }
}