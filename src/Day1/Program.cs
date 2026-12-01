using AOC.Shared;

var numbers = Input.GetEmbeddedResourceLinesAsInts("input.txt");
var counter = new Dictionary<int, int>();

foreach (var number in numbers)
{
    counter[number] = counter.GetValueOrDefault(number, 0) + 1;
}

var mostCommon = counter.OrderByDescending(kv => kv.Value).Take(3);
int most = mostCommon.Aggregate(1, (acc, kv) => acc * kv.Key);
Console.WriteLine(most);

var leastCommon = counter.OrderBy(kv => kv.Value).Take(3);
int least = leastCommon.Aggregate(1, (acc, kv) => acc * kv.Key);
Console.WriteLine(least);
