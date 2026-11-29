# Changelog

All notable changes to this project are documented here. The format is based on
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this project adheres to
[Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [0.1.4] - 2026-11-29

### Added

- `06-1-BuildAHashTable`: hash tables built from scratch in `LabUtils/HashTable`, one with chaining and one with linear probing (with deleted markers), showing hash codes, buckets, collisions, load factor and resizing, and a lookup timing against `List<T>`.

## [0.1.3] - 2026-11-29

### Added

- `05-1-BuildAStackAndQueue`: a stack and a queue each built two ways, on an array (a circular one for the queue) and from linked nodes, in `LabUtils/StackQueue`, with an undo example and a balanced-brackets checker.

## [0.1.2] - 2026-11-29

### Added

- `04-2-BuildALinkedList`: singly and doubly linked lists built from scratch (in `LabUtils/LinkedList`), with insert, remove, reverse, walking backwards, and a timing comparison with `List<T>`.

## [0.1.1] - 2026-11-29

### Added

- Lessons for `02-1-Algorithms` (Big O by counting steps) and `04-1-Lists` (`List<T>` and `LinkedList<T>`).

### Changed

- `09-FractalGeneration` targets Windows (`net10.0-windows`), since System.Drawing only works there, and uses System.Drawing.Common 11.0.0.
- README: a Notes section for platform-specific examples; `09-FractalGeneration` says it is Windows-only in its comments.

## [0.1.0] - 2026-11-29

### Added

- Copyright line for the code written here, next to Packt's MIT notice for the book's code, and a note on which projects come from the book.
- CI builds the solution on every push to `main` and every pull request, and fails on compiler warnings.
- Merges to `main` are released as patch versions, with GitHub release notes taken from this changelog.
- Dependabot keeps the GitHub Actions and NuGet packages up to date (one grouped PR per ecosystem each week).

### Changed

- All projects target .NET 10 (they were on .NET 8 and 9, which reached end of support on 2026-11-10). `System.Drawing.Common` is now 10.0.15.
- README: how to build and run the examples, and up-to-date requirements.

### Fixed

- The solution builds without compiler warnings.
- The README's contact link opens an email instead of a missing page.

