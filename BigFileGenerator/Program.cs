using System.Text;

namespace BigFileGenerator;

internal class Program
{
    /// Parameters: <filename> <fileSizeInGigabytes>
    static async Task Main(string[] args)
    {
        if (args.Length != 2)
        {
            Console.WriteLine($"Provide parameters in format <filename> <fileSizeInGigabytes>");
            return;
        }

        string filename = args[0];
        double fileSizeInGigabytes = double.Parse(args[1]);

        long fileSizeInBytes = (long)(fileSizeInGigabytes * 1024 * 1024 * 1024);

        string path = Path.Combine(Directory.GetCurrentDirectory(), filename);

        Console.WriteLine($"Generating file of size: {fileSizeInBytes} bytes");

        await GenerateBigFile(path, fileSizeInBytes);

        Console.WriteLine($"File {path} has been generated.");
    }

    static async Task GenerateBigFile(string path, long fileSizeInBytes)
    {
        using StreamWriter streamWriter = new(path, false, Encoding.UTF8, 65536);

        var randomBigFileRowGenerator = new RandomBigFileRowGenerator();

        double writtenBytes = 0;
        while (writtenBytes < fileSizeInBytes)
        {
            var bigFileRow = randomBigFileRowGenerator.Next();

            await streamWriter.WriteLineAsync(bigFileRow);

            writtenBytes += streamWriter.Encoding.GetByteCount(bigFileRow);
        }
    }
}

internal class RandomBigFileRowGenerator
{
    private readonly string[] SampleSentences = [
        "The mango is sweet and juicy.",
        "Bananas have a creamy texture.",
        "Green apples are crisp and tart.",
        "Strawberries are bright red berries.",
        "The orange is a citrus fruit.",
        "Pineapples have a vibrant yellow interior.",
        "Blueberries are small, round fruits.",
        "Watermelon is a giant fruit.",
        "Grapes grow in clusters.",
        "Kiwis are fuzzy on the outside.",
    ];

    private readonly Random random = new();

    public string Next() => 
        $"{random.Next(1, 10000)}. {SampleSentences[random.Next(0, SampleSentences.Length - 1)]}";

}