using GTranslate;

namespace SvenTranslator.UI.Services.Interfaces
{
    public interface ITranslatorService
    {
        public List<Language> Languages { get; }
        Task<(string, string)> TranslateAsync(string text, string to, string from);
        Task<(string, string)> TranslateAsync(string text, string to);
    }
}
