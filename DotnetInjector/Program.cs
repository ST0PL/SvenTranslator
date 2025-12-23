using InjectDotnet;
using System.Diagnostics;

namespace DotnetInjector
{
    internal unsafe class Program
    {

        static void Main(string[] args)
        {
            Write("Waiting for Sven Co-op process...");
            Process? target;
            do
            {
                target = Process.GetProcesses().Where(p => p.ProcessName.Contains("svencoop")).FirstOrDefault();
                Thread.Sleep(1000);
            } while (target == null);
            
            Write("Injecting...");

            target.Inject(
                "SvenTranslator.runtimeconfig.json",
                "SvenTranslator.dll",
                "SvenTranslator.ChatManager, SvenTranslator",
                "Init",
                string.Empty);

            Write("Done.");
        }
        static void Write(string? value)
        {
            Console.Clear();
            Console.WriteLine(value);
        }
    }
}
