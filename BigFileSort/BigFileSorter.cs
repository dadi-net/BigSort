namespace BigFileSort;

internal class BigFileSorter(BigFileSorterOptions bigFileSorterOptions, IComparer<string> comparer)
{
    public BigFileSorterOptions BigFileSorterOptions { get; } = bigFileSorterOptions;

    public IComparer<string> Comparer { get; } = comparer;

    public async Task SortFileAsync(string filepath)
    {
        await SplitFileIntoChunksAsync(filepath);

        await SortChunksInParallelAsync();

        await MergeChunksInParallelAsync();

        OutputLastChunk();
    }

    private string GetChunkFilename() =>
       Path.Combine(BigFileSorterOptions.ChunksDirectory, $"chunk_{Guid.NewGuid()}");

    private async Task SplitFileIntoChunksAsync(string filepath)
    {
        using var fileReader = new StreamReader(filepath, BigFileSorterOptions.InputFileStreamOptions);

        string chunkFilename = GetChunkFilename();
        var chunkWriter = new StreamWriter(chunkFilename, BigFileSorterOptions.OutputFileStreamOptions);

        int linesCount = 0;
        while (!fileReader.EndOfStream)
        {
            await chunkWriter.WriteLineAsync(
                await fileReader.ReadLineAsync());

            linesCount++;

            if (linesCount == BigFileSorterOptions.ChunkLinesCountLimit)
            {
                await chunkWriter.DisposeAsync();

                chunkFilename = GetChunkFilename();
                chunkWriter = new StreamWriter(chunkFilename, BigFileSorterOptions.OutputFileStreamOptions);
                linesCount = 0;
            }
        }

        await chunkWriter.DisposeAsync();
    }

    private async Task SortChunksInParallelAsync()
    {
        var chunks = Directory.GetFiles(BigFileSorterOptions.ChunksDirectory);

        var options = new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount };

        await Parallel.ForEachAsync(chunks, options, async (chunk, cancellationToken) =>
        {
            var lines = await File.ReadAllLinesAsync(chunk, cancellationToken);

            Array.Sort(lines, Comparer);

            await File.WriteAllLinesAsync(chunk, lines, cancellationToken);
        });
    }

    private async Task MergeChunksInParallelAsync()
    {
        var options = new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount };

        var chunks = Directory.GetFiles(BigFileSorterOptions.ChunksDirectory);

        while (chunks.Length > 1)
        {
            var chunkGroups = chunks.Chunk(2);

            await Parallel.ForEachAsync(chunkGroups, options, async (chunkGroup, cancellationToken) =>
            {
                if (chunkGroup.Length == 1)
                    return;

                var chunk1 = chunkGroup[0];
                var chunk2 = chunkGroup[1];

                await MergeChunksAsync(chunk1, chunk2);

                File.Delete(chunk1);
                File.Delete(chunk2);
            });

            chunks = Directory.GetFiles(BigFileSorterOptions.ChunksDirectory);
        }
    }

    private async Task MergeChunksAsync(string chunk1, string chunk2)
    {
        using var reader1 = new StreamReader(chunk1, BigFileSorterOptions.InputFileStreamOptions);
        using var reader2 = new StreamReader(chunk2, BigFileSorterOptions.InputFileStreamOptions);

        using var writer = new StreamWriter(GetChunkFilename(), BigFileSorterOptions.OutputFileStreamOptions);

        var line1 = await reader1.ReadLineAsync();
        var line2 = await reader2.ReadLineAsync();

        while (line1 != null && line2 != null)
        {
            if (Comparer.Compare(line1, line2) <= 0)
            {
                await writer.WriteLineAsync(line1);
                line1 = await reader1.ReadLineAsync();
            }
            else
            {
                await writer.WriteLineAsync(line2);
                line2 = await reader2.ReadLineAsync();
            }
        }

        while (line1 != null)
        {
            await writer.WriteLineAsync(line1);
            line1 = await reader1.ReadLineAsync();
        }

        while (line2 != null)
        {
            await writer.WriteLineAsync(line2);
            line2 = await reader2.ReadLineAsync();
        }
    }

    private void OutputLastChunk()
    {
        var chunks = Directory.GetFiles(BigFileSorterOptions.ChunksDirectory);

        File.Move(chunks.First(), BigFileSorterOptions.OutputFilepath);
    }
}