## MultiFileParty – Exercise 05

### Overview
This solution demonstrates a multi-project C# setup with:
- One entry-point console app (HelloConsole)
- One callable console-style module (UtilityConsole)
- One shared class library (SharedUtilities)

### Project Roles
- HelloConsole: Main entry point and menu-based orchestrator
- UtilityConsole: Callable module invoked by HelloConsole
- SharedUtilities: Shared logic (name prompts, formatting helpers)

### How to Run
```bash
dotnet build
dotnet run --project HelloConsole/HelloConsole.csproj