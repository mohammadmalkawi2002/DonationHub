using DonationHub.Application.Common.Constants;
using DonationHub.Application.Common.Interfaces;

namespace DonationHub.Api.Services
{
    public class CurrentLanguage(IHttpContextAccessor httpContextAccessor) : ICurrentLanguage
    {

        private string? AcceptLanguage => httpContextAccessor.HttpContext?.Request.Headers.AcceptLanguage.ToString().Trim();

        public string Language => string.Equals(
            AcceptLanguage,
            SupportedLanguages.Arabic,
            StringComparison.OrdinalIgnoreCase)
            ? SupportedLanguages.Arabic
            : SupportedLanguages.English;


    }
}
