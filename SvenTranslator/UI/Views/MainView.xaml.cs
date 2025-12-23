using SvenTranslator.UI.Services.Interfaces;
using SvenTranslator.UI.ViewModels;
using System.Windows.Controls;

namespace SvenTranslator.UI.Views
{
    public partial class MainView : UserControl
    {
        public MainView(ITranslatorService translatorService)
        {
            DataContext = new MainViewModel(translatorService);
            InitializeComponent();
        }
    }
}
