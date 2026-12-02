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
5. **Tests:** my own examples plus edge cases.
6. **Practice next:** one or two problems from the unit's "Practice next" list.

The full lesson is part of the course at [akademie.hittl.cz](https://akademie.hittl.cz/), for course
participants (sign-in required). This repository keeps my solution and its tests.

## Editing the courses

Units are defined in [courses.json](courses.json): a title, a one-line summary, the solved problems
in teaching order, and problems to practise next. A unit without solved problems is a planned one.
After a change, run `dotnet run --project tools/LeetCodeSync -- build` from the repository root to
regenerate the course pages and the index.

The address of the course pages is `academy` in the same file.

## Roadmap

- [ ] Tests for every problem (`dotnet run --project tools/LeetCodeSync -- verify`).
- [ ] Solutions for the planned C# units: stacks and queues, binary search, sorting and heaps, backtracking.
- [ ] Python solutions for the remaining units, ported from the C# course.
