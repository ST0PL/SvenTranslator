using GTranslate;
using GTranslate.Translators;
using SvenTranslator.UI.Services.Interfaces;

namespace SvenTranslator.UI.Services
{
    class BingTranslatorService : ITranslatorService
    {
        private readonly List<Language> _languages =
            [.. Language.LanguageDictionary.Values
                .Where(l => l.SupportedServices.HasFlag(TranslationServices.Bing)).OrderBy(l=>l.Name)
            ];
        private readonly ITranslator _translator;

        public List<Language> Languages => _languages;
        public BingTranslatorService()
            => _translator = new BingTranslator();

        public async Task<(string, string)> TranslateAsync(string text, string to, string from)
        {
            var result = await _translator.TranslateAsync(text, to, from);
            return (result.SourceLanguage.ISO6393, result.Translation);
        }
        public async Task<(string, string)> TranslateAsync(string text, string to)
        {
            var lang = await _translator.DetectLanguageAsync(text);
            var result = await _translator.TranslateAsync(text, to, lang.ISO6391);
            return (result.SourceLanguage.ISO6391, result.Translation);
        }
    }
}
