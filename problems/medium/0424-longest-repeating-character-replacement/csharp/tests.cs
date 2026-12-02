// Run: dotnet run --project tools/LeetCodeSync -- verify 424
var s = new Solution();

Check.Equal(s.CharacterReplacement("BAAAB", 2), 5, "change both ends");
Check.Equal(s.CharacterReplacement("AABBA", 1), 3, "one change");
Check.Equal(s.CharacterReplacement("ABBB", 0), 3, "no changes allowed");
Check.Equal(s.CharacterReplacement("XYZ", 0), 1, "all letters different");
Check.Equal(s.CharacterReplacement("XYZ", 3), 3, "k equal to the length");
Check.Equal(s.CharacterReplacement("QQQQ", 2), 4, "already one letter");
Check.Equal(s.CharacterReplacement("K", 0), 1, "single character");
Check.Equal(s.CharacterReplacement(new string('Z', 5_000), 0), 5_000, "5,000 equal letters");

// Compare with a version that checks every substring by counting its letters from scratch.
static int Slow(string text, int k)
{
    var best = 0;
    for (var start = 0; start < text.Length; start++)
        for (var end = start; end < text.Length; end++)
        {
            var sub = text[start..(end + 1)];
            var most = sub.GroupBy(c => c).Max(g => g.Count());
            if (sub.Length - most <= k) best = Math.Max(best, sub.Length);
        }
    return best;
}

var random = new Random(424);
for (var round = 0; round < 300; round++)
{
    var text = new string(Enumerable.Range(0, random.Next(1, 30)).Select(_ => (char)('A' + random.Next(4))).ToArray());
    var k = random.Next(0, 5);
    Check.Equal(s.CharacterReplacement(text, k), Slow(text, k), $"\"{text}\", k = {k}");
}
