namespace CaesiumSharp
{
    public class CaesiumCompressor : IDisposable
    {
        private bool _disposed;
        
        /// <summary>
        /// Compress an image file
        /// </summary>
        public bool CompressFile(string inputPath, string outputPath, CCSParameters parameters, out string? error)
        {
            error = null;
            
            try
            {
                ValidateFilePaths(inputPath, outputPath);
                AppLogger.Debug($"Compressing file: {inputPath} -> {outputPath}");

                CCSResult result = CaesiumNative.c_compress(inputPath, outputPath, parameters);

                if (!result.Success)
                {
                    error = result.GetErrorMessage();
                    AppLogger.Error($"Compression failed: {error}");
                    
                    if (result.ErrorMessage != IntPtr.Zero)
                    {
                        CaesiumNative.c_free_string(result.ErrorMessage);
                    }
                }
                else
                {
                    AppLogger.Info($"Compression successful: {outputPath}");
                }

                return result.Success;
            }
            catch (Exception ex)
            {
                error = $"Exception: {ex.Message}";
                AppLogger.Error(ex, "Compression failed with exception");
                return false;
            }
        }

        /// <summary>
        /// Compress image from memory
        /// </summary>
        public bool CompressInMemory(byte[] inputData, CCSParameters parameters, out byte[]? outputData, out string? error)
        {
            outputData = null;
            error = null;

            try
            {
                ValidateInputData(inputData);
                AppLogger.Debug($"Compressing in memory, size: {inputData.Length} bytes");

                CCSResult result = CaesiumNative.c_compress_in_memory(
                    inputData,
                    (UIntPtr)inputData.Length,
                    parameters,
                    out CByteArray output
                );

                if (!result.Success)
                {
                    error = result.GetErrorMessage();
                    AppLogger.Error($"In-memory compression failed: {error}");
                    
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

                AppLogger.Info($"In-memory compression successful, output size: {outputData?.Length} bytes");
                return true;
            }
            catch (Exception ex)
            {
                error = $"Exception: {ex.Message}";
                AppLogger.Error(ex, "In-memory compression failed with exception");
                return false;
            }
        }

        /// <summary>
        /// Compress file to a specific size target
        /// </summary>
        public bool CompressToSize(string inputPath, string outputPath, CCSParameters parameters, 
                                   ulong maxOutputSize, bool returnSmallest, out string? error)
        {
            error = null;

            try
            {
                ValidateFilePaths(inputPath, outputPath);
                
                if (maxOutputSize == 0)
                {
                    error = "Max output size must be greater than 0";
                    AppLogger.Warning(error);
                    return false;
                }

                AppLogger.Debug($"Compressing to size: {maxOutputSize} bytes, returnSmallest: {returnSmallest}");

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
                    AppLogger.Error($"Size-target compression failed: {error}");
                    
                    if (result.ErrorMessage != IntPtr.Zero)
                    {
                        CaesiumNative.c_free_string(result.ErrorMessage);
                    }
                }
                else
                {
                    AppLogger.Info($"Size-target compression successful: {outputPath}");
                }

                return result.Success;
            }
            catch (Exception ex)
            {
                error = $"Exception: {ex.Message}";
                AppLogger.Error(ex, "Size-target compression failed with exception");
                return false;
            }
        }

        /// <summary>
        /// Convert image to different format
        /// </summary>
        public bool ConvertFile(string inputPath, string outputPath, SupportedFileTypes format, 
                                CCSParameters parameters, out string? error)
        {
            error = null;

            try
            {
                ValidateFilePaths(inputPath, outputPath);
                AppLogger.Debug($"Converting file: {inputPath} -> {outputPath} (format: {format})");

                CCSResult result = CaesiumNative.c_convert(inputPath, outputPath, format, parameters);

                if (!result.Success)
                {
                    error = result.GetErrorMessage();
                    AppLogger.Error($"Conversion failed: {error}");
                    
                    if (result.ErrorMessage != IntPtr.Zero)
                    {
                        CaesiumNative.c_free_string(result.ErrorMessage);
                    }
                }
                else
                {
                    AppLogger.Info($"Conversion successful: {outputPath}");
                }

                return result.Success;
            }
            catch (Exception ex)
            {
                error = $"Exception: {ex.Message}";
                AppLogger.Error(ex, "Conversion failed with exception");
                return false;
            }
        }

        /// <summary>
        /// Create default parameters
        /// </summary>
        public CCSParameters GetDefaultParameters()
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

        public void EnableLogging()
        {
            AppLogger.Enable();
        }

        public void DisableLogging()
        {
            AppLogger.Disable();
        }

        #region Validation Methods

        private void ValidateFilePaths(string inputPath, string outputPath)
        {
            if (string.IsNullOrWhiteSpace(inputPath))
                throw new ArgumentException("Input path cannot be null or empty", nameof(inputPath));
            
            if (!File.Exists(inputPath))
                throw new FileNotFoundException($"Input file not found: {inputPath}");
            
            if (string.IsNullOrWhiteSpace(outputPath))
                throw new ArgumentException("Output path cannot be null or empty", nameof(outputPath));
        }

        private void ValidateInputData(byte[] inputData)
        {
            if (inputData == null || inputData.Length == 0)
                throw new ArgumentException("Input data cannot be null or empty", nameof(inputData));
        }

        #endregion

        #region IDisposable Implementation

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                _disposed = true;
            }
        }

        #endregion
    }
}