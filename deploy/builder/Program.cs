using System.Text;

namespace  Builder.Vocabulary.Ereadian.com;

public static class Program
{
    private const string DefaultSourceFolder = "../../data";
    private const string DefaultTargetPath = "../../page-output/data.js";

    public static int Main(string[] args)
    {
        string sourceFolder = Path.GetFullPath(args.Length > 0 ? args[0] : DefaultSourceFolder);
        if (!Directory.Exists(sourceFolder))
        {
            Console.WriteLine($"Source data folder '{sourceFolder}' does not exist");
            return -1;
        }

        string targetFile = Path.GetFullPath(args.Length > 1 ? args[1] : DefaultTargetPath);
        string targetFolder = Path.GetDirectoryName(targetFile);
        if (!Directory.Exists(sourceFolder))
        {
            Console.WriteLine($"Target data folder '{targetFolder}' does not exist");
            return -2;
        }

        string[] fileNames = Directory.GetFiles(sourceFolder);
        int fileCount = fileNames.Length;
        if (fileCount < 1)
        {
            Console.WriteLine($"No file in source data folder '{sourceFolder}'.");
            return -3;
        }

        Console.WriteLine("Building ...");
        for (int i=0; i<fileCount; i++)
        {
            string fileName = fileNames[i];
            Console.WriteLine($"\tProcessing '{fileName}'");
        }

        StringBuilder builder = new ("const source_data = {");

        _ = builder.AppendLine("}");
        File.WriteAllText(targetFile, builder.ToString(), Encoding.UTF8);

        Console.WriteLine("Done");
        return 0;
    }
}
