# MultiFileParty – Exercise 05

## Overview
This solution demonstrates a multi-project C# setup with:
- One entry-point console app (HelloConsole)
- One callable console-style module (UtilityConsole)
- One shared class library (SharedUtilities)

# Original Challenge
🧩 Challenge (20–30 min)
Create a small solution structure that proves you understand how projects/files relate.

### Requirements**
1. Create a **Solution** with **two Console App projects**:
   - `HelloConsole`
   - `UtilityConsole`

2. In each project:
   - Add **two code files**:
     - `Program.cs`
     - `Banner.cs` (or similar)
   - `Banner` contains a method like `PrintBanner()` that prints a header.
   - `Program.Main` calls `Banner.PrintBanner()` and then prints one unique line per project.

3. Practice building/running each:
   - Run `HelloConsole`
   - Set `UtilityConsole` as **Startup Project**, then run again

### Bonus (optional)**
- Add a third “library-style” project **Class Library** named `SharedUtilities`.
  - Add a `TextHelpers` class with a method like `MakeTitle(string text)`.
  - Reference it from both console projects and use it to format output.

# Updated Challenge Based on Deviation from Unclear Copilot Generated Exercise
The original prompt asked to run HelloConsole and UtilityConsole independently by switching the startup project.
I intentionally deviated to practice a common pattern:

- HelloConsole is the single entry-point executable (menu/orchestrator).
- UtilityConsole is referenced by HelloConsole and invoked as a callable module.
- SharedUtilities is a class library used by both.

This demonstrates project references, access modifiers across assemblies, and multi-file structure.




### Project Roles
- HelloConsole: Main entry point and menu-based orchestrator
- UtilityConsole: Callable module invoked by HelloConsole
- SharedUtilities: Shared logic (name prompts, formatting helpers)

### How to Run
```bash
dotnet build
dotnet run --project HelloConsole/HelloConsole.csproj