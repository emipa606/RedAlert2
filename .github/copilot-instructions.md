# GitHub Copilot Instructions for Red Alert 2 (Continued) Mod

## Mod Overview and Purpose

Red Alert 2 (Continued) is a RimWorld mod that updates the original AKreedz mod. It adds new factions, enemy pawns, defense architectures, and buildings, enhancing the gaming experience with a variety of new units and structures. This mod also supports Trait Value and uses Asset Bundles to maintain a smaller file size.

## Key Features and Systems

### New Factions
- **Soviet, Allied, and Yuri**: These factions are mostly enemies, with Yuri being an eternal foe.

### New Enemy Pawns
- **Conscript, G.I, Initiate, Tesla Trooper, Siege Cadre, Brute, Desolator, Sniper, Yuri, Chrono Legionnaire, Engineer, Tanya, Rhino Tank, Grizzly Tank, Apocalypse Tank**: Each unit has unique abilities and behaviors.

### New Defense Architectures
- **Sentinel gun, Pillbox, Tesla coil, Prism tower, Earth hammer defense device, Grand Cannon, AA-gun**: These buildings offer various defense capabilities.

### New Buildings
- **Tesla Reactor, Nuclear Reactor, Barracks, Ore Refinery, Grinder, Super Weapon**: These buildings add new functionality and strategic elements to the game.

### Miscellaneous Things
- **Soviet, Allied, and Yuri technological tables, Faction tech core, Apocalypse Tank Gun, Tanya's Note**: These items provide additional resources and unlock new features.

### Other Functions
- **BGM for Soviet, Allied, and Yuri army invasions**: Enhances the immersion with appropriate background music.

## Coding Patterns and Conventions

### General Guidelines
- **Code organization**: Ensure that code is well-organized, with clear separation of concerns and modular design.
- **Naming conventions**: Use PascalCase for class names and camelCase for method and variable names.
- **Documentation**: Write clear and concise documentation for methods and classes to facilitate understanding and maintenance.

### C# Coding Patterns
- **Encapsulation**: Use private fields and public properties where appropriate.
- **Inheritance**: Utilize inheritance to create a clear hierarchy of classes.
- **Polymorphism**: Implement polymorphism to allow for flexible and extensible code.
- **Event Handling**: Use events to handle interactions between different parts of the mod.

### XML Integration
- **Def files**: Use XML definitions to define game entities such as factions, pawns, buildings, and more.
- **Mod integration**: Ensure that XML defs are correctly integrated into the RimWorld game.

## Harmony Patching

### Overview
Harmony patching is used to modify existing RimWorld code without altering the original game files. This allows for more flexibility and easier maintenance of the mod.

### Common Practices
- **Patch Location**: Place patches in the `Patches` directory within your mod project.
- **Patch Naming**: Name patch files descriptively to indicate what they modify.
- **Patch Method**: Use the `HarmonyMethod` attribute to specify the target method and patch method.

### Example Patch
csharp
using HarmonyLib;
using Verse;

namespace RedAlert2.Patches
{
    [HarmonyPatch(typeof(Thing), nameof(Thing.DrawAt))]
    public static class Thing_DrawAt_Patch
    {
        [HarmonyPostfix]
        public static void Postfix(Thing __instance, Vector3 drawLoc, bool flip)
        {
            // Custom drawing logic
        }
    }
}


## Suggestions for Copilot

### General Suggestions
- **Provide context**: When asking Copilot for help, provide as much context as possible, including the specific issue or task you're working on.
- **Specify requirements**: Clearly state any specific requirements or constraints that Copilot should consider.

### C# Suggestions
- **Code snippets**: When requesting code snippets, specify the language and context (e.g., class, method).
- **Examples**: Provide examples of similar code or functionality to help Copilot understand your needs.

### XML Suggestions
- **Def definitions**: When working with XML defs, specify the type of def (e.g., faction, pawn, building) and any specific attributes or values you need.
- **Integration**: Ask Copilot for guidance on how to integrate XML defs into the RimWorld game.

## Conclusion

By following these guidelines, you can effectively use GitHub Copilot to assist in developing the Red Alert 2 (Continued) mod. Remember to maintain a clear understanding of the mod's structure and functionality, and leverage Copilot to enhance your coding efficiency and creativity.

## Project Solution Guidelines
- Relevant mod XML files are included as Solution Items under the solution folder named XML, these can be read and modified from within the solution.
- Use these in-solution XML files as the primary files for reference and modification.
- The `.github/copilot-instructions.md` file is included in the solution under the `.github` solution folder, so it should be read/modified from within the solution instead of using paths outside the solution. Update this file once only, as it and the parent-path solution reference point to the same file in this workspace.
- When making functional changes in this mod, ensure the documented features stay in sync with implementation; use the in-solution `.github` copy as the primary file.
- In the solution is also a project called Assembly-CSharp, containing a read-only version of the decompiled game source, for reference and debugging purposes.
- For any new documentation, update this copilot-instructions.md file rather than creating separate documentation files.


## Temporary files

- Do not create temporary files, build output, test artifacts, or Copilot session
  folders inside the mod root.
- Store temporary artifacts under `%USERPROFILE%\CopilotTemp\[modname]`.
- Direct build and test output there as well, without changing project settings.
- Clean up task-specific temporary artifacts when finished.

## Hard rules (must follow)
- Do NOT run commands that modify the repo (no git commit, git apply, dotnet format) unless explicitly asked.
- Prefer minimal reads: read only the smallest code region needed (around the suspicious lines).
- When mentioning SonarQube issues, automatically use the SonarQube MCP service to fetch and address issues instead of making inferred fixes without querying SonarQube first.
- When mentioning the rimworld log, automatically use the Rimworld MCP service to fetch the log.

