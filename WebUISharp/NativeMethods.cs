using System.Runtime.InteropServices;
using System.Text;

namespace WebUISharp
{
    public class NativeMethods
    {
        internal const string WebUIBinLib = "webui-2";
        
        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern UIntPtr webui_bind(UIntPtr window, string element, IntPtr func);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_set_context(UIntPtr window, string element, IntPtr context);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern IntPtr webui_get_context(ref webui_event_t e);
        
        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern UIntPtr webui_get_best_browser(UIntPtr window);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern bool webui_browser_exist(UIntPtr browser);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_set_browser_folder(string path);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_set_runtime(UIntPtr window, UIntPtr runtime);
        
        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_set_close_handler_wv(UIntPtr window, IntPtr close_handler);
        
        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_set_config(WebuiConfig option, [MarshalAs(UnmanagedType.I1)] bool status);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_set_event_blocking(UIntPtr window, [MarshalAs(UnmanagedType.I1)] bool status);
        
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        internal delegate void webui_callback_t(ref webui_event_t e);

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal delegate bool webui_close_handler_t(UIntPtr window);

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        internal delegate IntPtr webui_file_handler_t(string filename, ref int length);

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        internal delegate IntPtr webui_file_handler_window_t(UIntPtr window, string filename, ref int length);

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate void webui_interface_callback_t(UIntPtr window, UIntPtr event_type, IntPtr element,
            UIntPtr event_number, UIntPtr bind_id);

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        internal delegate void webui_logger_t(UIntPtr level, IntPtr log, IntPtr user_data);
        
        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern IntPtr webui_encode(string str);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern IntPtr webui_decode(string str);
        
        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern UIntPtr webui_get_last_error_number();

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern IntPtr webui_get_last_error_message();
        
        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern UIntPtr webui_get_count(ref webui_event_t e);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern long webui_get_int_at(ref webui_event_t e, UIntPtr index);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern long webui_get_int(ref webui_event_t e);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern double webui_get_float_at(ref webui_event_t e, UIntPtr index);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern double webui_get_float(ref webui_event_t e);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern IntPtr webui_get_string_at(ref webui_event_t e, UIntPtr index);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern IntPtr webui_get_string(ref webui_event_t e);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern bool webui_get_bool_at(ref webui_event_t e, UIntPtr index);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern bool webui_get_bool(ref webui_event_t e);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern UIntPtr webui_get_size_at(ref webui_event_t e, UIntPtr index);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern UIntPtr webui_get_size(ref webui_event_t e);
        
        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern bool webui_set_root_folder(UIntPtr window, string path);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern bool webui_set_default_root_folder(string path);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_set_file_handler(UIntPtr window, IntPtr handler);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_set_file_handler_window(UIntPtr window, IntPtr handler);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void
            webui_interface_set_response_file_handler(UIntPtr window, IntPtr response, int length);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern IntPtr webui_get_mime_type(string file);
        
        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_set_icon(UIntPtr window, string icon, string icon_type);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_set_icon_file(UIntPtr window, string path);
        
        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern UIntPtr webui_interface_bind(UIntPtr window, string element, IntPtr func);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_interface_set_response(UIntPtr window, UIntPtr event_number, string response);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern bool webui_interface_is_app_running();

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern UIntPtr webui_interface_get_window_id(UIntPtr window);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern IntPtr webui_interface_get_string_at(UIntPtr window, UIntPtr event_number, UIntPtr index);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern long webui_interface_get_int_at(UIntPtr window, UIntPtr event_number, UIntPtr index);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern double webui_interface_get_float_at(UIntPtr window, UIntPtr event_number, UIntPtr index);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern bool webui_interface_get_bool_at(UIntPtr window, UIntPtr event_number, UIntPtr index);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern UIntPtr webui_interface_get_size_at(UIntPtr window, UIntPtr event_number, UIntPtr index);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern bool webui_interface_show_client(UIntPtr window, UIntPtr event_number, string content);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_interface_close_client(UIntPtr window, UIntPtr event_number);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_interface_send_raw_client(UIntPtr window, UIntPtr event_number,
            string function, IntPtr raw, UIntPtr size);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_interface_navigate_client(UIntPtr window, UIntPtr event_number,
            string url);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_interface_run_client(UIntPtr window, UIntPtr event_number,
            string script);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern bool webui_interface_script_client(UIntPtr window, UIntPtr event_number,
            string script, UIntPtr timeout, StringBuilder buffer, UIntPtr buffer_length);
        
        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_run(UIntPtr window, string script);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_run_client(ref webui_event_t e, string script);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern bool webui_script(UIntPtr window, string script, UIntPtr timeout, StringBuilder buffer,
            UIntPtr buffer_length);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern bool webui_script_client(ref webui_event_t e, string script, UIntPtr timeout,
            StringBuilder buffer, UIntPtr buffer_length);
        
        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_set_logger(IntPtr func, IntPtr user_data);
        
        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_free(IntPtr ptr);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern IntPtr webui_malloc(UIntPtr size);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_memcpy(IntPtr dest, IntPtr src, UIntPtr count);
        
        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_navigate(UIntPtr window, string url);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_navigate_client(ref webui_event_t e, string url);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_open_url(string url);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern IntPtr webui_get_url(UIntPtr window);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_set_internal(UIntPtr window, [MarshalAs(UnmanagedType.I1)] bool status);
        
        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_delete_all_profiles();

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_delete_profile(UIntPtr window);
        
        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_return_int(ref webui_event_t e, long n);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_return_float(ref webui_event_t e, double f);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_return_string(ref webui_event_t e, string s);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_return_bool(ref webui_event_t e, [MarshalAs(UnmanagedType.I1)] bool b);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_return_http(UIntPtr window, IntPtr response, int length);
        
        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern bool webui_set_tls_certificate(string certificate_pem, string private_key_pem);
        
        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_send_raw(UIntPtr window, string function, IntPtr raw, UIntPtr size);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_send_raw_client(ref webui_event_t e, string function, IntPtr raw, UIntPtr size);
        
        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_set_timeout(UIntPtr second);
        
        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern UIntPtr webui_new_window();

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern UIntPtr webui_new_window_id(UIntPtr window_number);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern UIntPtr webui_get_new_window_id();

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern bool webui_show(UIntPtr window, string content);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern bool webui_show_client(ref webui_event_t e, string content);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern bool webui_show_browser(UIntPtr window, string content, UIntPtr browser);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern IntPtr webui_start_server(UIntPtr window, string content);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern bool webui_show_wv(UIntPtr window, string content);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_close(UIntPtr window);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_close_client(ref webui_event_t e);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_destroy(UIntPtr window);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_exit();

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_wait();

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern bool webui_wait_async();

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_clean();

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern bool webui_is_shown(UIntPtr window);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_minimize(UIntPtr window);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_maximize(UIntPtr window);
        
        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern UIntPtr webui_get_port(UIntPtr window);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern bool webui_set_port(UIntPtr window, UIntPtr port);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern UIntPtr webui_get_free_port();

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern UIntPtr webui_get_parent_process_id(UIntPtr window);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern UIntPtr webui_get_child_process_id(UIntPtr window);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern IntPtr webui_win32_get_hwnd(UIntPtr window);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern IntPtr webui_get_hwnd(UIntPtr window);
        
         [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_set_kiosk(UIntPtr window, [MarshalAs(UnmanagedType.I1)] bool status);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_focus(UIntPtr window);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_set_custom_parameters(UIntPtr window, string @params);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_set_high_contrast(UIntPtr window, [MarshalAs(UnmanagedType.I1)] bool status);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_set_resizable(UIntPtr window, [MarshalAs(UnmanagedType.I1)] bool status);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern bool webui_is_high_contrast();

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_set_hide(UIntPtr window, [MarshalAs(UnmanagedType.I1)] bool status);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_set_size(UIntPtr window, uint width, uint height);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_set_minimum_size(UIntPtr window, uint width, uint height);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_set_position(UIntPtr window, uint x, uint y);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_set_center(UIntPtr window);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_set_profile(UIntPtr window, string name, string path);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_set_proxy(UIntPtr window, string proxy_server);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_set_frameless(UIntPtr window, [MarshalAs(UnmanagedType.I1)] bool status);

        [DllImport(WebUIBinLib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void webui_set_transparent(UIntPtr window, [MarshalAs(UnmanagedType.I1)] bool status);
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
    }
}