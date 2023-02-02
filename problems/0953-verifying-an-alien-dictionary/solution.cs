public class Solution {
    public bool IsAlienSorted(string[] words, string order) {
        Dictionary<char,char> alphabet = Enumerable.Range(0,26).ToDictionary(i => order[i], i=> (char)('a' + i));
        var translated = words.Select(word => string.Concat(word.Select(z => alphabet[z])));
        return translated.OrderBy(x =>x).SequenceEqual(translated);
    }
}
