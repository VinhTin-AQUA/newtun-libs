using System.Runtime.InteropServices;

namespace CaesiumSharp
{
    [StructLayout(LayoutKind.Sequential)]
    internal struct CCSResult
    {
        [MarshalAs(UnmanagedType.I1)]
        public bool Success;
        public uint Code;
        public IntPtr ErrorMessage;

        public string? GetErrorMessage()
        {
            if (ErrorMessage == IntPtr.Zero)
                return null;
            
            return Marshal.PtrToStringAnsi(ErrorMessage);
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct CCSParameters
    {
        [MarshalAs(UnmanagedType.I1)]
        public bool KeepMetadata;
        public uint JpegQuality;
        public uint JpegChromaSubsampling;
        [MarshalAs(UnmanagedType.I1)]
        public bool JpegProgressive;
        [MarshalAs(UnmanagedType.I1)]
        public bool JpegOptimize;
        [MarshalAs(UnmanagedType.I1)]
        public bool JpegPreserveIcc;
        public uint PngQuality;
        public uint PngOptimizationLevel;
        [MarshalAs(UnmanagedType.I1)]
        public bool PngForceZopfli;
        [MarshalAs(UnmanagedType.I1)]
        public bool PngOptimize;
        public uint GifQuality;
        public uint WebpQuality;
        [MarshalAs(UnmanagedType.I1)]
        public bool WebpLossless;
        public uint TiffCompression;
        public uint TiffDeflateLevel;
        public uint Width;
        public uint Height;
        [MarshalAs(UnmanagedType.I1)]
        public bool KeepRotation;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct CByteArray
    {
        public IntPtr Data;
        public UIntPtr Length;

        public byte[]? ToByteArray()
        {
            if (Data == IntPtr.Zero || Length == UIntPtr.Zero)
                return null;

            byte[] result = new byte[(long)Length];
            Marshal.Copy(Data, result, 0, (int)Length);
            return result;
        }
    }
}