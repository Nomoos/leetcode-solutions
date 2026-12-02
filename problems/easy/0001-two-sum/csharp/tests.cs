// Run: dotnet run --project tools/LeetCodeSync -- verify 1
var s = new Solution();

Check.SameItems(s.TwoSum([5, 9, 2, 14], 16), [2, 3], "pair at the end");
Check.SameItems(s.TwoSum([-3, 8, 4, 11], 1), [0, 2], "negative value");
Check.SameItems(s.TwoSum([6, 1, 6], 12), [0, 2], "the same value twice");
Check.SameItems(s.TwoSum([3, 5, 1], 6), [1, 2], "3 must not pair with itself");
Check.SameItems(s.TwoSum([0, 0], 0), [0, 1], "two elements");
Check.SameItems(s.TwoSum([1_000_000_000, 5, -999_999_995], 5), [0, 2], "large values");

// 10,000 even numbers and a 1 at the end: the only odd sum is the last two elements.
var big = Enumerable.Range(0, 10_000).Select(i => i * 2).ToArray();
big[^1] = 1;
Check.SameItems(s.TwoSum(big, big[^2] + 1), [9_998, 9_999], "10,000 elements");
