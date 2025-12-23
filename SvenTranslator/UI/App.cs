using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SvenTranslator.UI.Services;
using SvenTranslator.UI.Services.Interfaces;
using SvenTranslator.UI.Views;
using System.Windows;
using System.Windows.Threading;

namespace SvenTranslator.UI
{
    internal static class App
    {
        private static Thread? UIThread;
        public static Dispatcher? UIDispatcher { get; private set; }
        private static bool Started = false;
        public static async void Start()
        {
            if (Started)
                return;
            await Configuration.InitAsync("TranslatorConfig.json");
            ChatManager.CreateChatHook();
            var host = Host.CreateDefaultBuilder().ConfigureServices(s =>
            {
                s.AddSingleton<ITranslatorService, BingTranslatorService>();
                s.AddSingleton<MainView>();
                s.AddSingleton<MainWindow>();
            }).Build();
            UIThread = new Thread(() =>
            {
                UIDispatcher = Dispatcher.CurrentDispatcher;
                var app = new Application();
                app.Run(host.Services.GetRequiredService<MainWindow>());

            });
            UIThread.SetApartmentState(ApartmentState.STA);
            UIThread.IsBackground = true;
            UIThread.Start();
            Started = true;
        }
    }
}
