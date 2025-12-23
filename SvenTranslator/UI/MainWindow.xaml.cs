using SvenTranslator.UI;
using SvenTranslator.UI.Views;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;

namespace SvenTranslator
{
    public partial class MainWindow : Window
    {
        private const int WM_HOTKEY = 0x0312;
        private const uint MOD_NONE = 0x0000;
        private const int HOTKEY_ID = 9000;
        private nint _windowHandle;
        private HwndSource _source = null!;
        private const int VK_NUMPAD0 = 0x60;

        private TextBox? _textBlock = null;

        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        [DllImport("user32.dll", SetLastError = true)]
        static extern bool SetForegroundWindow(IntPtr hWnd);

        public MainWindow(MainView mainView)
        {
            InitializeComponent();
            Loaded += (_, _) => _textBlock = TreeTools.FindVisualChild<TextBox>(this); ;
            contentControl.Content = mainView;
        }

        private void CreateKeyHook()
        {
            _windowHandle = new WindowInteropHelper(this).Handle;
            _source = HwndSource.FromHwnd(_windowHandle);
            _source.AddHook(HwndHook);
            RegisterHotKey(_windowHandle, HOTKEY_ID, MOD_NONE, VK_NUMPAD0);
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            CreateKeyHook();
        }

        private IntPtr HwndHook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            switch (msg)
            {
                case WM_HOTKEY:
                    switch (wParam.ToInt32())
                    {
                        case HOTKEY_ID:
                            int vkey = ((int)lParam >> 16) & 0xFFFF;

                            if (vkey == VK_NUMPAD0)
                                FocusInput();

                            handled = true;
                            break;
                    }
                    break;
            }
            return IntPtr.Zero;
        }
        private void FocusInput()
        {
            SetForegroundWindow(_windowHandle);
            _textBlock?.Focus();
        }
        private void Border_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (e.LeftButton == System.Windows.Input.MouseButtonState.Pressed)
                DragMove();
        }
        protected override void OnClosed(EventArgs e)
        {
            _source.RemoveHook(HwndHook);
            UnregisterHotKey(_windowHandle, HOTKEY_ID);
            base.OnClosed(e);
        }
    }
}
