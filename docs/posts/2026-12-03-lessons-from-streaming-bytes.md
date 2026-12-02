---
NoTitle: true
Title: Lessons from streaming bytes in NuStreamDocs
Description: How NuStreamDocs turns Markdown into HTML without creating garbage, the modern .NET APIs that make it possible, and how it compares with Markdig on a real set of documents.
Author: Glenn Watson
Published: 2026-12-03
Tags: .NET, Performance, NuStreamDocs
---

# Lessons from streaming bytes in NuStreamDocs

I built [NuStreamDocs](https://github.com/glennawatson/NuStreamDocs) to generate documentation sites, including this one.
It follows one rule: the text stays as bytes from the moment it leaves the disk until it goes back to disk as HTML.
This post covers what I learned following that rule, the .NET APIs that make it practical, and what it buys in speed.

**The short version:** the core of NuStreamDocs builds the 211-page ReactiveUI website in about 11 milliseconds.
In its own benchmarks, the parser, the renderer and the syntax highlighter make no allocations at all.
An allocation is when a program asks for a new piece of memory to hold something, such as a string or an array.
On the same real documents, it builds a whole site 17 times faster than MkDocs, 29 times faster than Statiq and 52 times faster than Zensical.
It also turns Markdown into HTML about three times faster than Markdig, a popular and well-optimised .NET Markdown engine, and allocates more than 100 times less memory.

## Why allocations matter

Every allocation eventually becomes garbage.
The garbage collector is the part of .NET that finds memory nobody uses any more and frees it.
It has to stop or slow your program while it works, so the less garbage you make, the less often it runs.

A documentation site has hundreds or thousands of pages.
A few small allocations per word or per link add up to millions of objects per build.
Most of the lessons below are about not making them in the first place.

## Lesson 1: keep the text as bytes

Files and web pages store text as UTF-8, where each English letter takes one byte.
A .NET `string` stores text as UTF-16, where each English letter takes two bytes.

Most Markdown engines in .NET take a `string`.
That means every file is converted from UTF-8 to UTF-16 on the way in, and the HTML is converted back to UTF-8 on the way out.
Each conversion allocates a new copy the size of the document.

NuStreamDocs reads each file as bytes and never turns it into a `string`.
Its entry point takes UTF-8 bytes in and writes UTF-8 bytes out:

```csharp
public static void Render(ReadOnlySpan<byte> markdown, IBufferWriter<byte> writer)
```

`ReadOnlySpan<byte>` is a span, a window onto memory that already exists.
Making a span copies nothing and allocates nothing.
`IBufferWriter<byte>` is a buffer writer, something you can write bytes into without knowing in advance where they end up.
Lessons 2 and 3 come back to both.

Fixed text in the code uses UTF-8 string literals.
Adding `u8` after a string tells the C# compiler to store it as UTF-8 bytes when it builds the program, so nothing is converted while the program runs:

```csharp
if (source.IndexOf("]:"u8) >= 0)
{
    // The page may contain reference-style links.
}
```

The rule is strict enough that `string` is banned in NuStreamDocs' production code.
Some outside APIs do need a `string`.
Where text crosses into one of those, a small wrapper type called `ApiCompatString` marks the spot, so it is easy to find in review.

## Lesson 2: read with spans, not substrings

A parser reads the Markdown and works out its structure: which lines are headings, which are lists, where each link starts and ends.

`Substring` allocates a new string every time you call it.
A parser that calls it for every heading, link and word creates thousands of small objects per page.

A slice of a span costs nothing.
`text[start..end]` gives you a view of the same memory, so the parser can pass pieces of the page around without copying them.

## Lesson 3: write into a buffer writer

A renderer takes the structure the parser found and writes it out as HTML.

Building HTML with `StringBuilder` or by joining strings grows and copies a buffer as the page gets longer.
It then copies the result once more to make the final `string`.

The NuStreamDocs renderer writes HTML straight into the buffer writer.
The caller decides where the bytes go.
In a site build, the same buffer is reset and reused for every page, so after the first page it never needs to grow again.

## Lesson 4: check before you work

Most pages do not use most features.
Most pages have no tabs to expand, no reference-style links and no citations.
So each step first asks one cheap question, and skips all its work when the answer is no:

```csharp
// Only pages that contain a tab pay for tab expansion.
internal static bool MayNeedExpansion(ReadOnlySpan<byte> source) => source.IndexOf(Tab) >= 0;
```

The question is cheap because `IndexOf` on a span of bytes is vectorised.
Vectorised code uses SIMD (single instruction, multiple data), a CPU feature that checks 16, 32 or 64 bytes in one step instead of one byte at a time.

The bibliography step shows how much this matters.
A page with no citations passes through it in 225 nanoseconds, which is 225 billionths of a second.

## Lesson 5: search with `SearchValues`

Escaping HTML means finding every `&`, `<`, `>` and `"` and replacing it with a safe code such as `&amp;`.
Checking each byte against four characters in a loop is slow.

.NET 8 added `SearchValues`, which works out the fastest way to search for a fixed set of values once, up front.
NuStreamDocs builds the set once and uses it for every page:

```csharp
private static readonly SearchValues<byte> EscapeBytes = SearchValues.Create("&<>\""u8);
```

The escaper then jumps from one special byte to the next, and copies everything between them in one block:

```csharp
var idx = cursor.IndexOfAny(EscapeBytes);
```

A page with nothing to escape is copied in a single step.

## Lesson 6: rent and reuse buffers

Some steps need a temporary buffer, for example to hold a page after its tabs have been expanded.
Allocating a fresh array for that on every page would undo the rest of the work.

`ArrayPool<byte>.Shared` is a shared pool of arrays.
You borrow an array with `Rent` and give it back with `Return`, so the next caller can use it:

```csharp
var buffer = ArrayPool<byte>.Shared.Rent(length);
try
{
    // Use the buffer.
}
finally
{
    ArrayPool<byte>.Shared.Return(buffer);
}
```

The renderer also keeps one list of parsed blocks per thread, and reuses it for that thread's next page.
A thread is one of the workers that render pages side by side.
The renderer stops keeping a list once it has grown very large, so one huge page cannot hold on to megabytes of memory for the rest of the build.

## Lesson 7: give up the convenient tools in hot paths

A hot path is code that runs so often that its speed decides the speed of the whole program.
Three convenient tools are banned from NuStreamDocs' production code, because they cost too much there:

- **Regular expressions.** A regular expression is a pattern language for matching text. Each pattern runs on a general matching engine. A small scanner written for one pattern is faster, and its behaviour is easier to see.
- **LINQ.** LINQ is .NET's query syntax for collections, such as `pages.Where(p => p.IsDraft)`. It creates small helper objects on most calls. A plain `for` loop over an array does not.
- **`string`.** For the reasons in lesson 1.

That sounds harsh.
In practice the scanners are short, and each one has tests that pin down exactly what it matches.

## Lesson 8: measure, don't guess

I could not have found most of these wins by reading code.
Every change goes through [BenchmarkDotNet](https://benchmarkdotnet.org/), the standard tool for timing .NET code.
Allocations are traced with EventPipe, the .NET runtime's built-in recorder, which logs what was allocated and which code asked for it.

The traces show where the memory and time go:

- 81% of all memory allocated across the benchmark suite is `byte[]`, the UTF-8 buffers the pipeline is designed around.
- `string` is 3.6%, and appears only where text crosses into an outside API.
- The busiest functions are the runtime's own vectorised `IndexOf` and its memory copy. No single NuStreamDocs method uses more than 1.1% of the CPU time.

That last point is the goal.
When the top of the profile is the runtime's SIMD code, the program spends its time searching and copying bytes, which is all a renderer should be doing.

## The numbers

### NuStreamDocs on its own

These figures come from the [NuStreamDocs benchmark results](https://github.com/glennawatson/NuStreamDocs/blob/main/src/benchmarks/results.md), measured on an AMD Ryzen 7 5800X with .NET 10.
A microsecond (µs) is a millionth of a second, and a millisecond (ms) is a thousandth.

| Workload | Time | Memory allocated |
| --- | --: | --: |
| Parse a 1,000-paragraph page | 160 µs | 0 B |
| Render a 1,000-paragraph page | 138 µs | 0 B |
| Highlight a C# snippet | 76 µs | 0 B |
| Build the 211-page ReactiveUI site, core pipeline | 11.2 ms | 770 KB |
| Build the same site with all common plugins | 87.9 ms | 13.2 MB |

That is about 19,000 pages a second for the core pipeline, and about 2,400 pages a second with navigation, highlighting, search and diagrams turned on.
These build times include reading the files and writing the HTML to disk.

### NuStreamDocs against MkDocs, Zensical and Statiq

These are whole-site generators, so the fair test is a full site build.
MkDocs is the Python site generator most documentation sites use.
Zensical is a newer Python and Rust generator from the team behind Material for MkDocs.
Statiq is a .NET site generator, and it built this site before NuStreamDocs did.

Each tool built the same 337 ReactiveUI pages with its default settings and no extra plugins.
NuStreamDocs, MkDocs and Zensical used their default themes, and Statiq used no theme.
Each build started the tool as a new program, so the time includes start-up, which is what you wait for at the command line.
The output folder was deleted before every build, so no tool could reuse an earlier one.
For Zensical I also passed `--clean`, which clears its own cache.

| Tool | Average build | Spread | Compared with NuStreamDocs |
| --- | --: | --: | --: |
| NuStreamDocs 1.20.1 | 148 ms | ±9 ms | |
| MkDocs 1.6.1 | 2,603 ms | ±23 ms | 17.6 times slower |
| Statiq.Web 1.0.0-beta.60 | 4,285 ms | ±217 ms | 29 times slower |
| Zensical 0.0.63 | 7,661 ms | ±76 ms | 52 times slower |

Each time is the average of 10 builds after 2 warm-up builds.
The spread is the standard deviation, a measure of how much the 10 builds varied.

NuStreamDocs finished the whole site in about a seventh of a second, including starting .NET.

This test has limits too.
The themes are different, so each tool wrote different HTML around the same content.
Zensical is built to be fast at rebuilding a site after a small change, using its cache, and this test measures only a full build from scratch.
Statiq wrote 335 pages rather than 337, and MkDocs and Zensical each added a 404 page.

### NuStreamDocs against Markdig

To see how the byte-first approach compares, I rendered the same documents with NuStreamDocs 1.20.1 and with [Markdig](https://github.com/xoofx/markdig) 1.6.0.
The test set is the 337 Markdown pages of the ReactiveUI website, 4.65 MB in all.
Each run renders every page once.

I gave Markdig its best case.
Its pages were already loaded as strings, so the time to convert them from UTF-8 is not counted.
I measured it two ways: returning a new string per page, and writing into one reused `StringWriter`.
Both engines ran with no extensions, and both skipped each page's front matter, the block of settings at the top of the file.

| Engine | .NET 10 | .NET 11 | Memory allocated |
| --- | --: | --: | --: |
| NuStreamDocs, bytes into a reused buffer | 5.89 ms | 5.80 ms | 256 KB |
| Markdig, string into a reused `StringWriter` | 17.59 ms | 17.20 ms | 26.9 MB |
| Markdig, string into a new string | 20.22 ms | 19.75 ms | 37.7 MB |

NuStreamDocs rendered the pages about three times faster.
It allocated 105 times less memory than Markdig's fastest method, and 147 times less than its usual one.

Memory tells the bigger story.
The garbage collector sorts objects into generations by age.
Generation 0 holds new objects and is cheap to clean.
Generation 2 holds objects that survived earlier passes, and cleaning it is the most expensive pass of all.
Markdig's usual method caused generation 2 collections during the run.
NuStreamDocs caused none, and fewer than one cheap generation 0 collection per run.
In a real build, that difference grows with every page.

Each time is the average of 15 runs after 5 warm-up runs, and every result sat well outside its margin of error.
I ran it with BenchmarkDotNet 0.16 on an Intel Core Ultra 5 250K Plus under Fedora Linux, pinned to five performance cores.

Two limits are worth knowing.
First, the two engines do not produce identical HTML, so this compares two engines doing the same job, not the same output byte for byte.
Second, this is one machine and one set of documents.
Your pages and your hardware will give different numbers, but the gap in memory comes from the design, so I expect it to hold.

## What I would tell someone starting out

- Decide early what form your data lives in, and keep it in that form. Every conversion costs a copy.
- Treat every allocation in a loop as a bug until a measurement says otherwise.
- Ask the cheap question first. Most of the work you skip is the fastest work there is.
- Lean on the runtime. `IndexOf`, `SearchValues` and `ArrayPool` are faster than anything I would write by hand.
- Measure every change, and keep only what the numbers prove.

NuStreamDocs is open source on [GitHub](https://github.com/glennawatson/NuStreamDocs), and this site is built with it.
