# Courses

The problems in this repository are grouped into courses, one per programming language. A course is
an ordered list of units; a unit is one topic with a few problems, from easier to harder.

| Course | For whom |
|---|---|
| [Algorithms and Data Structures in C#](csharp/README.md) | You can write a C# console program and want to practise algorithms, for example before a technical interview. |
| [Problem Solving in Python](python/README.md) | You know Python basics and want to practise on small, exact tasks. |

## How a lesson works

Each problem is one lesson:

1. **Problem:** read it on LeetCode; statements are not copied here.
2. **Idea:** the concept of the unit and how it applies to this problem.
3. **First solution:** the straightforward approach, and why it is too slow or too complicated.
4. **Better solution:** the solution in this repository, with its time and space complexity.
5. **Tests:** the examples from the statement plus edge cases.
6. **Practice next:** one or two problems from the unit's "Practice next" list.

## Editing the courses

Units are defined in [courses.json](courses.json): a title, a one-line summary, the solved problems
in teaching order, and problems to practise next. A unit without solved problems is a planned one.
After a change, run `dotnet run tools/LeetCodeSync.cs -- build` from the repository root to
regenerate the course pages and the index.

Notes for a lesson (the idea, complexity, common mistakes) go into the problem's `README.md`, below
the generated block; the build keeps them.

## Roadmap

- [ ] Notes for every problem: the idea and the complexity.
- [ ] Runnable tests: an xUnit project for C#, pytest for Python.
- [ ] Solutions for the planned C# units: stacks and queues, binary search, sorting and heaps, backtracking.
- [ ] Python solutions for the remaining units, ported from the C# course.
