using SarasaviLibrary.Data;
using SarasaviLibrary.Services;
using SarasaviLibrary.UI;

namespace SarasaviLibrary;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Database.Initialize();
        var service = new LibraryService();
        Application.Run(new MainForm(service));
    }
}
