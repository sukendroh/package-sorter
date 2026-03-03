# Package Sorter

A package sorting utility that classifies packages by dimensions and mass.

## Problem Description

Packages are sorted into three stacks based on whether they are **bulky** and/or **heavy**.

### Sorting Categories

- **STANDARD** — not bulky and not heavy
- **SPECIAL** — bulky or heavy (but not both)
- **REJECTED** — both bulky AND heavy

### Classification Rules

**Bulky** if either:
- Volume ≥ 1,000,000 cm³ (width × height × length)
- Any single dimension ≥ 150 cm

**Heavy** if:
- Mass ≥ 20 kg

These exact thresholds are implemented in `PackageSorter.cs`.

## Build & Run

This repository contains a C# implementation in `PackageSorter.cs`. To run the demo using the .NET SDK:

```bash
# If this file is part of a console project, run:
dotnet run

# Or compile and run explicitly (from folder with a project file):
dotnet build
dotnet run --project .
```

If you don't have a project file, create a new console project, replace the generated `Program.cs` with `PackageSorter.cs`, then run `dotnet run`.

## Usage (C#)

The public API exposed by the implementation is `PackageSorter.Sort(width, height, length, mass)` which returns one of the strings: `"STANDARD"`, `"SPECIAL"`, or `"REJECTED"`.

Example snippet:

```csharp
using System;
using PackageSorter;

class Example
{
	static void Main()
	{
		string result1 = PackageSorter.PackageSorter.Sort(100, 100, 100, 15);
		Console.WriteLine(result1); // STANDARD

		string result2 = PackageSorter.PackageSorter.Sort(200, 50, 50, 10);
		Console.WriteLine(result2); // SPECIAL (dimension ≥ 150)

		string result3 = PackageSorter.PackageSorter.Sort(150, 150, 150, 25);
		Console.WriteLine(result3); // REJECTED (bulky and heavy)
	}
}
```

There is also a demo `Program` included in `PackageSorter.cs` that prints several example classifications when run.

## Examples Table

| Width | Height | Length | Mass | Result | Reason |
|-------|--------|--------|------|--------|--------|
| 100 | 100 | 100 | 15 | STANDARD | Neither bulky nor heavy |
| 200 | 50 | 50 | 10 | SPECIAL | Bulky (dimension ≥ 150) |
| 100 | 100 | 100 | 25 | SPECIAL | Heavy (mass ≥ 20) |
| 200 | 100 | 100 | 30 | REJECTED | Both bulky and heavy |
| 101 | 101 | 98 | 19 | SPECIAL | Bulky (volume ≥ 1,000,000) |

## Notes

- The sorting thresholds are defined in `PackageSorter.cs` as constants: volume, dimension, and mass thresholds.
- To adapt the logic, edit `PackageSorter.cs` and run the project again.

## License

MIT License
