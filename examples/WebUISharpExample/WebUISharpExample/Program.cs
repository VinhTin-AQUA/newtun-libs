using WebUISharp;

namespace WebUISharpExample;

class Program
{
    static void Main(string[] args)
    {
        var window = WebUI.NewWindow();
        
        string rootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        WebUI.SetRootFolder(window, rootPath);
        WebUI.SetMinimumSize(window, 1000, 600);
        WebUI.SetSize(window, 1000, 600);
        WebUI.SetCenter(window);
        Console.WriteLine($"Root folder set to: {rootPath}");
        
        // WebUI.Show(window, "/wwwroot/index.html");
        WebUI.Show(window, "index.html");
        
        // Wait
        WebUI.Wait();
    }
}