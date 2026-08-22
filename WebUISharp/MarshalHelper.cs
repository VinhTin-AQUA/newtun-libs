using System.Runtime.InteropServices;

namespace WebUISharp
{
    internal class MarshalHelper
    {
        internal static string PtrToString(IntPtr ptr)
        {
            return Marshal.PtrToStringUTF8(ptr) ?? string.Empty;
        }
    }
}