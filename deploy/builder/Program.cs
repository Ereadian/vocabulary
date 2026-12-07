namespace Builder.Vocabulary.Ereadian.com;

using System.Globalization;
using System.Text;
using System.Text.Json;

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

        Console.WriteLine($"Source data folder '{sourceFolder}'.");
        Console.WriteLine("Building ...");
        StringBuilder builder = new("const source_data = {");
        for (int i = 0; i < fileCount; i++)
        {
            string fileName = fileNames[i];
            Console.Write($"\tProcessing '{fileName}' ... ");
            if (!fileName.EndsWith(".json"))
            {
                Console.WriteLine("skipped");
                continue;
            }

            if (!DateTime.TryParse(Path.GetFileNameWithoutExtension(fileName), out DateTime fileDate))
            {
                Console.WriteLine("Invalid fle name. Must be in yyyy-mm-dd format");
                return -4;
            }

            string json = File.ReadAllText(fileName, Encoding.UTF8);
            VocabularySourceItem[] items = JsonSerializer.Deserialize<VocabularySourceItem[]>(json);
            if (items.Length < 1)
            {
                Console.WriteLine("no item");
                continue;
            }

            foreach (VocabularySourceItem item in items)
            {
                int englishSize = item.English.Length;
                int chineseSize = item.Chinese.Length;
                if ((englishSize + chineseSize == 0) || (englishSize * chineseSize > 1))
                {
                    Console.WriteLine("Should have either English or Chinese property but not both");
                    return -5;
                }

                if (item.Translations.Length < 1)
                {
                    Console.WriteLine($"Item '{item.English}{item.Chinese}' should have translation.");
                    return -6;
                }

                if (i > 0)
                {
                    _ = builder.AppendLine(",");
                }
            }

            _ = builder.Append('"').Append(fileDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)).Append("\":").Append(json);
            Console.WriteLine("finished");
        }

        _ = builder.AppendLine("};");
        Console.Write($"Write to target file '{targetFile}'....");
        File.WriteAllText(targetFile, builder.ToString(), Encoding.UTF8);

        Console.WriteLine("Done");
        return 0;
    }

    public class VocabularySourceItem
    {
        public string English { get; set; } = string.Empty;
        public string Chinese { get; set; } = string.Empty;
        public string[] Tags = [];
        public Dictionary<string, string>[] Translations { get; set; } = [];
    }
}
