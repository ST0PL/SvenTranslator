using SvenTranslator.UI;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using static SvenTranslator.Native;

namespace SvenTranslator
{
    public static unsafe class ChatManager
    {

        private delegate void SendMessageDelegate();

        private static SendMessageDelegate SendMessage_original = null!;

        public delegate void NewMessageEventHandler(Message message);
        public static event NewMessageEventHandler? OnMessageReceived;

        private static string PreviousMessage = null!;

        public static int Init(IntPtr args, int size)
        {
#if DEBUG
            AllocConsole();
            Console.WriteLine("Press any key to start...");
            Console.ReadLine();
#endif
            App.Start();
            return 0x00;
        }

        public static void CreateChatHook()
        {
            SendMessage_original = Marshal.GetDelegateForFunctionPointer<SendMessageDelegate>(Configuration.Config.WriteClientBufferPtr);
            var hookFunction = (nint)(delegate* unmanaged[Cdecl]<IntPtr, void>)&CheckMessage_Hook;
            _ = CreateMessageCheckHook(Configuration.Config.CheckMessagePtr, hookFunction);
        }

        public static void SendChatMessage(byte[] buffer)
        {
            WriteStringToMemory(Configuration.Config.ClientMessageBufferPtr, buffer);
            SendMessage_original();
        }

        [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
        private static void CheckMessage_Hook(IntPtr message)
        {
            if (message == IntPtr.Zero)
                return;

            var currentMessage = Marshal.PtrToStringUTF8(message);
            if (PreviousMessage != currentMessage)
            {
                PreviousMessage = currentMessage;
                if (currentMessage!.Contains(": "))
                {
                    var splitted = currentMessage.Split(": ");
                    App.UIDispatcher?.Invoke(() => OnMessageReceived?.Invoke(new Message(splitted[0], string.Join(": ", splitted[1..]))));
                }
                else
                    App.UIDispatcher?.Invoke(() => OnMessageReceived?.Invoke(new Message("System", currentMessage)));
            }
        }

        private static void WriteStringToMemory(IntPtr address, byte[] buffer)
        {
            Marshal.Copy(buffer, 0, address, buffer.Length);
            Marshal.WriteByte(address + buffer.Length, 0);
        }
    }
}
