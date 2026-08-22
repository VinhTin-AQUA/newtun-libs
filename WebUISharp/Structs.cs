using System.Runtime.InteropServices;

namespace WebUISharp
{
    [StructLayout(LayoutKind.Sequential)]
    public struct webui_event_t
    {
        internal UIntPtr window;
        internal UIntPtr event_type;
        internal IntPtr element;
        internal UIntPtr event_number;
        internal UIntPtr bind_id;
        internal UIntPtr client_id;
        internal UIntPtr connection_id;
        internal IntPtr cookies;

        // Helper methods
        internal string? GetElement()
        {
            return Marshal.PtrToStringAnsi(element);
        }

        internal string? GetCookies()
        {
            return Marshal.PtrToStringAnsi(cookies);
        }
    }
}