# LeetCode solutions

My accepted LeetCode solutions, mostly in C#, organised into courses by language and topic.

- **[Courses](courses/README.md):** [Algorithms and Data Structures in C#](courses/csharp/README.md) and
  [Problem Solving in Python](courses/python/README.md). Each unit lists its problems in learning order,
  with my solution and problems to practise next.
- **[Problems](problems/):** one folder per problem, sorted by difficulty, with my accepted solution in
  every language I solved it in and tests next to it. Problem statements stay on LeetCode; each folder
  links to the original.
- **Explanations:** the explanation and detailed analysis of each problem are part of my courses at
  [akademie.hittl.cz](https://akademie.hittl.cz/), for course participants (sign-in required).
- **[Sync](#sync):** new submissions come from LeetCode through a local .NET 10 tool, which also runs
  the tests.

<!-- generated:start · edit problem.json or courses/courses.json, then run: dotnet run --project tools/LeetCodeSync -- build -->
## Courses

| Course | Language | Units | Problems solved |
|---|---|---:|---:|
| [Algorithms and Data Structures in C#](courses/csharp/README.md) | C# | 12 | 30 |
| [Problem Solving in Python](courses/python/README.md) | Python | 5 | 6 |

## Problems

Solved problems by difficulty and language:

| | C# | Python | C | Problems |
|---|---:|---:|---:|---:|
| Easy | 26 | 7 | 1 | 30 |
| Medium | 3 | 0 | 0 | 3 |
| Hard | 1 | 0 | 0 | 1 |
| Total | 30 | 7 | 1 | 34 |

### Easy

| # | Problem | Topics | Solutions | Explanation | Course unit |
|---:|---|---|---|---|---|
| 1 | [Two Sum](problems/easy/0001-two-sum/) | Array, Hash Table | [C#](problems/easy/0001-two-sum/csharp/) | [C#](https://akademie.hittl.cz/csharp/0001-two-sum/) | [C# 4](courses/csharp/README.md#unit-4-hash-tables-and-counting) |
| 9 | [Palindrome Number](problems/easy/0009-palindrome-number/) | Math | [C#](problems/easy/0009-palindrome-number/csharp/) | [C#](https://akademie.hittl.cz/csharp/0009-palindrome-number/) | [C# 1](courses/csharp/README.md#unit-1-math-and-simulation) |
| 13 | [Roman to Integer](problems/easy/0013-roman-to-integer/) | Hash Table, Math, String | [C#](problems/easy/0013-roman-to-integer/csharp/) | [C#](https://akademie.hittl.cz/csharp/0013-roman-to-integer/) | [C# 3](courses/csharp/README.md#unit-3-strings) |
| 14 | [Longest Common Prefix](problems/easy/0014-longest-common-prefix/) | Array, String, Trie | [C#](problems/easy/0014-longest-common-prefix/csharp/) | [C#](https://akademie.hittl.cz/csharp/0014-longest-common-prefix/) | [C# 3](courses/csharp/README.md#unit-3-strings) |
| 21 | [Merge Two Sorted Lists](problems/easy/0021-merge-two-sorted-lists/) | Linked List, Recursion | [C#](problems/easy/0021-merge-two-sorted-lists/csharp/) | [C#](https://akademie.hittl.cz/csharp/0021-merge-two-sorted-lists/) | [C# 7](courses/csharp/README.md#unit-7-linked-lists) |
| 70 | [Climbing Stairs](problems/easy/0070-climbing-stairs/) | Math, Dynamic Programming, Memoization | [C#](problems/easy/0070-climbing-stairs/csharp/) | [C#](https://akademie.hittl.cz/csharp/0070-climbing-stairs/) | [C# 12](courses/csharp/README.md#unit-12-dynamic-programming) |
| 104 | [Maximum Depth of Binary Tree](problems/easy/0104-maximum-depth-of-binary-tree/) | Tree, Depth-First Search, Breadth-First Search, Binary Tree | [C#](problems/easy/0104-maximum-depth-of-binary-tree/csharp/) | [C#](https://akademie.hittl.cz/csharp/0104-maximum-depth-of-binary-tree/) | [C# 10](courses/csharp/README.md#unit-10-trees-and-graphs) |
| 217 | [Contains Duplicate](problems/easy/0217-contains-duplicate/) | Array, Hash Table, Sorting | [Python](problems/easy/0217-contains-duplicate/python/) | — | — |
| 283 | [Move Zeroes](problems/easy/0283-move-zeroes/) | Array, Two Pointers | [C#](problems/easy/0283-move-zeroes/csharp/) | [C#](https://akademie.hittl.cz/csharp/0283-move-zeroes/) | [C# 5](courses/csharp/README.md#unit-5-two-pointers-and-sliding-window) |
| 383 | [Ransom Note](problems/easy/0383-ransom-note/) | Hash Table, String, Counting | [C#](problems/easy/0383-ransom-note/csharp/) | [C#](https://akademie.hittl.cz/csharp/0383-ransom-note/) | [C# 4](courses/csharp/README.md#unit-4-hash-tables-and-counting) |
| 412 | [Fizz Buzz](problems/easy/0412-fizz-buzz/) | Math, String, Simulation | [C#](problems/easy/0412-fizz-buzz/csharp/) | [C#](https://akademie.hittl.cz/csharp/0412-fizz-buzz/) | [C# 1](courses/csharp/README.md#unit-1-math-and-simulation) |
| 724 | [Find Pivot Index](problems/easy/0724-find-pivot-index/) | Array, Prefix Sum | [C#](problems/easy/0724-find-pivot-index/csharp/) | [C#](https://akademie.hittl.cz/csharp/0724-find-pivot-index/) | [C# 2](courses/csharp/README.md#unit-2-arrays-and-prefix-sums) |
| 746 | [Min Cost Climbing Stairs](problems/easy/0746-min-cost-climbing-stairs/) | Array, Dynamic Programming | [C#](problems/easy/0746-min-cost-climbing-stairs/csharp/) | [C#](https://akademie.hittl.cz/csharp/0746-min-cost-climbing-stairs/) | [C# 12](courses/csharp/README.md#unit-12-dynamic-programming) |
| 876 | [Middle of the Linked List](problems/easy/0876-middle-of-the-linked-list/) | Linked List, Two Pointers | [C#](problems/easy/0876-middle-of-the-linked-list/csharp/) | [C#](https://akademie.hittl.cz/csharp/0876-middle-of-the-linked-list/) | [C# 7](courses/csharp/README.md#unit-7-linked-lists) |
| 953 | [Verifying an Alien Dictionary](problems/easy/0953-verifying-an-alien-dictionary/) | Array, Hash Table, String | [C#](problems/easy/0953-verifying-an-alien-dictionary/csharp/) | [C#](https://akademie.hittl.cz/csharp/0953-verifying-an-alien-dictionary/) | [C# 4](courses/csharp/README.md#unit-4-hash-tables-and-counting) |
| 1108 | [Defanging an IP Address](problems/easy/1108-defanging-an-ip-address/) | String | [Python](problems/easy/1108-defanging-an-ip-address/python/) | [Python](https://akademie.hittl.cz/python/1108-defanging-an-ip-address/) | [Python 3](courses/python/README.md#unit-3-strings) |
| 1342 | [Number of Steps to Reduce a Number to Zero](problems/easy/1342-number-of-steps-to-reduce-a-number-to-zero/) | Math, Bit Manipulation | [C#](problems/easy/1342-number-of-steps-to-reduce-a-number-to-zero/csharp/) | [C#](https://akademie.hittl.cz/csharp/1342-number-of-steps-to-reduce-a-number-to-zero/) | [C# 1](courses/csharp/README.md#unit-1-math-and-simulation) |
| 1480 | [Running Sum of 1d Array](problems/easy/1480-running-sum-of-1d-array/) | Array, Prefix Sum | [C#](problems/easy/1480-running-sum-of-1d-array/csharp/) | [C#](https://akademie.hittl.cz/csharp/1480-running-sum-of-1d-array/) | [C# 2](courses/csharp/README.md#unit-2-arrays-and-prefix-sums) |
| 1603 | [Design Parking System](problems/easy/1603-design-parking-system/) | Design, Simulation, Counting | [Python](problems/easy/1603-design-parking-system/python/) | [Python](https://akademie.hittl.cz/python/1603-design-parking-system/) | [Python 5](courses/python/README.md#unit-5-classes) |
| 1672 | [Richest Customer Wealth](problems/easy/1672-richest-customer-wealth/) | Array, Matrix | [C#](problems/easy/1672-richest-customer-wealth/csharp/) | [C#](https://akademie.hittl.cz/csharp/1672-richest-customer-wealth/) | [C# 2](courses/csharp/README.md#unit-2-arrays-and-prefix-sums) |
| 1768 | [Merge Strings Alternately](problems/easy/1768-merge-strings-alternately/) | Two Pointers, String | [C#](problems/easy/1768-merge-strings-alternately/csharp/) | [C#](https://akademie.hittl.cz/csharp/1768-merge-strings-alternately/) | [C# 5](courses/csharp/README.md#unit-5-two-pointers-and-sliding-window) |
| 1920 | [Build Array from Permutation](problems/easy/1920-build-array-from-permutation/) | Array, Simulation | [C#](problems/easy/1920-build-array-from-permutation/csharp/) · [Python](problems/easy/1920-build-array-from-permutation/python/) | [C#](https://akademie.hittl.cz/csharp/1920-build-array-from-permutation/) · [Python](https://akademie.hittl.cz/python/1920-build-array-from-permutation/) | [C# 2](courses/csharp/README.md#unit-2-arrays-and-prefix-sums) · [Python 2](courses/python/README.md#unit-2-lists) |
| 1929 | [Concatenation of Array](problems/easy/1929-concatenation-of-array/) | Array, Simulation | [C#](problems/easy/1929-concatenation-of-array/csharp/) · [Python](problems/easy/1929-concatenation-of-array/python/) | [C#](https://akademie.hittl.cz/csharp/1929-concatenation-of-array/) · [Python](https://akademie.hittl.cz/python/1929-concatenation-of-array/) | [C# 2](courses/csharp/README.md#unit-2-arrays-and-prefix-sums) · [Python 2](courses/python/README.md#unit-2-lists) |
| 1971 | [Find if Path Exists in Graph](problems/easy/1971-find-if-path-exists-in-graph/) | Depth-First Search, Breadth-First Search, Union-Find, Graph Theory | [C#](problems/easy/1971-find-if-path-exists-in-graph/csharp/) | [C#](https://akademie.hittl.cz/csharp/1971-find-if-path-exists-in-graph/) | [C# 10](courses/csharp/README.md#unit-10-trees-and-graphs) |
| 1991 | [Find the Middle Index in Array](problems/easy/1991-find-the-middle-index-in-array/) | Array, Prefix Sum | [C#](problems/easy/1991-find-the-middle-index-in-array/csharp/) | [C#](https://akademie.hittl.cz/csharp/1991-find-the-middle-index-in-array/) | [C# 2](courses/csharp/README.md#unit-2-arrays-and-prefix-sums) |
| 2011 | [Final Value of Variable After Performing Operations](problems/easy/2011-final-value-of-variable-after-performing-operations/) | Array, String, Simulation | [C#](problems/easy/2011-final-value-of-variable-after-performing-operations/csharp/) | [C#](https://akademie.hittl.cz/csharp/2011-final-value-of-variable-after-performing-operations/) | [C# 1](courses/csharp/README.md#unit-1-math-and-simulation) |
| 2235 | [Add Two Integers](problems/easy/2235-add-two-integers/) | Math | [C#](problems/easy/2235-add-two-integers/csharp/) · [Python](problems/easy/2235-add-two-integers/python/) · [C](problems/easy/2235-add-two-integers/c/) | [C#](https://akademie.hittl.cz/csharp/2235-add-two-integers/) · [Python](https://akademie.hittl.cz/python/2235-add-two-integers/) | [C# 1](courses/csharp/README.md#unit-1-math-and-simulation) · [Python 1](courses/python/README.md#unit-1-math-and-simulation) |
| 2259 | [Remove Digit From Number to Maximize Result](problems/easy/2259-remove-digit-from-number-to-maximize-result/) | String, Greedy, Enumeration | [C#](problems/easy/2259-remove-digit-from-number-to-maximize-result/csharp/) | [C#](https://akademie.hittl.cz/csharp/2259-remove-digit-from-number-to-maximize-result/) | [C# 3](courses/csharp/README.md#unit-3-strings) |
| 2469 | [Convert the Temperature](problems/easy/2469-convert-the-temperature/) | Math | [Python](problems/easy/2469-convert-the-temperature/python/) | [Python](https://akademie.hittl.cz/python/2469-convert-the-temperature/) | [Python 1](courses/python/README.md#unit-1-math-and-simulation) |
| 3110 | [Score of a String](problems/easy/3110-score-of-a-string/) | String | [C#](problems/easy/3110-score-of-a-string/csharp/) | [C#](https://akademie.hittl.cz/csharp/3110-score-of-a-string/) | [C# 3](courses/csharp/README.md#unit-3-strings) |

### Medium

| # | Problem | Topics | Solutions | Explanation | Course unit |
|---:|---|---|---|---|---|
| 2 | [Add Two Numbers](problems/medium/0002-add-two-numbers/) | Linked List, Math, Recursion | [C#](problems/medium/0002-add-two-numbers/csharp/) | [C#](https://akademie.hittl.cz/csharp/0002-add-two-numbers/) | [C# 7](courses/csharp/README.md#unit-7-linked-lists) |
| 309 | [Best Time to Buy and Sell Stock with Cooldown](problems/medium/0309-best-time-to-buy-and-sell-stock-with-cooldown/) | Array, Dynamic Programming | [C#](problems/medium/0309-best-time-to-buy-and-sell-stock-with-cooldown/csharp/) | [C#](https://akademie.hittl.cz/csharp/0309-best-time-to-buy-and-sell-stock-with-cooldown/) | [C# 12](courses/csharp/README.md#unit-12-dynamic-programming) |
| 424 | [Longest Repeating Character Replacement](problems/medium/0424-longest-repeating-character-replacement/) | Hash Table, String, Sliding Window | [C#](problems/medium/0424-longest-repeating-character-replacement/csharp/) | [C#](https://akademie.hittl.cz/csharp/0424-longest-repeating-character-replacement/) | [C# 5](courses/csharp/README.md#unit-5-two-pointers-and-sliding-window) |

### Hard

| # | Problem | Topics | Solutions | Explanation | Course unit |
|---:|---|---|---|---|---|
| 834 | [Sum of Distances in Tree](problems/hard/0834-sum-of-distances-in-tree/) | Dynamic Programming, Tree, Depth-First Search, Graph Theory, DP on Trees | [C#](problems/hard/0834-sum-of-distances-in-tree/csharp/) | [C#](https://akademie.hittl.cz/csharp/0834-sum-of-distances-in-tree/) | [C# 10](courses/csharp/README.md#unit-10-trees-and-graphs) |
<!-- generated:end -->

## Sync

You need the .NET 10 SDK and git.

1. Copy `.env.example` to `.env` and fill in `LEETCODE_SESSION`: log in to leetcode.com, open the
   developer tools (F12) → Application → Cookies → `https://leetcode.com` and copy the value.
   The cookie gives full access to your LeetCode account. `.env` is gitignored; never commit it.
2. Preview: `dotnet run --project tools/LeetCodeSync -- sync --dry-run`
3. Sync: `dotnet run --project tools/LeetCodeSync -- sync`. Each new accepted solution becomes one commit,
   dated when LeetCode accepted it. Only the newest accepted solution per problem and language is kept.
4. Check the commits with `git log` and publish them with `git push`.

The tool fetches only submissions newer than the newest date in the `problem.json` files. The session cookie expires after a while; when the script
says LeetCode did not accept it, copy a fresh one.

`dotnet run --project tools/LeetCodeSync -- build` regenerates the README files without contacting
LeetCode, for example after editing [courses/courses.json](courses/courses.json).

`dotnet run --project tools/LeetCodeSync -- verify [id]` runs every solution against the tests next to
it (`csharp/tests.cs`, `python/tests.py`).

## License

My solutions and the tools are under the [MIT License](LICENSE). Problem titles, statements and test
cases belong to LeetCode.
