// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

using sol;
using System.CommandLine;
using System.Text;


class Program
{
    static async Task Main(string[] args)
    {

        // 1. יצירת פקודת השורש
        var rootC = new RootCommand("Root command for file bundler CLI");

        // 2. הוספת הפקודות מתוך הקבצים הנפרדים
        rootC.AddCommand(BundleCommand.GetCommand());
        rootC.AddCommand(CreateRspCommand.GetCommand());


        // 3. הרצת ה-CLI
        rootC.InvokeAsync(args);
    }
}

