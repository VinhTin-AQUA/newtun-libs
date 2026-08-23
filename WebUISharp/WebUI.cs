using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;

namespace WebUISharp
{
    public class WebUI
    {
        #region Window Management

        public static UIntPtr NewWindow()
        {
            return NativeMethods.webui_new_window();
        }

        public static UIntPtr NewWindowId(UIntPtr windowNumber)
        {
            return NativeMethods.webui_new_window_id(windowNumber);
        }

        public static UIntPtr GetNewWindowId()
        {
            return NativeMethods.webui_get_new_window_id();
        }

        public static bool Show(UIntPtr window, string content)
        {
            return NativeMethods.webui_show(window, content);
        }

        public static bool ShowClient(ref webui_event_t e, string content)
        {
            return NativeMethods.webui_show_client(ref e, content);
        }

        public static bool ShowBrowser(UIntPtr window, string content, UIntPtr browser)
        {
            return NativeMethods.webui_show_browser(window, content, browser);
        }

        public static IntPtr StartServer(UIntPtr window, string content)
        {
            return NativeMethods.webui_start_server(window, content);
        }

        public static bool ShowWebView(UIntPtr window, string content)
        {
            return NativeMethods.webui_show_wv(window, content);
        }

        public static void Close(UIntPtr window)
        {
            NativeMethods.webui_close(window);
        }

        public static void CloseClient(ref webui_event_t e)
        {
            NativeMethods.webui_close_client(ref e);
        }

        public static void Destroy(UIntPtr window)
        {
            NativeMethods.webui_destroy(window);
        }

        public static void Exit()
        {
            NativeMethods.webui_exit();
        }

        public static void Wait()
        {
            NativeMethods.webui_wait();
        }

        public static bool WaitAsync()
        {
            return NativeMethods.webui_wait_async();
        }

        public static void Clean()
        {
            NativeMethods.webui_clean();
        }

        public static bool IsShown(UIntPtr window)
        {
            return NativeMethods.webui_is_shown(window);
        }

        public static void Minimize(UIntPtr window)
        {
            NativeMethods.webui_minimize(window);
        }

        public static void Maximize(UIntPtr window)
        {
            NativeMethods.webui_maximize(window);
        }

        public static void Focus(UIntPtr window)
        {
            NativeMethods.webui_focus(window);
        }

        #endregion

        #region Binding

        public static UIntPtr Bind(UIntPtr window, string element, IntPtr func)
        {
            return NativeMethods.webui_bind(window, element, func);
        }

        public static void SetContext(UIntPtr window, string element, IntPtr context)
        {
            NativeMethods.webui_set_context(window, element, context);
        }

        public static IntPtr GetContext(ref webui_event_t e)
        {
            return NativeMethods.webui_get_context(ref e);
        }

        #endregion

        #region DELEGATE DEFINITIONS

        /// <summary>
        /// Callback delegate for webui events
        /// </summary>
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate void WebUICallback(ref webui_event_t e);

        /// <summary>
        /// Callback delegate for window close handler
        /// </summary>
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        public delegate bool WebUICloseHandler(UIntPtr window);

        /// <summary>
        /// Callback delegate for file handler (without window context)
        /// </summary>
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate IntPtr WebUIFileHandler(string filename, ref int length);

        /// <summary>
        /// Callback delegate for file handler (with window context)
        /// </summary>
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate IntPtr WebUIFileHandlerWindow(UIntPtr window, string filename, ref int length);

        /// <summary>
        /// Callback delegate for interface callback
        /// </summary>
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate void WebUIInterfaceCallback(UIntPtr window, UIntPtr eventType, IntPtr element,
            UIntPtr eventNumber, UIntPtr bindId);

        /// <summary>
        /// Callback delegate for logger
        /// </summary>
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate void WebUILogger(UIntPtr level, IntPtr log, IntPtr userData);

        // ===== HELPER METHODS FOR DELEGATE USAGE =====
        
        /// <summary>
        /// Convert managed callback to unmanaged function pointer
        /// </summary>
        public static IntPtr GetFunctionPointerForDelegate(Delegate d)
        {
            return Marshal.GetFunctionPointerForDelegate(d);
        }

