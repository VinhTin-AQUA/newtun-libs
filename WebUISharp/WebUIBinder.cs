using System.Runtime.InteropServices;
using System.Text.Json;

namespace WebUISharp
{
    public static class WebUIBinder
    {
        // Giữ tất cả delegate sống theo từng WebUI window.
        private static readonly Dictionary<UIntPtr, List<GCHandle>> _handles = new();

        /// <summary>
        ///     Giữ delegate sống trong managed heap.
        ///     Native code có thể gọi callback bất kỳ lúc nào sau khi Bind().
        /// </summary>
        private static void KeepDelegateAlive(
            UIntPtr window,
            NativeMethods.webui_interface_callback_t callback)
        {
            var handle = GCHandle.Alloc(callback);

            lock (_handles)
            {
                if (!_handles.TryGetValue(window, out var list))
                {
                    list = new List<GCHandle>();
                    _handles[window] = list;
                }

                list.Add(handle);
            }
        }

        /// <summary>
        ///     Bind một handler với WebUI.
        /// </summary>
        public static void Bind(
            UIntPtr window,
            string element,
            NativeMethods.webui_interface_callback_t callback)
        {
            try
            {
                if (callback == null)
                    throw new ArgumentNullException(nameof(callback));

                // QUAN TRỌNG:
                // Giữ delegate sống cho tới khi Cleanup(window).
                KeepDelegateAlive(window, callback);

                var callbackPtr =
                    Marshal.GetFunctionPointerForDelegate(callback);

                NativeMethods.webui_interface_bind(
                    window,
                    element,
                    callbackPtr);
            }
            catch (Exception ex)
            {
                AppLogger.Error(
                    ex,
                    $"WebUIBinder.Bind: {ex.Message}");
            }
        }

