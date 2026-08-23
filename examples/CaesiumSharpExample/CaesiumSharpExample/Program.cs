using CaesiumSharp;

namespace CaesiumSharpExample;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");

        List<string> paths =
        [
            @"/Downloads/1.jpg",
            @"/Downloads/2.jpg",
            @"/Downloads/3.jpg",
            @"/Downloads/4.jpg",
            @"/Downloads/5.jpg",
        ];
        
        using (var compressor = new CaesiumCompressor())
        {
            // var parameters = compressor.GetDefaultParameters();
            var parameters = new CCSParameters()
            {
                KeepMetadata = false,
                JpegQuality = 30,
                
                PngQuality = 30,
                
                GifQuality = 30,
                
                WebpQuality = 30,
            };

            foreach (var path in paths)
            {
                if (compressor.CompressFile(path, Path.Combine(Path.GetDirectoryName(path), "scaled", Path.GetFileName(path)), parameters, out string? error))
                {
                    Console.WriteLine("Compression successful!");
                }
                else
                {
                    Console.WriteLine($"Compression failed: {error}");
                }
            }
        }
    }
}
