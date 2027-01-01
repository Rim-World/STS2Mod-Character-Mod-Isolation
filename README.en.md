# Character Mod Isolation

English | [简体中文](README.md)

Third-party character mods for Slay the Spire 2 usually bring their own cards, relics, and potions. Some also add events, encounters, Ancients, and acts. When many character mods are enabled, their content enters vanilla-character runs and pollutes vanilla content. Character mods can also pollute each other's content. Removing this content normally requires disabling character mods in the mod settings and restarting the game.

This mod keeps character mods enabled while it isolates the content added by character mods for the current run's character. If you like this mod, welcome to check out my other mods.

## Design Goals

This mod has the following goals:

1. When playing a vanilla character, isolate content from character mods.
2. When playing a character from a character mod, isolate content from other character mods.
3. Save players from repeatedly disabling and enabling mods. Other types of mods are unaffected in automatic mode.

## Main Features

At the start of each run, this mod checks the run's character and the loaded character mods. It then decides which mod content to isolate.

Under the default settings:

1. If the run's character is a vanilla character, isolate all cards, relics, potions, events, encounters, Ancients, and acts added by character mods.
2. If the run's character comes from character mod A, keep all of A's content and isolate content from other character mods B, C, D, and so on. Vanilla content is unaffected.
3. The filter covers cards, relics, potions, events, encounters, Ancients, and acts, including the Act 4 map that comes with a character mod.

An encounter is a fight against a monster or a group of monsters.

Under manual settings, you can decide which mods are isolated and which mods' content is allowed to appear in other characters' games.

Note:

1. This is not a general-purpose mod content manager. It cannot finely control every piece of content in every mod.
2. This mod can manage only mods that inject content through the official standard mechanism, mainly character mods. Mods that directly modify vanilla cards, relics, and other content with Harmony patches cannot be isolated.

## Other Features and Details

The settings page is provided by RitsuLib.

1. Master switch: enabled by default. When off, this mod changes nothing.
2. Category switches: cards, relics, potions, events, encounters, Ancients, and acts can be disabled separately.
3. Operation mode: automatic detection or manual selection. Automatic detection is the default.
4. Automatic detection: the mod examines only enabled mods. It identifies character mods by registered characters and concrete `CharacterModel` subclasses. The settings page shows detection results, mod IDs, and the current run status. It also provides a "Re-detect" button.
5. Manual selection: this mode skips automatic detection and lists all enabled mods except this mod. Checked mods are treated as character mods. The current character's mod is always protected. If no mods are checked, nothing is filtered.

Mods appear with their Steam Workshop titles. The title prefers the same language as the game setting. A basic list filter lets you show character mods only, so you do not need to scroll through many mods.

6. Verbose log: disabled by default. Enable it when diagnosing filter problems.

Changes on the settings page take effect immediately. Content already generated or saved is not recalculated, deleted, or rewritten.

7. Multiplayer support: multiplayer is supported as an experimental feature and may contain bugs. The host, who creates the game room, must enable the multiplayer switch on the RitsuLib settings page. The switch is off by default. The mod filters all players' content according to the host's settings. The host's settings do not modify or overwrite your locally saved settings.

## Impact and Limitations

When playing a vanilla character, this mod isolates content from character mods. The run becomes equivalent to one where character mods are not installed. When playing a character from a character mod, this mod keeps the current character's mod and prevents content from other character mods from entering the run.

This mod does not affect save files or the compendium.

This mod creates a local configuration file. On Windows 11, the folder is:

```text
C:\Users\username\AppData\Roaming\SlayTheSpire2\steam\steamid\mod_data\CharacterModIsolation
```

Known limitations:

- The mod does not affect Harmony patches that directly modify vanilla code.
- When you choose Random Character, the game first chooses the act for Act 1, then resolves the random character into a concrete character. Therefore, the Act 1 map may come from another character mod. After the game resolves the character, the mod filters cards, relics, potions, events, encounters, Ancients, and acts generated afterward by the actual character. A vanilla-character run isolates all character mods. A mod-character run protects the current character's mod and isolates other character mods.
- Character mod detection can fail or misidentify a mod. Unknown mods are not isolated by default. Switch to manual selection if needed.
- Uninstalling the mod does not automatically delete the configuration file.

