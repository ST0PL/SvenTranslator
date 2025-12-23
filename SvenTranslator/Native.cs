using System.Runtime.InteropServices;

namespace SvenTranslator
{
    internal static class Native
    {
        [DllImport("kernel32.dll")]
        public static extern bool AllocConsole();

        [DllImport("kernel32.dll")]
        public static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("kernel32.dll")]
        public static extern bool VirtualProtect(IntPtr lpAddress, UIntPtr dwSize, uint flNewProtect, out uint lpflOldProtect);

        public const uint PAGE_EXECUTE_READWRITE = 0x40;

        /// <summary>
        /// Modifies original message check function with adding a hook
        /// </summary>
        /// <param name="hookAddr"></param>
        /// <returns>Pointer to the modified original function</returns>
        public static IntPtr CreateMessageCheckHook(IntPtr origAddr, IntPtr hookAddr)
        {
            int patchLength = 25;

            IntPtr afterJmpAddr = origAddr + 5;

            IntPtr modifiedFuncPtr = Marshal.AllocHGlobal(34);

            byte[] modifiedFuncBytes =
            [
                0x8B, 0x44, 0x24, 0x04, // mov eax,[esp+04]
                0x85, 0xC0, // test eax,eax
                0x50, // push eax (add message pointer to stack)
                0xE8, .. BitConverter.GetBytes((int)(hookAddr - (modifiedFuncPtr+12))), // call [hookAddr]
                0x83, 0xC4, 0x04, // add esp, 4 (clear message pointer from stack to restore the state before the call)
                0x74, 0x0E, // je 0E
                0x80, 0x38, 0x00, // cmp byte ptr [eax],00 { 0 }
                0x74, 0x09, // je 09
                0x89, 0x44, 0x24, 0x04, // mov [esp+04],eax
                0xE9, ..BitConverter.GetBytes((int)(GetModuleHandle("hw.dll")+ 0x163A0 - (modifiedFuncPtr+31))), // jmp [hw.dll+163A0]
                0x33, 0xC0, // xor eax,eax
                0xC3 // ret
            ];

            VirtualProtect(modifiedFuncPtr, (nuint)modifiedFuncBytes.Length, PAGE_EXECUTE_READWRITE, out _);
            Marshal.Copy(modifiedFuncBytes, 0, modifiedFuncPtr, modifiedFuncBytes.Length);

            byte[] jmpBytes = // jmp [modifiedFuncPtr]
                [0xE9, .. BitConverter.GetBytes((int)(modifiedFuncPtr - afterJmpAddr)), .. Enumerable.Range(0, patchLength - 5).Select(_ => (byte)0x90)];

            VirtualProtect(origAddr, (nuint)patchLength, PAGE_EXECUTE_READWRITE, out var oldProtect);
            Marshal.Copy(jmpBytes, 0, origAddr, jmpBytes.Length);
            VirtualProtect(origAddr, (nuint)patchLength, oldProtect, out _);

            return modifiedFuncPtr;
        }
    }
}
