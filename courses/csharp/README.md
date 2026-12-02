# Algorithms and Data Structures in C#

A practice course built from my accepted LeetCode solutions. The units go from loops and arrays to
graphs and dynamic programming. Each unit lists the problems I have solved, with my solution, and
problems to practise next.

**Before you start:** you can write a C# console program with variables, loops, methods, `List<T>`
and `Dictionary<TKey, TValue>`.

**How to work through a unit:**

1. Solve the problem on LeetCode yourself first.
2. Compare your code with the solution here: time and space complexity, edge cases, readability.
3. Solve the problems under "Practice next".

Units marked _No solutions yet_ are planned. How lessons work: [Courses](../README.md).

<!-- generated:start · edit data/problems.json or courses/courses.json, then run: dotnet run tools/LeetCodeSync.cs -- build -->
## Unit 1: Math and simulation

Loops, conditions and integer arithmetic. Read the statement carefully and handle the edge cases.

| # | Problem | Difficulty | Topics | Solution |
|---:|---|---|---|---|
| 2235 | [Add Two Integers](../../problems/2235-add-two-integers/) | Easy | Math | [solution.cs](../../problems/2235-add-two-integers/solution.cs) |
| 412 | [Fizz Buzz](../../problems/0412-fizz-buzz/) | Easy | Math, String, Simulation | [solution.cs](../../problems/0412-fizz-buzz/solution.cs) |
| 1342 | [Number of Steps to Reduce a Number to Zero](../../problems/1342-number-of-steps-to-reduce-a-number-to-zero/) | Easy | Math, Bit Manipulation | [solution.cs](../../problems/1342-number-of-steps-to-reduce-a-number-to-zero/solution.cs) |
| 9 | [Palindrome Number](../../problems/0009-palindrome-number/) | Easy | Math | [solution.cs](../../problems/0009-palindrome-number/solution.cs) |
| 2011 | [Final Value of Variable After Performing Operations](../../problems/2011-final-value-of-variable-after-performing-operations/) | Easy | Array, String, Simulation | [solution.cs](../../problems/2011-final-value-of-variable-after-performing-operations/solution.cs) |

