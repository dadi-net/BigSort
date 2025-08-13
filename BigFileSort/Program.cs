namespace BigFileSort;

internal class Program
{
    static readonly string ChunksDirectoryName = "chunks";
    static readonly string OutputFilename = "output.txt";

    /// Parameters: <filename>
    static async Task Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine($"Provide parameters in format: <filename>");
            return;
        }

        string filepath = args[0];

        if (!File.Exists(filepath))
        {
            Console.WriteLine($"The provided filepath does not exist or you do not have permission to access it.");
            return;
        }

        var fileDirectory = Path.GetDirectoryName(filepath);
        var chunksDirectoryPath = Path.Combine(fileDirectory, ChunksDirectoryName);
        var outputFilepath = Path.Combine(fileDirectory, OutputFilename);

        var chunksDirectory = Directory.CreateDirectory(chunksDirectoryPath);

        var bigFileSorterOptions = new BigFileSorterOptions()
        {
            ChunksDirectory = chunksDirectory.FullName,
            OutputFilepath = outputFilepath
        };

        var comparer = new LineComparer();

        var sorter = new BigFileSorter(bigFileSorterOptions, comparer);

        Console.WriteLine($"Sorting file {filepath} has started.");

        await sorter.SortFileAsync(filepath);

        Console.WriteLine($"Sorted data saved to {outputFilepath}.");

        chunksDirectory.Delete();
    }
}
