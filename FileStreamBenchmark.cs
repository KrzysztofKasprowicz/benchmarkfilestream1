using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Diagnosers;

namespace BenchmarkFileStream;

[MemoryDiagnoser]
[ThreadingDiagnoser]
public class FileStreamBenchmark
{
    private const string TestFilePath = "testfile.bin";
    private const int FileSize = 1024 * 1024; // 1 MB

    [GlobalSetup]
    public void Setup()
    {
        // Create a test file with 1 MB of data
        var data = new byte[FileSize];
        new Random(42).NextBytes(data);
        File.WriteAllBytes(TestFilePath, data);
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        if (File.Exists(TestFilePath))
        {
            File.Delete(TestFilePath);
        }
    }

    [Benchmark(Description = "Open stream, check size, read data")]
    public byte[] OpenCheckAndRead()
    {
        using var stream = File.OpenRead(TestFilePath);
        var fileSize = stream.Length;
        var buffer = new byte[fileSize];
        stream.Read(buffer, 0, buffer.Length);
        return buffer;
    }

    [Benchmark(Description = "Open, check size, close, then reopen and read")]
    public byte[] OpenCheckCloseReopenAndRead()
    {
        long fileSize;
        
        // First: Open stream, check file size, close
        using (var stream = File.OpenRead(TestFilePath))
        {
            fileSize = stream.Length;
        }
        
        // Second: Open new stream and read data
        using var newStream = File.OpenRead(TestFilePath);
        var buffer = new byte[fileSize];
        newStream.Read(buffer, 0, buffer.Length);
        return buffer;
    }
}