        /// <summary>
        /// Example: Set close handler using the public delegate
        /// </summary>
        public static void SetCloseHandlerWebView(UIntPtr window, WebUICloseHandler handler)
        {
            IntPtr funcPtr = Marshal.GetFunctionPointerForDelegate(handler);
            NativeMethods.webui_set_close_handler_wv(window, funcPtr);
        }

        /// <summary>
        /// Example: Set file handler using the public delegate
        /// </summary>
        public static void SetFileHandler(UIntPtr window, WebUIFileHandler handler)
        {
            IntPtr funcPtr = Marshal.GetFunctionPointerForDelegate(handler);
            NativeMethods.webui_set_file_handler(window, funcPtr);
        }

        /// <summary>
        /// Example: Set file handler with window context
        /// </summary>
        public static void SetFileHandlerWindow(UIntPtr window, WebUIFileHandlerWindow handler)
        {
            IntPtr funcPtr = Marshal.GetFunctionPointerForDelegate(handler);
            NativeMethods.webui_set_file_handler_window(window, funcPtr);
        }

        /// <summary>
        /// Example: Set logger
        /// </summary>
        public static void SetLogger(WebUILogger logger, IntPtr userData)
        {
            IntPtr funcPtr = Marshal.GetFunctionPointerForDelegate(logger);
            NativeMethods.webui_set_logger(funcPtr, userData);
        }

        #endregion

        #region Browser

        public static UIntPtr GetBestBrowser(UIntPtr window)
        {
            return NativeMethods.webui_get_best_browser(window);
        }

        public static bool BrowserExist(UIntPtr browser)
        {
            return NativeMethods.webui_browser_exist(browser);
        }

        public static void SetBrowserFolder(string path)
        {
            NativeMethods.webui_set_browser_folder(path);
        }

        public static void SetRuntime(UIntPtr window, UIntPtr runtime)
        {
            NativeMethods.webui_set_runtime(window, runtime);
        }

        #endregion

        #region Handlers

        public static void SetCloseHandlerWebView(UIntPtr window, IntPtr closeHandler)
        {
            NativeMethods.webui_set_close_handler_wv(window, closeHandler);
        }

        public static void SetFileHandler(UIntPtr window, IntPtr handler)
        {
            NativeMethods.webui_set_file_handler(window, handler);
        }

        public static void SetFileHandlerWindow(UIntPtr window, IntPtr handler)
        {
            NativeMethods.webui_set_file_handler_window(window, handler);
        }

        #endregion

        #region Configuration

        public static void SetConfig(WebuiConfig option, bool status)
        {
            NativeMethods.webui_set_config(option, status);
        }

        public static void SetEventBlocking(UIntPtr window, bool status)
        {
            NativeMethods.webui_set_event_blocking(window, status);
        }

        public static void SetLogger(IntPtr func, IntPtr userData)
        {
            NativeMethods.webui_set_logger(func, userData);
        }

        #endregion

        #region Encoding/Decoding

        public static IntPtr Encode(string str)
        {
            return NativeMethods.webui_encode(str);
        }

        public static IntPtr Decode(string str)
        {
            return NativeMethods.webui_decode(str);
        }

        #endregion

        #region Error Handling

        public static UIntPtr GetLastErrorNumber()
        {
            return NativeMethods.webui_get_last_error_number();
        }

        public static IntPtr GetLastErrorMessage()
        {
            return NativeMethods.webui_get_last_error_message();
        }

        #endregion

        #region Data Access

        public static UIntPtr GetCount(ref webui_event_t e)
        {
            return NativeMethods.webui_get_count(ref e);
        }

        public static long GetInt(ref webui_event_t e)
        {
            return NativeMethods.webui_get_int(ref e);
        }

        public static long GetIntAt(ref webui_event_t e, UIntPtr index)
        {
            return NativeMethods.webui_get_int_at(ref e, index);
        }

        public static double GetFloat(ref webui_event_t e)
        {
            return NativeMethods.webui_get_float(ref e);
        }

