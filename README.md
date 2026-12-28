# C# Strings and Characters

A console program that demonstrates common `string`, `char` and `StringBuilder` operations in C#. It is meant for beginners learning how text works in .NET.

## Topics covered

| Topic | Members used |
|---|---|
| Looping over a string | `foreach` |
| Creating strings | assignment, `new string(char[])`, `new string(char[], start, length)`, `new string(char, count)` |
| Length and case | `Length`, `ToLower()`, `ToUpper()` |
| Trimming | `Trim()`, `TrimStart()` |
| Extracting | `Substring()` |
| Searching | `Contains()`, `EndsWith()`, `IndexOf()`, `LastIndexOf()` |
| Modifying | `Replace()`, `Insert()`, `Remove()` |
| Splitting and combining | `Split()`, `string.Join()`, `string.Concat()` |
| Comparing | `CompareTo()`, `string.Compare()`, `Equals()`, `==` |
| Empty checks | `string.IsNullOrEmpty()`, `string.IsNullOrWhiteSpace()` |
| Verbatim strings | `@"..."` for multi-line text and file paths |
| Building strings | `StringBuilder.Append()` |
| Character checks | `char.IsDigit()`, `IsLetter()`, `IsLetterOrDigit()`, `IsUpper()`, `IsSymbol()`, `IsPunctuation()` |

## Requirements

- [.NET SDK](https://dotnet.microsoft.com/download) 6.0 or later, with implicit usings enabled (the default for new console projects)

## How to run

1. Create a new console project:
   ```bash
   dotnet new console -n StringaAndChar
   cd StringaAndChar
   ```
2. Replace the contents of `Program.cs` with the program's code.
3. Run it:
   ```bash
   dotnet run
   ```

You can also open the project in Visual Studio and press **Ctrl + F5**.

## Key concepts

- **Strings are immutable.** Methods such as `Replace()` or `Remove()` return a new string and leave the original unchanged.
- **`StringBuilder` is mutable.** It is a better choice when you change text many times, for example inside a loop.
- **Indexes start at 0.** The first character of a string is at position 0.
- **Comparisons are case-sensitive here.** Use `StringComparison.OrdinalIgnoreCase` to ignore case.
- **`CompareTo()` and `Compare()`** return a negative number, zero or a positive number, showing the sort order of the two strings.

## Sample results

The original string is `"Welcome to , C# Programming"`.

| Expression | Result |
|---|---|
| `string1.Contains("welcome")` | `False` (lowercase `w`) |
| `string1.EndsWith("ing")` | `True` |
| `string1.IndexOf("m")` | `5` |
| `string1.LastIndexOf("m")` | `23` |
| `originalString.Substring(5, 6)` | `"me to "` |
| `string1.Remove(6)` | `"Welcom"` |
| `"abc" == "ABC"` | `False` |
| `string.Compare("abc", "ABC", true)` | `0` (equal) |
