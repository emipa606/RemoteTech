# GitHub Copilot Instructions for Remote Tech (Continued) Mod

## Mod Overview and Purpose

Remote Tech (Continued) is a rich content mod for the RimWorld game that focuses on remotely detonated explosives. These explosives allow for more effective and strategic base defenses, resource mining, and other functionalities. The mod offers low-tech makeshift explosives for early colonies and advanced chemical charges and automated defenses for late-game scenarios.

## Key Features and Systems

### Research
- **Makeshift Explosives**: Basic explosives that can be made using a campfire and crafting spot.
- **Advanced Explosives**: More powerful explosives that can be purchased from traders or crafted at an explosives workshop.
- **Remote Detonator**: Allows explosives to be triggered via radio signal. Can be upgraded with channels to divide explosives into groups.

### Explosives
- **Placement**: Explosives can be placed using the build menu under the Remote Tech category.
- **Triggering**: Basic explosives can be triggered using detonator wire connected to a manual detonator. Advanced explosives can be triggered via radio signal.

### AI and Interaction
- **AI Jobs**: Includes AI job drivers for various tasks such as smoothing foam walls, drying detonator wire, and red button fever.
- **Pawn Detonation**: Interface for pawns that can be detonated, providing additional gameplay mechanics.

## Coding Patterns and Conventions

### Naming Conventions
- **Classes**: PascalCase (e.g., `JobDriver_SmoothFoamWall`)
- **Methods**: PascalCase (e.g., `ExposeData`, `MakeNewToils`)
- **Interfaces**: PascalCase (e.g., `IPawnDetonateable`)

### File Organization
- **AI**: Classes related to AI jobs are located in the `AI` directory.
- **Defs**: XML files defining game data are located in the `Defs` directory.

### Coding Standards
- **Comments**: Use XML documentation comments for classes and methods to provide clear descriptions.
- **Error Handling**: Implement robust error handling for unexpected situations.

## XML Integration

### Defs
- **ApparelLayerDefs**: Defines apparel layers.
- **DamageDefs**: Defines various damage types.
- **KeyBindingCategoryDefs**: Defines key binding categories.
- **KeyBindingDefs**: Defines specific key bindings.
- **MentalStateDefs**: Defines mental states and breaks.

### Usage
- Use XML files to define game data such as new items, abilities, and behaviors.
- Ensure XML files are correctly structured and validated against the RimWorld schema.

## Harmony Patching

### Overview
- **Harmony**: Used for patching existing game code to add, modify, or remove functionalities.
- **Patching**: Apply patches in the `RemoteTech` namespace to extend or modify RimWorld's behavior.

### Examples
- **Example Patch**:
  csharp
  [HarmonyPatch(typeof(Thing), "GetGizmos")]
  public static class Thing_GetGizmos_Patch
  {
      [HarmonyPostfix]
      public static void Postfix(Thing __instance, ref IEnumerable<Gizmo> __result)
      {
          if (__instance is Explosive explosive)
          {
              __result = __result.Concat(new List<Gizmo> { explosive.GetRemoteDetonationGizmo() });
          }
      }
  }
  

### Guidelines
- **Patch Naming**: Name patch classes and methods clearly to indicate their purpose.
- **Testing**: Thoroughly test patches to ensure they do not break existing game mechanics.

## Suggestions for Copilot

### General Recommendations
- **Documentation**: Generate XML documentation comments for new classes and methods.
- **Error Handling**: Include error handling in new methods and classes.

### Specific Requests
- **AI Job Drivers**: Suggest new AI job drivers for additional tasks.
- **Explosive Types**: Suggest new types of explosives with unique properties.
- **Patches**: Suggest patches to enhance existing game mechanics.

### Example Requests
- **New AI Job Driver**:
  csharp
  // Suggestion: Create a new AI job driver for installing remote detonators.
  public class JobDriver_InstallRemoteDetonator : JobDriver
  {
      public override void ExposeData()
      {
          base.ExposeData();
      }

      public override IEnumerable<Toil> MakeNewToils()
      {
          yield return Toils_Goto.GotoCell(TargetIndex.A, PathEndMode.InteractionCell);
          yield return Toils_General.Wait(500);
          yield return Toils_General.Do(x => x.GetComponent<RemoteDetonator>().Install());
      }

      public override bool TryMakePreToilReservations(bool errorOnFailed)
      {
          return pawn.Reserve(TargetIndex.A, job);
      }
  }
  

- **New Explosive Type**:
  xml
  <!-- Suggestion: Define a new explosive type for advanced chemical charges. -->
  <Def>
      <defName>AdvancedChemicalCharge</defName>
      <label>Advanced Chemical Charge</label>
      <description>Advanced explosive with increased power and range.</description>
      <thingCategories>
          <li>Explosive</li>
      </thingCategories>
      <statBases>
          <stat>
              <defName>Power</defName>
              <value>100</value>
          </stat>
          <stat>
              <defName>Range</defName>
              <value>20</value>
          </stat>
      </statBases>
  </Def>
  

### Testing and Validation
- **Testing**: Ensure all new features and patches are thoroughly tested in the RimWorld game.
- **Validation**: Validate XML files against the RimWorld schema to ensure they are correctly structured.

By following these guidelines and recommendations, you can contribute effectively to the Remote Tech (Continued) mod and enhance the RimWorld experience for players.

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

