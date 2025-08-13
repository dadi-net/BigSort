namespace BigFileSort;

internal class BigFileSorterOptions
{
    public string ChunksDirectory { get; set; }

    public string OutputFilepath { get; set; }

    // This parameter can be tuned to get better performance
    // Smaller chunks will use less RAM memory, tend to be a bit slower
    // Larger chunks will consume more RAM, cause multiple threads will
    // load multiple chunks in memory for sorting, but runs faster to certain limit.
    public int ChunkLinesCountLimit { get; set; } = 500_000;

    public FileStreamOptions InputFileStreamOptions { get; } = new()
    {
        Access = FileAccess.Read,
        Mode = FileMode.Open,
        BufferSize = 65536,
        Options = FileOptions.SequentialScan
    };

    public FileStreamOptions OutputFileStreamOptions { get; } = new()
    {
        Access = FileAccess.Write,
        Mode = FileMode.Create,
        BufferSize = 65536,
        Options = FileOptions.SequentialScan
    };
}