using System.Runtime.InteropServices;

namespace CaesiumSharp
{
    internal static class CaesiumNative
    {
        private const string NativeLibrary = "caesium";

        [DllImport(NativeLibrary, CallingConvention = CallingConvention.Cdecl)]
        public static extern CCSResult c_compress(
            [MarshalAs(UnmanagedType.LPStr)] string inputPath,
            [MarshalAs(UnmanagedType.LPStr)] string outputPath,
            CCSParameters parameters
        );

        [DllImport(NativeLibrary, CallingConvention = CallingConvention.Cdecl)]
        public static extern CCSResult c_compress_in_memory(
            byte[] inputData,
            UIntPtr inputLength,
            CCSParameters parameters,
            out CByteArray output
        );

        [DllImport(NativeLibrary, CallingConvention = CallingConvention.Cdecl)]
        public static extern CCSResult c_compress_to_size(
            [MarshalAs(UnmanagedType.LPStr)] string inputPath,
            [MarshalAs(UnmanagedType.LPStr)] string outputPath,
            CCSParameters parameters,
            UIntPtr maxOutputSize,
            [MarshalAs(UnmanagedType.I1)] bool returnSmallest
        );

        [DllImport(NativeLibrary, CallingConvention = CallingConvention.Cdecl)]
        public static extern CCSResult c_convert(
            [MarshalAs(UnmanagedType.LPStr)] string inputPath,
            [MarshalAs(UnmanagedType.LPStr)] string outputPath,
            SupportedFileTypes format,
            CCSParameters parameters
        );

        [DllImport(NativeLibrary, CallingConvention = CallingConvention.Cdecl)]
        public static extern void c_free_byte_array(CByteArray byteArray);

        [DllImport(NativeLibrary, CallingConvention = CallingConvention.Cdecl)]
        public static extern void c_free_string(IntPtr ptr);
    }
}