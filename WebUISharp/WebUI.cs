using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;

namespace WebUISharp
{
    public class WebUI
    {
        public static string? GetUrl(UIntPtr window)
        {
            return MarshalHelper.PtrToString(NativeMethods.webui_get_url(window));
        }

        public static string? GetLastErrorMessage()
        {
            return MarshalHelper.PtrToString(NativeMethods.webui_get_last_error_message());
        }

        public static string? GetMimeType(string file)
        {
            return MarshalHelper.PtrToString(NativeMethods.webui_get_mime_type(file));
        }

        public static string? Encode(string str)
        {
            return MarshalHelper.PtrToString(NativeMethods.webui_encode(str));
        }

        public static string? Decode(string str)
        {
            return MarshalHelper.PtrToString(NativeMethods.webui_decode(str));
        }

        public static string? StartServer(UIntPtr window, string content)
        {
            return MarshalHelper.PtrToString(NativeMethods.webui_start_server(window, content));
        }
        
        public static void WebuiRun(UIntPtr window, string script)
        {
            NativeMethods.webui_run(window, script);
        }
        
        public static IntPtr Malloc(UIntPtr size)
        {
            return NativeMethods.webui_malloc(size);
        }

        public static void Free(IntPtr ptr)
        {
            NativeMethods.webui_free(ptr);
        }

        public static void MemCpy(IntPtr dest, IntPtr src, UIntPtr count)
        {
            NativeMethods.webui_memcpy(dest, src, count);
        }
        
        public static bool Script(UIntPtr window, string script, out string? result, uint timeout = 0)
        {
            const int bufferSize = 65536;
            var buffer = new StringBuilder(bufferSize);
            var success = NativeMethods.webui_script(window, script, timeout, buffer, bufferSize);
            result = success ? buffer.ToString() : null;
            return success;
        }

        public static bool ScriptClient(ref webui_event_t e, string script, out string? result, uint timeout = 0)
        {
            const int bufferSize = 65536;
            var buffer = new StringBuilder(bufferSize);
            var success = NativeMethods.webui_script_client(ref e, script, timeout, buffer, bufferSize);
            result = success ? buffer.ToString() : null;
            return success;
        }

        #region send data

        // Hàm gửi một đối tượng T duy nhất
        public static void SendRaw<T>(UIntPtr window, string function, T data)
        {
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
            string json = JsonSerializer.Serialize(data, options);
            byte[] jsonBytes = Encoding.UTF8.GetBytes(json);
    
            var ptr = Marshal.AllocHGlobal(jsonBytes.Length);
            try
            {
                Marshal.Copy(jsonBytes, 0, ptr, jsonBytes.Length);
                NativeMethods.webui_send_raw(window, function, ptr, (UIntPtr)jsonBytes.Length);
            }
            finally
            {
                Marshal.FreeHGlobal(ptr);
            }
        }
        
        public static void SendRaw<T>(UIntPtr window, string function, T[] data) where T : struct
        {
            var size = Marshal.SizeOf(typeof(T));
            var totalSize = data.Length * size;
            var ptr = Marshal.AllocHGlobal(totalSize);

            try
            {
                for (var i = 0; i < data.Length; i++)
                {
                    var elementPtr = IntPtr.Add(ptr, i * size);
                    Marshal.StructureToPtr(data[i], elementPtr, false);
                }

                NativeMethods.webui_send_raw(window, function, ptr, (UIntPtr)totalSize);
            }
            finally
            {
                Marshal.FreeHGlobal(ptr);
            }
        }

        public static void SendRawClient<T>(ref webui_event_t e, string function, T[] data) where T : struct
        {
            var size = Marshal.SizeOf(typeof(T));
            var totalSize = data.Length * size;
            var ptr = Marshal.AllocHGlobal(totalSize);

            try
            {
                for (var i = 0; i < data.Length; i++)
                {
                    var elementPtr = IntPtr.Add(ptr, i * size);
                    Marshal.StructureToPtr(data[i], elementPtr, false);
                }

                NativeMethods.webui_send_raw_client(ref e, function, ptr, (UIntPtr)totalSize);
            }
            finally
            {
                Marshal.FreeHGlobal(ptr);
            }
        }

        // Overload for byte arrays (most common use case)
        public static void SendRaw(UIntPtr window, string function, byte[] data)
        {
            var ptr = Marshal.AllocHGlobal(data.Length);
            try
            {
                Marshal.Copy(data, 0, ptr, data.Length);
                NativeMethods.webui_send_raw(window, function, ptr, (UIntPtr)data.Length);
            }
            finally
            {
                Marshal.FreeHGlobal(ptr);
            }
        }

        public static void SendRawClient(ref webui_event_t e, string function, byte[] data)
        {
            var ptr = Marshal.AllocHGlobal(data.Length);
            try
            {
                Marshal.Copy(data, 0, ptr, data.Length);
                NativeMethods.webui_send_raw_client(ref e, function, ptr, (UIntPtr)data.Length);
            }
            finally
            {
                Marshal.FreeHGlobal(ptr);
            }
        }

        // Overload for string (UTF-8)
        public static void SendRawString(UIntPtr window, string function, string data)
        {
            var bytes = Encoding.UTF8.GetBytes(data);
            SendRaw(window, function, bytes);
        }

        public static void SendRawStringClient(ref webui_event_t e, string function, string data)
        {
            var bytes = Encoding.UTF8.GetBytes(data);
            SendRawClient(ref e, function, bytes);
        }

        #endregion
        
        #region window
        
        public static UIntPtr CreateNewWindow()
        {
            var window = NativeMethods.webui_new_window();
            return window;
        }

        public static void SetConfig(WebuiConfig config, bool status)
        {
            NativeMethods.webui_set_config(config, status);
        }
        
        public static void SetEventBlocking(UIntPtr window, bool status)
        {
            NativeMethods.webui_set_event_blocking(window, status);
        }
        
        public static bool WebuiSetRootFolder(UIntPtr window, string path)
        {
            var r = NativeMethods.webui_set_root_folder(window, path);
            return r;
        }
        
        public static bool Show(UIntPtr window, string content, WebuiBrowser browser = WebuiBrowser.AnyBrowser)
        {
            if (browser == WebuiBrowser.AnyBrowser)
                return NativeMethods.webui_show(window, content);
            return NativeMethods.webui_show_browser(window, content, (UIntPtr)browser);
        }
        
        public static void WebUIWait()
        {
            NativeMethods.webui_wait();
        }
        
        public static IntPtr GetHWND(UIntPtr window)
        {
            return NativeMethods.webui_get_hwnd(window);
        }

        public static void WebuiSetSize(UIntPtr window, uint width, uint height)
        {
            NativeMethods.webui_set_size(window, width, height);
        }
        
        public static void WebuiSetMinimumSize(UIntPtr window, uint width, uint height)
        {
            NativeMethods.webui_set_minimum_size(window, width, height);
        }
        
        public static void WebuiSetPosition(UIntPtr window, uint width, uint height)
        {
            NativeMethods.webui_set_position(window, width, height);
        }
        
        public static void WebuiSetCenter(UIntPtr window)
        {
            NativeMethods.webui_set_center(window);
        }
        
        #endregion
    }
}