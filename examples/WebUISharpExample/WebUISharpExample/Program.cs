using WebUISharp;

namespace WebUISharpExample;

class Program
{
    static void Main(string[] args)
    {
        var window = WebUI.CreateNewWindow();
        
        WebUISharp
        
        string rootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        WebUI.WebuiSetRootFolder(window, rootPath);
        WebUI.WebuiSetMinimumSize(window, 1000, 600);
        WebUI.WebuiSetSize(window, 1000, 600);
        WebUI.WebuiSetCenter(window);
        Console.WriteLine($"Root folder set to: {rootPath}");
        
        // WebUI.Show(window, "/wwwroot/index.html");
        WebUI.Show(window, "index.html");
        
        // Wait
        WebUI.WebUIWait();
    }
}