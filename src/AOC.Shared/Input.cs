using System.Reflection;

namespace AOC.Shared;

public static class Input
{
    public static Stream GetEmbeddedResource(string name)
    {
        var assembly = Assembly.GetEntryAssembly()!;
        return assembly.GetManifestResourceStream($"{assembly.GetName().Name}.{name}") ?? throw new ArgumentException("Resource not found", nameof(name));
    }

    public static string GetEmbeddedResourceAsString(string name)
    {
        using var stream = GetEmbeddedResource(name);
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    public static IEnumerable<string> GetEmbeddedResourceLines(string name)
    {
        using var stream = GetEmbeddedResource(name);
        using var reader = new StreamReader(stream);
        while (!reader.EndOfStream)
        {
            yield return reader.ReadLine()!;
        }
    }

    public static IEnumerable<T> GetEmbeddedResourceLineValues<T>(string name, Func<string, T> transform)
    {
        using var stream = GetEmbeddedResource(name);
        using var reader = new StreamReader(stream);
        while (!reader.EndOfStream)
        {
            yield return transform(reader.ReadLine()!);
        }
    }

    public static IEnumerable<int> GetEmbeddedResourceLinesAsInts(string name)
    {
        return GetEmbeddedResourceLineValues(name, int.Parse);
    }

    public static Span2D<char> GetEmbeddedResourceGrid(string name)
    {
        var lines = GetEmbeddedResourceLines(name).Where(line => !string.IsNullOrEmpty(line)).ToArray();
        var width = lines[0].Length;
        var height = lines.Length;
        var span = new Span<char>(new char[width * height]);
        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                span[y * width + x] = lines[y][x];
            }
        }
        return new Span2D<char>(span, width);
    }
}