        public static double GetFloatAt(ref webui_event_t e, UIntPtr index)
        {
            return NativeMethods.webui_get_float_at(ref e, index);
        }

        public static IntPtr GetString(ref webui_event_t e)
        {
            return NativeMethods.webui_get_string(ref e);
        }

        public static IntPtr GetStringAt(ref webui_event_t e, UIntPtr index)
        {
            return NativeMethods.webui_get_string_at(ref e, index);
        }

        public static bool GetBool(ref webui_event_t e)
        {
            return NativeMethods.webui_get_bool(ref e);
        }

        public static bool GetBoolAt(ref webui_event_t e, UIntPtr index)
        {
            return NativeMethods.webui_get_bool_at(ref e, index);
        }

        public static UIntPtr GetSize(ref webui_event_t e)
        {
            return NativeMethods.webui_get_size(ref e);
        }

        public static UIntPtr GetSizeAt(ref webui_event_t e, UIntPtr index)
        {
            return NativeMethods.webui_get_size_at(ref e, index);
        }

        #endregion

        #region Root Folder

        public static bool SetRootFolder(UIntPtr window, string path)
        {
            return NativeMethods.webui_set_root_folder(window, path);
        }

        public static bool SetDefaultRootFolder(string path)
        {
            return NativeMethods.webui_set_default_root_folder(path);
        }

        #endregion

        #region Interface

        public static void InterfaceSetResponseFileHandler(UIntPtr window, IntPtr response, int length)
        {
            NativeMethods.webui_interface_set_response_file_handler(window, response, length);
        }

        public static IntPtr GetMimeType(string file)
        {
            return NativeMethods.webui_get_mime_type(file);
        }

        public static void SetIcon(UIntPtr window, string icon, string iconType)
        {
            NativeMethods.webui_set_icon(window, icon, iconType);
        }

        public static void SetIconFile(UIntPtr window, string path)
        {
            NativeMethods.webui_set_icon_file(window, path);
        }

        public static UIntPtr InterfaceBind(UIntPtr window, string element, IntPtr func)
        {
            return NativeMethods.webui_interface_bind(window, element, func);
        }

        public static void InterfaceSetResponse(UIntPtr window, UIntPtr eventNumber, string response)
        {
            NativeMethods.webui_interface_set_response(window, eventNumber, response);
        }

        public static bool InterfaceIsAppRunning()
        {
            return NativeMethods.webui_interface_is_app_running();
        }

        public static UIntPtr InterfaceGetWindowId(UIntPtr window)
        {
            return NativeMethods.webui_interface_get_window_id(window);
        }

        public static IntPtr InterfaceGetStringAt(UIntPtr window, UIntPtr eventNumber, UIntPtr index)
        {
            return NativeMethods.webui_interface_get_string_at(window, eventNumber, index);
        }

        public static long InterfaceGetIntAt(UIntPtr window, UIntPtr eventNumber, UIntPtr index)
        {
            return NativeMethods.webui_interface_get_int_at(window, eventNumber, index);
        }

        public static double InterfaceGetFloatAt(UIntPtr window, UIntPtr eventNumber, UIntPtr index)
        {
            return NativeMethods.webui_interface_get_float_at(window, eventNumber, index);
        }

        public static bool InterfaceGetBoolAt(UIntPtr window, UIntPtr eventNumber, UIntPtr index)
        {
            return NativeMethods.webui_interface_get_bool_at(window, eventNumber, index);
        }

        public static UIntPtr InterfaceGetSizeAt(UIntPtr window, UIntPtr eventNumber, UIntPtr index)
        {
            return NativeMethods.webui_interface_get_size_at(window, eventNumber, index);
        }

        public static bool InterfaceShowClient(UIntPtr window, UIntPtr eventNumber, string content)
        {
            return NativeMethods.webui_interface_show_client(window, eventNumber, content);
        }

        public static void InterfaceCloseClient(UIntPtr window, UIntPtr eventNumber)
        {
            NativeMethods.webui_interface_close_client(window, eventNumber);
        }

