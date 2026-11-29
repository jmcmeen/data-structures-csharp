# Data Structures in C#

[![CI](https://github.com/jmcmeen/data-structures-csharp/actions/workflows/ci.yml/badge.svg)](https://github.com/jmcmeen/data-structures-csharp/actions/workflows/ci.yml)

Hello World! Here you will find a set of C# projects covering data structures and algorithms
in computer science and programming using C#. These examples were developed for a college/university
data structures course. Many of the examples have comments to guide your thoughts as you learn!

## Topics

Each folder is one small project, numbered by chapter.

| Folders | Topic |
| --- | --- |
| 01 | C# refresher: Hello World, value and reference types, the path of execution, extension methods, static members |
| 02 | Algorithms |
| 03 | Arrays and sorting algorithms |
| 04 | Lists, and a linked list built from scratch |
| 05 | Stacks and queues, including ones built from scratch |
| 06 | Dictionaries and sets, and a hash table built from scratch |
| 07 | Trees: general trees, binary search trees and tries |
| 08 | Graphs: edges, coloring, shortest paths and minimum spanning trees |
| 09 | Algorithm design: recursion, divide and conquer, dynamic programming, greedy algorithms, brute force, backtracking, genetic algorithms |

`LabUtils` holds the shared data structures (trees, graphs, sorting, circular lists and queues,
and the linked lists, stacks, queues and hash tables built from scratch) the examples use.

## Getting started

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download). To work in an IDE, use
[Visual Studio 2026](https://visualstudio.microsoft.com/) or later (Visual Studio 2022 can't open
.NET 10 projects), or [VS Code](https://code.visualstudio.com/) with the C# Dev Kit extension.

Run any example from the repository folder:

```
dotnet run --project 05-ReversingWord
```

Or open `data-structures.sln` in Visual Studio, right-click a project and choose
**Set as Startup Project**, then run it.

## Notes

- `09-FractalGeneration` draws with System.Drawing, which only works on Windows, so it targets
  Windows and only runs there.

## Helpful links

- [C# language documentation](https://learn.microsoft.com/en-us/dotnet/csharp/)
- [Microsoft Learn](https://learn.microsoft.com/)
- [W3Schools C# tutorial](https://www.w3schools.com/cs/index.php)

If you have any suggestions for additions or changes, please contact me
[here](mailto:johnmcmeen@gmail.com).

## Acknowledgments

Much of this material comes from [C-Sharp-Data-Structures-and-Algorithms---Second-Edition](https://github.com/PacktPublishing/C-Sharp-Data-Structures-and-Algorithms---Second-Edition)
by Packt Publishing, the companion code for *C# Data Structures and Algorithms* (2nd edition) by
Marcin Jamro. The chapter projects (03 onward, except `03-1-Arrays`, `04-1-Lists`, `04-2-BuildALinkedList`,
`05-1-BuildAStackAndQueue` and `06-1-BuildAHashTable`) and the data structures in `LabUtils`
(except `LinkedList`, `StackQueue` and `HashTable`) come from it.

## Releases

Merges to `main` are released as patch versions. See
[CHANGELOG.md](CHANGELOG.md) and the [releases](https://github.com/jmcmeen/data-structures-csharp/releases).

## License

[MIT](LICENSE): Copyright (c) 2023 Packt for the book's code, and Copyright (c) 2024-2026 John McMeen for the rest.
