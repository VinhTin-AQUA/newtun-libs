namespace CaesiumSharp
{
    internal class AppLogger
    {
        public static event Action<string>? OnDebug;
        public static event Action<string>? OnInfo;
        public static event Action<string>? OnWarning;
        public static event Action<string>? OnError;
        public static event Action<Exception, string>? OnErrorWithException;

        private static bool _isEnabled = true;

        public static void Enable() => _isEnabled = true;
        public static void Disable() => _isEnabled = false;

        public static void Debug(string message)
        {
            if (_isEnabled) OnDebug?.Invoke(message);
        }

        public static void Info(string message)
        {
            if (_isEnabled) OnInfo?.Invoke(message);
        }

        public static void Warning(string message)
        {
            if (_isEnabled) OnWarning?.Invoke(message);
        }

        public static void Error(string message)
        {
            if (_isEnabled) OnError?.Invoke(message);
        }

        public static void Error(Exception exception, string message)
        {
            if (_isEnabled) OnErrorWithException?.Invoke(exception, message);
        }
    }
}