        public static void InterfaceSendRawClient(UIntPtr window, UIntPtr eventNumber, string function, IntPtr raw, UIntPtr size)
        {
            NativeMethods.webui_interface_send_raw_client(window, eventNumber, function, raw, size);
        }

        public static void InterfaceNavigateClient(UIntPtr window, UIntPtr eventNumber, string url)
        {
            NativeMethods.webui_interface_navigate_client(window, eventNumber, url);
        }

        public static void InterfaceRunClient(UIntPtr window, UIntPtr eventNumber, string script)
        {
            NativeMethods.webui_interface_run_client(window, eventNumber, script);
        }

        public static bool InterfaceScriptClient(UIntPtr window, UIntPtr eventNumber, string script, UIntPtr timeout, StringBuilder buffer, UIntPtr bufferLength)
        {
            return NativeMethods.webui_interface_script_client(window, eventNumber, script, timeout, buffer, bufferLength);
        }

        #endregion

        #region Script Execution

        public static void Run(UIntPtr window, string script)
        {
            NativeMethods.webui_run(window, script);
        }

        public static void RunClient(ref webui_event_t e, string script)
        {
            NativeMethods.webui_run_client(ref e, script);
        }

        public static bool Script(UIntPtr window, string script, UIntPtr timeout, StringBuilder buffer, UIntPtr bufferLength)
        {
            return NativeMethods.webui_script(window, script, timeout, buffer, bufferLength);
        }

        public static bool ScriptClient(ref webui_event_t e, string script, UIntPtr timeout, StringBuilder buffer, UIntPtr bufferLength)
        {
            return NativeMethods.webui_script_client(ref e, script, timeout, buffer, bufferLength);
        }

        #endregion

        #region Navigation

        public static void Navigate(UIntPtr window, string url)
        {
            NativeMethods.webui_navigate(window, url);
        }

        public static void NavigateClient(ref webui_event_t e, string url)
        {
            NativeMethods.webui_navigate_client(ref e, url);
        }

        public static void OpenUrl(string url)
        {
            NativeMethods.webui_open_url(url);
        }

        public static IntPtr GetUrl(UIntPtr window)
        {
            return NativeMethods.webui_get_url(window);
        }

        #endregion

        #region Return Values

        public static void ReturnInt(ref webui_event_t e, long n)
        {
            NativeMethods.webui_return_int(ref e, n);
        }

        public static void ReturnFloat(ref webui_event_t e, double f)
        {
            NativeMethods.webui_return_float(ref e, f);
        }

        public static void ReturnString(ref webui_event_t e, string s)
        {
            NativeMethods.webui_return_string(ref e, s);
        }

        public static void ReturnBool(ref webui_event_t e, bool b)
        {
            NativeMethods.webui_return_bool(ref e, b);
        }

        public static void ReturnHttp(UIntPtr window, IntPtr response, int length)
        {
            NativeMethods.webui_return_http(window, response, length);
        }

        #endregion

        #region TLS/SSL

        public static bool SetTlsCertificate(string certificatePem, string privateKeyPem)
        {
            return NativeMethods.webui_set_tls_certificate(certificatePem, privateKeyPem);
        }

        #endregion

        #region Raw Data

        public static void SendRaw(UIntPtr window, string function, IntPtr raw, UIntPtr size)
        {
            NativeMethods.webui_send_raw(window, function, raw, size);
        }

        public static void SendRawClient(ref webui_event_t e, string function, IntPtr raw, UIntPtr size)
        {
            NativeMethods.webui_send_raw_client(ref e, function, raw, size);
        }

        #endregion

        #region Memory Management

        public static void Free(IntPtr ptr)
        {
            NativeMethods.webui_free(ptr);
        }

        public static IntPtr Malloc(UIntPtr size)
        {
            return NativeMethods.webui_malloc(size);
        }

        public static void MemCpy(IntPtr dest, IntPtr src, UIntPtr count)
        {
            NativeMethods.webui_memcpy(dest, src, count);
        }

        #endregion

        #region Window Properties

        public static void SetInternal(UIntPtr window, bool status)
        {
            NativeMethods.webui_set_internal(window, status);
        }

        public static void DeleteAllProfiles()
        {
            NativeMethods.webui_delete_all_profiles();
        }