        /// <summary>
        ///     Bind async function có return value.
        /// </summary>
        public static void BindAsyncFunction(
            UIntPtr window,
            string functionName,
            Func<
                UIntPtr,
                UIntPtr,
                IntPtr,
                UIntPtr,
                UIntPtr,
                Task<object>
            > asyncFunc)
        {
            if (asyncFunc == null)
                throw new ArgumentNullException(nameof(asyncFunc));

            NativeMethods.webui_interface_callback_t callback =
                (w, eventType, element, eventNumber, bindId) =>
                {
                    // Không await trực tiếp trong native callback.
                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            var result = await asyncFunc(
                                w,
                                eventType,
                                element,
                                eventNumber,
                                bindId);

                            var json =
                                JsonSerializer.Serialize(result);

                            NativeMethods.webui_interface_set_response(
                                w,
                                bindId,
                                json);
                        }
                        catch (Exception ex)
                        {
                            try
                            {
                                NativeMethods.webui_interface_set_response(
                                    w,
                                    bindId,
                                    $"Error: {ex.Message}");
                            }
                            catch (Exception responseEx)
                            {
                                AppLogger.Error(
                                    responseEx,
                                    $"WebUIBinder.SetResponse: {responseEx.Message}");
                            }

                            AppLogger.Error(
                                ex,
                                $"WebUIBinder.BindAsyncFunction: {ex.Message}");
                        }
                    });
                };

            // QUAN TRỌNG:
            // Không dùng static _asyncCallback nữa.
            // Giữ đúng callback này sống.
            KeepDelegateAlive(window, callback);

            var callbackPtr =
                Marshal.GetFunctionPointerForDelegate(callback);

            NativeMethods.webui_interface_bind(
                window,
                functionName,
                callbackPtr);

            NativeMethods.webui_set_config(
                WebuiConfig.asynchronous_response,
                true);

            NativeMethods.webui_set_event_blocking(
                window,
                false);
        }

        /// <summary>
        ///     Bind async function có thể return null.
        /// </summary>
        public static void BindAsyncFunctionWithNullValue(
            UIntPtr window,
            string functionName,
            Func<
                UIntPtr,
                UIntPtr,
                IntPtr,
                UIntPtr,
                UIntPtr,
                Task<object?>
            > asyncFunc)
        {
            if (asyncFunc == null)
                throw new ArgumentNullException(nameof(asyncFunc));

            NativeMethods.webui_interface_callback_t callback =
                (w, eventType, element, eventNumber, bindId) =>
                {
                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            var result = await asyncFunc(
                                w,
                                eventType,
                                element,
                                eventNumber,
                                bindId);

                            var json =
                                JsonSerializer.Serialize(result);

                            NativeMethods.webui_interface_set_response(
                                w,
                                bindId,
                                json);
                        }
                        catch (Exception ex)
                        {
                            try
                            {
                                NativeMethods.webui_interface_set_response(
                                    w,
                                    bindId,
                                    $"Error: {ex.Message}");
                            }
                            catch (Exception responseEx)
                            {
                                AppLogger.Error(
                                    responseEx,
                                    $"WebUIBinder.SetResponse: {responseEx.Message}");
                            }

                            AppLogger.Error(
                                ex,
                                $"WebUIBinder.BindAsyncFunctionWithNullValue: {ex.Message}");
                        }
                    });
                };

            // Giữ đúng callback này sống.
            KeepDelegateAlive(window, callback);

            var callbackPtr =
                Marshal.GetFunctionPointerForDelegate(callback);

            NativeMethods.webui_interface_bind(
                window,
                functionName,
                callbackPtr);

            NativeMethods.webui_set_config(
                WebuiConfig.asynchronous_response,
                true);

            NativeMethods.webui_set_event_blocking(
                window,
                false);
        }

        /// <summary>
        ///     Bind async action không return value.
        /// </summary>
        public static void BindAsyncAction(
            UIntPtr window,
            string functionName,
            Func<
                UIntPtr,
                UIntPtr,
                IntPtr,
                UIntPtr,
                UIntPtr,
                Task
            > asyncAction)
        {
            if (asyncAction == null)
                throw new ArgumentNullException(nameof(asyncAction));

            NativeMethods.webui_interface_callback_t callback =
                (w, eventType, element, eventNumber, bindId) =>
                {
                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            await asyncAction(
                                w,
                                eventType,
                                element,
                                eventNumber,
                                bindId);

                            NativeMethods.webui_interface_set_response(
                                w,
                                bindId,
                                "Success");
                        }
                        catch (Exception ex)
                        {
                            try
                            {
                                NativeMethods.webui_interface_set_response(
                                    w,
                                    bindId,
                                    $"Error: {ex.Message}");
                            }
                            catch (Exception responseEx)
                            {
                                AppLogger.Error(
                                    responseEx,
                                    $"WebUIBinder.SetResponse: {responseEx.Message}");
                            }

                            AppLogger.Error(
                                ex,
                                $"WebUIBinder.BindAsyncAction: {ex.Message}");
                        }
                    });
                };

            // BUG CŨ:
            //
            // IntPtr ptr =
            //     Marshal.GetFunctionPointerForDelegate(_asyncCallback);
            //
            // Sai vì callback thực tế là "handler".
            //
            // Code mới giữ đúng callback này.
            KeepDelegateAlive(window, callback);

            var callbackPtr =
                Marshal.GetFunctionPointerForDelegate(callback);

            NativeMethods.webui_interface_bind(
                window,
                functionName,
                callbackPtr);

            NativeMethods.webui_set_config(
                WebuiConfig.asynchronous_response,
                true);

            NativeMethods.webui_set_event_blocking(
                window,
                false);
        }

        /// <summary>
        ///     Cleanup tất cả callback của một window.
        ///     CHỈ gọi khi native WebUI không còn sử dụng callback
        ///     của window này nữa.
        /// </summary>
        public static void Cleanup(UIntPtr window)
        {
            lock (_handles)
            {
                if (!_handles.TryGetValue(window, out var handles))
                    return;

                foreach (var handle in handles)
                    try
                    {
                        if (handle.IsAllocated)
                            handle.Free();
                    }
                    catch (Exception ex)
                    {
                        AppLogger.Error(
                            ex,
                            $"WebUIBinder.Cleanup: {ex.Message}");
                    }

                handles.Clear();
                _handles.Remove(window);
            }
        }

        /// <summary>
        ///     Cleanup toàn bộ callback.
        ///     CHỈ gọi khi toàn bộ WebUI/native engine đã shutdown.
        /// </summary>
        public static void CleanupAll()
        {
            lock (_handles)
            {
                foreach (var pair in _handles)
                foreach (var handle in pair.Value)
                    try
                    {
                        if (handle.IsAllocated)
                            handle.Free();
                    }
                    catch (Exception ex)
                    {
                        AppLogger.Error(
                            ex,
                            $"WebUIBinder.CleanupAll: {ex.Message}");
                    }

                _handles.Clear();
            }
        }
    }
}