using AOC.Shared;
using System.Runtime.CompilerServices;

string[] barcodes = Input.GetEmbeddedResourceLines("input.txt").ToArray();

int totalCost = 0;
foreach (string barcode in barcodes)
{
    totalCost += GetPrintingCost(barcode);
}
Console.WriteLine($"Total cost: {totalCost}");

string singleBarcode = string.Join(null, barcodes);
Console.WriteLine($"Single barcode cost: {GetPrintingCost(singleBarcode)}");

[SkipLocalsInit]
static int GetPrintingCost(ReadOnlySpan<char> barcode)
{
    const int StackLimit = 1024;
    Span<char> puzzle = barcode.Length <= StackLimit ? (stackalloc char[StackLimit])[..barcode.Length] : new char[barcode.Length];

    int colorCount = GetUniqueColorCount(barcode);
    if (colorCount <= 1)
    {
        return 1;
    }

    instructionLengthLoop: for (int i = colorCount; i < barcode.Length; i++)
    {
        Span<char> match = puzzle[..i];
        barcode[..match.Length].TryCopyTo(match);

        for (int chunkStart = i; chunkStart < barcode.Length; chunkStart += i)
        {
            int chunkEnd = Math.Min(chunkStart + i, barcode.Length);
            ReadOnlySpan<char> chunk = barcode[chunkStart..chunkEnd];

            for (int j = 0; j < chunk.Length; j++)
            {
                if (match[j] == '?')
                {
                    match[j] = chunk[j];
                }
                else if (match[j] != chunk[j] && chunk[j] != '?')
                {
                    continue instructionLengthLoop;
                }
            }
        }

        return i;
    }

    return barcode.Length;
}

[SkipLocalsInit]
static int GetUniqueColorCount(ReadOnlySpan<char> barcode)
{
    Span<byte> alphabet = stackalloc byte[255];
    alphabet.Clear();

    foreach (char color in barcode)
    {
        if (color != '?' && color < alphabet.Length)
        {
            alphabet[color] = 1;
        }
    }

    return
        alphabet['r'] +
        alphabet['o'] +
        alphabet['y'] +
        alphabet['g'] +
        alphabet['b'] +
        alphabet['v'];
}
