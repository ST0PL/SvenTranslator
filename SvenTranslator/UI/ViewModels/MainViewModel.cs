using SvenTranslator.UI.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using SvenTranslator.UI.Services.Interfaces;
using System.Windows.Input;
using System.Text;
using Language = GTranslate.Language;

namespace SvenTranslator.UI.ViewModels
{
    internal class MainViewModel : INotifyPropertyChanged
    {
        private string _text = string.Empty;
        public event PropertyChangedEventHandler? PropertyChanged;
        private ITranslatorService _translatorService = new GoogleTranslatorService();
        private bool _isSendButtonEnabled = true;
        private bool _translateSystemMessages = false;
        private ICommand? _sendMessageCommand;
        private ICommand? _clearCommand;
        private Language _selfLanguage = null!;


        public ObservableCollection<Message> Messages { get; set; }
        public ObservableCollection<Message> Exceptions { get; set; }
        public List<Language> LangCodes { get; set; }

        public Language SelfLanguage
        {
            get => _selfLanguage;
            set
            {
                _selfLanguage = value;
                OnPropertyChanged();
            }
        }

        public Language ChatLanguage { get; set; } = null!;

        public ICommand SendMessageCommand
            => _sendMessageCommand ??=
                new RelayCommand(async _ => await SendMessage(), _=>
                    !string.IsNullOrWhiteSpace(Text) && IsSendButtonEnabled && SelfLanguage != null);

        public ICommand ClearCommand
            => _clearCommand ??= new RelayCommand(_ =>
            {
                Messages.Clear();
                Exceptions.Clear();
            }, _ => Messages.Count > 0 || Exceptions.Count > 0);


        public bool IsSendButtonEnabled
        {
            get => _isSendButtonEnabled;
            set
            {
                _isSendButtonEnabled = value;
                OnPropertyChanged();
            }
        }
        public bool TranslateSystemMessages
        {
            get => _translateSystemMessages;
            set
            {
                _translateSystemMessages = value;
                OnPropertyChanged();
            }
        }
        public string Text
        {
            get => _text;
            set
            {
                _text = value;
                OnPropertyChanged();
            }
        }

        public MainViewModel(ITranslatorService translatorService)
        {
            Messages = new();
            Exceptions = new();
            ChatManager.OnMessageReceived += AddMessage;
            _translatorService = translatorService;
            LangCodes = _translatorService.Languages;
        }

        private async Task SendMessage()
        {
            IsSendButtonEnabled = false;
            try
            {
                var (_, text) = await _translatorService.TranslateAsync(Text, SelfLanguage.ISO6391);
                ChatManager.SendChatMessage(Encoding.UTF8.GetBytes(text));
                Text = string.Empty;
            }
            catch(Exception ex) { LogException(ex); }
            finally { IsSendButtonEnabled = true; }
        }

        private async void AddMessage(Message message)
        {
            try
            {
                if (ChatLanguage == null || (message.Sender.Equals("System") && !_translateSystemMessages))
                    return;

                (message.Lang, message.Text) = await _translatorService.TranslateAsync(message.Text, ChatLanguage.ISO6391);
                Messages.Add(message);
            }
            catch (Exception ex) { LogException(ex); }
        }

        void LogException(Exception ex)
            => Exceptions.Add(new Message(ex.GetType().Name, ex.Message));

        private void OnPropertyChanged([CallerMemberName] string? property = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
    }
}