## Languages, Environment, and Versions

This mod adds no visible text during gameplay. The RitsuLib settings page supports Chinese and English. In most cases, the default settings are sufficient.

This mod depends on the base mod RitsuLib. It supports both Default 0.111.1 and Public Beta 0.115.0.

## Implementation and Compatibility

This mod reads the run's character and enabled mods. It maps the assembly containing each content type to the corresponding mod. It then calculates the protection set and isolation set for the current run.

Filtering happens when the game reads content pools. Content in the isolation set is removed from the result. Vanilla content and protected content are kept. If a filter throws an exception, the mod returns the unfiltered result. This behavior prevents a single failed query from blocking the run.

This mod does not guarantee compatibility with pirated copies, modified versions, mobile versions, old versions, niche mods, or secondary mods.

## Credits

This mod was made with DeepSeek Harness + DeepSeek V4.1 Flash (1214). Thanks to Saint Liang.

Thanks to the Slay the Spire 2 team for their efforts to make modding easier for players.

Thanks to the RitsuLib developer for the open-source implementation and documentation.

## Open Source and Contact

Open-source repository: [Rim-World/STS2Mod-Character-Mod-Isolation](https://github.com/Rim-World/STS2Mod-Character-Mod-Isolation)

You can leave comments and feedback in the comment section. You can also submit issues and pull requests on GitHub.

The repository provides complete development documentation and development process notes. If this project is no longer maintained, you can continue development directly.

## Repository Structure

- `9.SRC/`: mod source and build project. C# source is in `9.SRC/src/`; the project file is `9.SRC/CharacterModIsolation.csproj`; the manifest is `9.SRC/mod_manifest.json`; localization files are in `9.SRC/localization/`; version-check scripts are in `9.SRC/tools/`.
- `description/`: Chinese and English descriptions for Steam Workshop.
- `10.OUTPUT/`: release archives.
- `8.TEST/`: tests, probes, and verification records.
- `1.PRD/`, `2.PLANS/`, `3.DOCS/`, `4.ADR/`, `5.SDD/`, `6.SPEC/`, `7.ChangeLog/`: requirements, plans, research, decisions, design, specifications, and change records.
- `TMP/`, `TOOLS/`, `pics/`: temporary-file registry, development tools, and images.
- `README.md`, `README.en.md`: Chinese and English project documentation; `LICENSE`: license text.

## Build and Requirements

- Windows.
- .NET SDK 9; the project target framework is `net9.0`.
- Godot 4.5.1, .NET 9, and Harmony runtime environment.
- Installed Slay the Spire 2 game assemblies: `sts2.dll`, `0Harmony.dll`, `Steamworks.NET.dll`, and `GodotSharp.dll`.
- Installed RitsuLib variant package.
- PowerShell for the version-check scripts before and after the build.

Run this command from the repository root:

```powershell
dotnet build 9.SRC/CharacterModIsolation.csproj -c Release
```

The project uses local default paths for the game and RitsuLib. When installing in another location, use `/p:Sts2Dir=...` for the game directory and `/p:RitsuLibDeployRoot=...` for the RitsuLib variant package directory.

Before the build, the project checks the RitsuLib version and manifest version consistency. After the build, it checks the assembly version and file version. By default, the build copies the four mod files to the game's `mods/CharacterModIsolation/` directory. Use `/p:CopyModOnBuild=false` to skip that copy.

## Installation and Usage

This mod depends on the base mod RitsuLib. Install an available RitsuLib first. The minimum version required by this repository's manifest is 0.6.23.

Extract the mod archive from the GitHub Release into the `mods` folder in the Slay the Spire 2 game root directory. The extracted layout must be:

```text
Slay the Spire 2/mods/CharacterModIsolation/
├── CharacterModIsolation.dll
├── CharacterModIsolation.pck
├── mod_image.png
└── mod_manifest.json
```

The localization JSON files are embedded in the assembly. A separate `localization/` directory is not required.

In the game, adjust this mod through the settings page provided by RitsuLib. The default settings are sufficient in most cases.

## License

This project is licensed under [MITNC 1.0](https://github.com/the-shop/mitnc). See [LICENSE](LICENSE) for the full license text.
