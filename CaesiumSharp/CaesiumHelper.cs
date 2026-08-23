namespace CaesiumSharp
{
    public class CaesiumHelper
    {
        /// <summary>
        /// Compress an image file
        /// </summary>
        public static bool CompressFile(string inputPath, string outputPath, CCSParameters parameters, out string? error)
        {
            error = null;
            CCSResult result = CaesiumNative.c_compress(inputPath, outputPath, parameters);

            if (!result.Success)
            {
                error = result.GetErrorMessage();
                // Free error message string if not null
                if (result.ErrorMessage != IntPtr.Zero)
                {
                    CaesiumNative.c_free_string(result.ErrorMessage);
                }
            }

            return result.Success;
        }

        /// <summary>
        /// Compress image from memory
        /// </summary>
        public static bool CompressInMemory(byte[] inputData, CCSParameters parameters, out byte[]? outputData, out string? error)
        {
            outputData = null;
            error = null;

            if (inputData.Length == 0)
            {
                error = "Input data cannot be null or empty";
                return false;
            }

            CCSResult result = CaesiumNative.c_compress_in_memory(
                inputData,
                (UIntPtr)inputData.Length,
                parameters,
                out CByteArray output
            );

            if (!result.Success)
            {
                error = result.GetErrorMessage();
                if (result.ErrorMessage != IntPtr.Zero)
                {
                    CaesiumNative.c_free_string(result.ErrorMessage);
                }
                return false;
            }

            outputData = output.ToByteArray();
            
            // Free native memory
            if (output.Data != IntPtr.Zero)
            {
                CaesiumNative.c_free_byte_array(output);
            }

            return true;
        }

        /// <summary>
        /// Compress file to a specific size target
        /// </summary>
        public static bool CompressToSize(string inputPath, string outputPath, CCSParameters parameters, 
                                          ulong maxOutputSize, bool returnSmallest, out string? error)
        {
            error = null;
            CCSResult result = CaesiumNative.c_compress_to_size(
                inputPath, 
                outputPath, 
                parameters, 
                (UIntPtr)maxOutputSize, 
                returnSmallest
            );

            if (!result.Success)
            {
                error = result.GetErrorMessage();
                if (result.ErrorMessage != IntPtr.Zero)
                {
                    CaesiumNative.c_free_string(result.ErrorMessage);
                }
            }

            return result.Success;
        }

        /// <summary>
        /// Convert image to different format
        /// </summary>
        public static bool ConvertFile(string inputPath, string outputPath, SupportedFileTypes format, 
                                       CCSParameters parameters, out string? error)
        {
            error = null;
            CCSResult result = CaesiumNative.c_convert(inputPath, outputPath, format, parameters);

            if (!result.Success)
            {
                error = result.GetErrorMessage();
                if (result.ErrorMessage != IntPtr.Zero)
                {
                    CaesiumNative.c_free_string(result.ErrorMessage);
                }
            }

            return result.Success;
        }

        /// <summary>
        /// Create default parameters
        /// </summary>
        public static CCSParameters GetDefaultParameters()
        {
            return new CCSParameters
            {
                KeepMetadata = true,
                JpegQuality = 85,
                JpegChromaSubsampling = 1,
                JpegProgressive = false,
                JpegOptimize = true,
                JpegPreserveIcc = true,
                PngQuality = 85,
                PngOptimizationLevel = 3,
                PngForceZopfli = false,
                PngOptimize = true,
                GifQuality = 85,
                WebpQuality = 80,
                WebpLossless = false,
                TiffCompression = 1,
                TiffDeflateLevel = 6,
                Width = 0,
                Height = 0,
                KeepRotation = true
            };
        }
    }
}