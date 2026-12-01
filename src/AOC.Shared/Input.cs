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
}