Practice next: [136. Single Number](https://leetcode.com/problems/single-number/) · [202. Happy Number](https://leetcode.com/problems/happy-number/) · [258. Add Digits](https://leetcode.com/problems/add-digits/)

## Unit 2: Arrays and prefix sums

Index arithmetic, building new arrays, and prefix sums for questions about ranges.

| # | Problem | Difficulty | Topics | Solution |
|---:|---|---|---|---|
| 1929 | [Concatenation of Array](../../problems/1929-concatenation-of-array/) | Easy | Array, Simulation | [solution.cs](../../problems/1929-concatenation-of-array/solution.cs) |
| 1920 | [Build Array from Permutation](../../problems/1920-build-array-from-permutation/) | Easy | Array, Simulation | [solution.cs](../../problems/1920-build-array-from-permutation/solution.cs) |
| 1672 | [Richest Customer Wealth](../../problems/1672-richest-customer-wealth/) | Easy | Array, Matrix | [solution.cs](../../problems/1672-richest-customer-wealth/solution.cs) |
| 1480 | [Running Sum of 1d Array](../../problems/1480-running-sum-of-1d-array/) | Easy | Array, Prefix Sum | [solution.cs](../../problems/1480-running-sum-of-1d-array/solution.cs) |
| 724 | [Find Pivot Index](../../problems/0724-find-pivot-index/) | Easy | Array, Prefix Sum | [solution.cs](../../problems/0724-find-pivot-index/solution.cs) |
| 1991 | [Find the Middle Index in Array](../../problems/1991-find-the-middle-index-in-array/) | Easy | Array, Prefix Sum | [solution.cs](../../problems/1991-find-the-middle-index-in-array/solution.cs) |

Practice next: [303. Range Sum Query - Immutable](https://leetcode.com/problems/range-sum-query-immutable/) · [238. Product of Array Except Self](https://leetcode.com/problems/product-of-array-except-self/) · [560. Subarray Sum Equals K](https://leetcode.com/problems/subarray-sum-equals-k/)

## Unit 3: Strings

Characters as numbers, StringBuilder, and comparing strings character by character.

| # | Problem | Difficulty | Topics | Solution |
|---:|---|---|---|---|
| 3110 | [Score of a String](../../problems/3110-score-of-a-string/) | Easy | String | [solution.cs](../../problems/3110-score-of-a-string/solution.cs) |
| 14 | [Longest Common Prefix](../../problems/0014-longest-common-prefix/) | Easy | Array, String, Trie | [solution.cs](../../problems/0014-longest-common-prefix/solution.cs) |
| 2259 | [Remove Digit From Number to Maximize Result](../../problems/2259-remove-digit-from-number-to-maximize-result/) | Easy | String, Greedy, Enumeration | [solution.cs](../../problems/2259-remove-digit-from-number-to-maximize-result/solution.cs) |
| 13 | [Roman to Integer](../../problems/0013-roman-to-integer/) | Easy | Hash Table, Math, String | [solution.cs](../../problems/0013-roman-to-integer/solution.cs) |

Practice next: [344. Reverse String](https://leetcode.com/problems/reverse-string/) · [58. Length of Last Word](https://leetcode.com/problems/length-of-last-word/) · [125. Valid Palindrome](https://leetcode.com/problems/valid-palindrome/)

## Unit 4: Hash tables and counting

Dictionary and HashSet: trade memory for time, count occurrences, map one order onto another.

| # | Problem | Difficulty | Topics | Solution |
|---:|---|---|---|---|
| 1 | [Two Sum](../../problems/0001-two-sum/) | Easy | Array, Hash Table | [solution.cs](../../problems/0001-two-sum/solution.cs) |
| 383 | [Ransom Note](../../problems/0383-ransom-note/) | Easy | Hash Table, String, Counting | [solution.cs](../../problems/0383-ransom-note/solution.cs) |
| 953 | [Verifying an Alien Dictionary](../../problems/0953-verifying-an-alien-dictionary/) | Easy | Array, Hash Table, String | [solution.cs](../../problems/0953-verifying-an-alien-dictionary/solution.cs) |

Practice next: [217. Contains Duplicate](https://leetcode.com/problems/contains-duplicate/) · [242. Valid Anagram](https://leetcode.com/problems/valid-anagram/) · [49. Group Anagrams](https://leetcode.com/problems/group-anagrams/)

## Unit 5: Two pointers and sliding window

Two indices moving through one or two sequences, and a window that grows and shrinks.

| # | Problem | Difficulty | Topics | Solution |
|---:|---|---|---|---|
| 283 | [Move Zeroes](../../problems/0283-move-zeroes/) | Easy | Array, Two Pointers | [solution.cs](../../problems/0283-move-zeroes/solution.cs) |
| 1768 | [Merge Strings Alternately](../../problems/1768-merge-strings-alternately/) | Easy | Two Pointers, String | [solution.cs](../../problems/1768-merge-strings-alternately/solution.cs) |
| 424 | [Longest Repeating Character Replacement](../../problems/0424-longest-repeating-character-replacement/) | Medium | Hash Table, String, Sliding Window | [solution.cs](../../problems/0424-longest-repeating-character-replacement/solution.cs) |

Practice next: [167. Two Sum II - Input Array Is Sorted](https://leetcode.com/problems/two-sum-ii-input-array-is-sorted/) · [3. Longest Substring Without Repeating Characters](https://leetcode.com/problems/longest-substring-without-repeating-characters/) · [11. Container With Most Water](https://leetcode.com/problems/container-with-most-water/)

## Unit 6: Stacks and queues

Last in, first out and first in, first out: matching pairs and remembering what came before.

_No solutions yet._

Practice next: [20. Valid Parentheses](https://leetcode.com/problems/valid-parentheses/) · [232. Implement Queue using Stacks](https://leetcode.com/problems/implement-queue-using-stacks/) · [155. Min Stack](https://leetcode.com/problems/min-stack/)

## Unit 7: Linked lists

Following references, a dummy head node, and the fast and slow pointer technique.

| # | Problem | Difficulty | Topics | Solution |
|---:|---|---|---|---|
| 876 | [Middle of the Linked List](../../problems/0876-middle-of-the-linked-list/) | Easy | Linked List, Two Pointers | [solution.cs](../../problems/0876-middle-of-the-linked-list/solution.cs) |
| 21 | [Merge Two Sorted Lists](../../problems/0021-merge-two-sorted-lists/) | Easy | Linked List, Recursion | [solution.cs](../../problems/0021-merge-two-sorted-lists/solution.cs) |
| 2 | [Add Two Numbers](../../problems/0002-add-two-numbers/) | Medium | Linked List, Math, Recursion | [solution.cs](../../problems/0002-add-two-numbers/solution.cs) |

Practice next: [206. Reverse Linked List](https://leetcode.com/problems/reverse-linked-list/) · [141. Linked List Cycle](https://leetcode.com/problems/linked-list-cycle/) · [19. Remove Nth Node From End of List](https://leetcode.com/problems/remove-nth-node-from-end-of-list/)

## Unit 8: Binary search

Halving a sorted search space, and searching for a boundary rather than a value.

_No solutions yet._

Practice next: [704. Binary Search](https://leetcode.com/problems/binary-search/) · [35. Search Insert Position](https://leetcode.com/problems/search-insert-position/) · [74. Search a 2D Matrix](https://leetcode.com/problems/search-a-2d-matrix/)

## Unit 9: Sorting and heaps

Built-in sorting, merging sorted data, and PriorityQueue for the k largest or smallest items.

_No solutions yet._

Practice next: [88. Merge Sorted Array](https://leetcode.com/problems/merge-sorted-array/) · [1046. Last Stone Weight](https://leetcode.com/problems/last-stone-weight/) · [215. Kth Largest Element in an Array](https://leetcode.com/problems/kth-largest-element-in-an-array/)

## Unit 10: Trees and graphs

Recursion on trees, depth-first and breadth-first search, and re-rooting a tree.

| # | Problem | Difficulty | Topics | Solution |
|---:|---|---|---|---|
| 104 | [Maximum Depth of Binary Tree](../../problems/0104-maximum-depth-of-binary-tree/) | Easy | Tree, Depth-First Search, Breadth-First Search, Binary Tree | [solution.cs](../../problems/0104-maximum-depth-of-binary-tree/solution.cs) |
| 1971 | [Find if Path Exists in Graph](../../problems/1971-find-if-path-exists-in-graph/) | Easy | Depth-First Search, Breadth-First Search, Union-Find, Graph Theory | [solution.cs](../../problems/1971-find-if-path-exists-in-graph/solution.cs) |
| 834 | [Sum of Distances in Tree](../../problems/0834-sum-of-distances-in-tree/) | Hard | Dynamic Programming, Tree, Depth-First Search, Graph Theory, DP on Trees | [solution.cs](../../problems/0834-sum-of-distances-in-tree/solution.cs) |

Practice next: [226. Invert Binary Tree](https://leetcode.com/problems/invert-binary-tree/) · [102. Binary Tree Level Order Traversal](https://leetcode.com/problems/binary-tree-level-order-traversal/) · [200. Number of Islands](https://leetcode.com/problems/number-of-islands/)

## Unit 11: Backtracking

Building every candidate step by step and undoing a choice that leads nowhere.

_No solutions yet._

Practice next: [78. Subsets](https://leetcode.com/problems/subsets/) · [46. Permutations](https://leetcode.com/problems/permutations/) · [39. Combination Sum](https://leetcode.com/problems/combination-sum/)

## Unit 12: Dynamic programming

Overlapping subproblems: from recursion with memoization to a table filled bottom up.

| # | Problem | Difficulty | Topics | Solution |
|---:|---|---|---|---|
| 70 | [Climbing Stairs](../../problems/0070-climbing-stairs/) | Easy | Math, Dynamic Programming, Memoization | [solution.cs](../../problems/0070-climbing-stairs/solution.cs) |
| 746 | [Min Cost Climbing Stairs](../../problems/0746-min-cost-climbing-stairs/) | Easy | Array, Dynamic Programming | [solution.cs](../../problems/0746-min-cost-climbing-stairs/solution.cs) |
| 309 | [Best Time to Buy and Sell Stock with Cooldown](../../problems/0309-best-time-to-buy-and-sell-stock-with-cooldown/) | Medium | Array, Dynamic Programming | [solution.cs](../../problems/0309-best-time-to-buy-and-sell-stock-with-cooldown/solution.cs) |

Practice next: [121. Best Time to Buy and Sell Stock](https://leetcode.com/problems/best-time-to-buy-and-sell-stock/) · [198. House Robber](https://leetcode.com/problems/house-robber/) · [322. Coin Change](https://leetcode.com/problems/coin-change/)
<!-- generated:end -->