        public static void DeleteProfile(UIntPtr window)
        {
            NativeMethods.webui_delete_profile(window);
        }

        public static void SetTimeout(UIntPtr second)
        {
            NativeMethods.webui_set_timeout(second);
        }

        public static UIntPtr GetPort(UIntPtr window)
        {
            return NativeMethods.webui_get_port(window);
        }

        public static bool SetPort(UIntPtr window, UIntPtr port)
        {
            return NativeMethods.webui_set_port(window, port);
        }

        public static UIntPtr GetFreePort()
        {
            return NativeMethods.webui_get_free_port();
        }

        public static UIntPtr GetParentProcessId(UIntPtr window)
        {
            return NativeMethods.webui_get_parent_process_id(window);
        }

        public static UIntPtr GetChildProcessId(UIntPtr window)
        {
            return NativeMethods.webui_get_child_process_id(window);
        }

        public static IntPtr Win32GetHwnd(UIntPtr window)
        {
            return NativeMethods.webui_win32_get_hwnd(window);
        }

        public static IntPtr GetHwnd(UIntPtr window)
        {
            return NativeMethods.webui_get_hwnd(window);
        }

        #endregion

        #region Window Appearance

        public static void SetKiosk(UIntPtr window, bool status)
        {
            NativeMethods.webui_set_kiosk(window, status);
        }

        public static void SetCustomParameters(UIntPtr window, string parameters)
        {
            NativeMethods.webui_set_custom_parameters(window, parameters);
        }

        public static void SetHighContrast(UIntPtr window, bool status)
        {
            NativeMethods.webui_set_high_contrast(window, status);
        }

        public static void SetResizable(UIntPtr window, bool status)
        {
            NativeMethods.webui_set_resizable(window, status);
        }

        public static bool IsHighContrast()
        {
            return NativeMethods.webui_is_high_contrast();
        }

        public static void SetHide(UIntPtr window, bool status)
        {
            NativeMethods.webui_set_hide(window, status);
        }

        public static void SetSize(UIntPtr window, uint width, uint height)
        {
            NativeMethods.webui_set_size(window, width, height);
        }

        public static void SetMinimumSize(UIntPtr window, uint width, uint height)
        {
            NativeMethods.webui_set_minimum_size(window, width, height);
        }

        public static void SetPosition(UIntPtr window, uint x, uint y)
        {
            NativeMethods.webui_set_position(window, x, y);
        }

        public static void SetCenter(UIntPtr window)
        {
            NativeMethods.webui_set_center(window);
        }

        public static void SetProfile(UIntPtr window, string name, string path)
        {
            NativeMethods.webui_set_profile(window, name, path);
        }

        public static void SetProxy(UIntPtr window, string proxyServer)
        {
            NativeMethods.webui_set_proxy(window, proxyServer);
        }

        public static void SetFrameless(UIntPtr window, bool status)
        {
            NativeMethods.webui_set_frameless(window, status);
        }

        public static void SetTransparent(UIntPtr window, bool status)
        {
            NativeMethods.webui_set_transparent(window, status);
        }

        #endregion
        
        #region Helpers
        
        public static string PtrToString(IntPtr ptr)
        {
            return Marshal.PtrToStringUTF8(ptr) ?? string.Empty;
        }
        
        public static string PtrToStringAnsi(IntPtr ptr)
        {
            return Marshal.PtrToStringAnsi(ptr) ?? string.Empty;
        }
        
        #endregion
        
        #region Send Data
        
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
            catch (Exception ex)
            {
                AppLogger.Error(ex, $"SendRaw: {ex.Message}");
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
            catch (Exception ex)
            {
                AppLogger.Error(ex, $"SendRaw: {ex.Message}");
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
            catch (Exception ex)
            {
                AppLogger.Error(ex, $"SendRaw: {ex.Message}");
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
            catch (Exception ex)
            {
                AppLogger.Error(ex, $"SendRaw: {ex.Message}");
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
            catch (Exception ex)
            {
                AppLogger.Error(ex, $"SendRaw: {ex.Message}");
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
    }
}