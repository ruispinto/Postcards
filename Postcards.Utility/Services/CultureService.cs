using System.Globalization;
using System.Threading;

namespace Postcards.Utility.Services
{
    public class CultureService : ICultureService
    {
        private const string DefaultCulture = "pt";

        public CultureInfo GetCulture(string? lang)
        {
            if (string.IsNullOrWhiteSpace(lang))
            {
                lang = DefaultCulture;
            }

            try
            {
                return CultureInfo.CreateSpecificCulture(lang);
            }
            catch (CultureNotFoundException)
            {
                return CultureInfo.CreateSpecificCulture(DefaultCulture);
            }
        }

        public void ApplyCulture(CultureInfo culture)
        {
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;
        }
    }
}