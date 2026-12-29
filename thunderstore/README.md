# hash - A Terminal for Schedule I

> 🛟 **Need help or found a bug?** Get support at [support.doodesch.de/hash](https://support.doodesch.de/hash).

> ⚠️ **A required mod is missing on Thunderstore?** Thunderstore sometimes takes one of my library mods off its listing, and then r2modman and Gale can't install it. Get it from Nexus Mods or GitHub instead and put the DLL into the `Mods` folder of your profile. Stuck? Ask in the [Discord](https://mods.doodesch.de).
>
> - **Sideload:** [Nexus Mods](https://www.nexusmods.com/schedule1/mods/2360) · [GitHub](https://github.com/DooDesch-Mods/ScheduleOne-Sideload/releases/latest)

> 🕕 **Updates on Thunderstore:** To avoid flooding Thunderstore with small releases, I upload there at most once a day, so it can be a bit behind. If you want the newest version right away, get it from [Nexus Mods](https://www.nexusmods.com/schedule1/mods/2408) or [GitHub](https://github.com/DooDesch-Mods/ScheduleOne-Hash/releases/latest).

> **Press the console key and get a terminal.** It completes commands and their arguments, it shows what a
> command printed, remembers what you typed last session, and turns `# give me five OG Kush seeds` into a real
> command locally with Cactus Needle. The vanilla console is one input field with no output, no help and no memory.

![Version](https://img.shields.io/badge/version-1.3.3-blue)
![Game](https://img.shields.io/badge/game-Schedule%20I-purple)
![MelonLoader](https://img.shields.io/badge/MelonLoader-0.7.3+-green)
![Sideload](https://img.shields.io/badge/Sideload-required-orange)
[![Discord](https://mods.doodesch.de/img/badge.svg)](https://mods.doodesch.de) [![Polyfill](https://polyfill.doomods.com/badge/hash.svg)](https://polyfill.doomods.com/mod/hash)

[![MLVScan Hash.dll](https://mlvscan.com/attestations/att_7jVgIlxN_YxWfKedT1gdtnvZ/badge.svg)](https://mlvscan.com/attestations/att_7jVgIlxN_YxWfKedT1gdtnvZ)

**[Source](https://github.com/DooDesch-Mods/ScheduleOne-Hash)** · **[Sideload](https://github.com/DooDesch-Mods/ScheduleOne-Sideload)** · **[Support](https://support.doodesch.de/hash)**

<img src="https://raw.githubusercontent.com/DooDesch-Mods/ScheduleOne-Hash/main/.github/media/dan.gif" alt="Dan waiting on the pier at sunset" width="360">

## What you get

- **Tab completes.** Command words, item ids, npc ids, properties, vehicles, quests, weather, keys. `give ogk`
  finds OG Kush; `teleport bar` finds the barn.
- **The arguments are written down.** The line above the prompt shows the shape of the command you are typing
  and highlights the argument you are on, so `setrelationship` stops being guesswork.
- **You can see what happened.** Vanilla runs `give bananas 1` and shows you nothing, with the reason sitting in
  a log file behind the game. hash prints the answer.
- **Speak in commands.** Start a line with `# ` and describe what you want. High-confidence translations run;
  uncertain ones are shown first and need a bare `#` to confirm. Needle runs offline, without an account or API key.
- **`#` is whatever you are looking at**, so you never look an id up. `setrelationship # 5` maxes out the
  person in front of you, `give #hand 5` is five more of what you are holding, `setowned #home` buys the place
  you are standing in. Also `#car`, `#near`, `#it` and `#last`.
- **It remembers.** History across sessions, aliases you name yourself, and `logs` to watch the game talk.

Everything is a command: `help` lists them, `help <topic>` narrows, `help <command>` explains one.

## Requirements

MelonLoader 0.7.3+ and [Sideload](https://thunderstore.io/c/schedule-i/p/DooDesch/Sideload/) 1.37.0+. Keep the bundled
`Hash.Needle.bin` beside `Hash.dll`; both are installed by the package. The console
has to be switched on in the game's own settings (Settings > Gameplay), and it is host only - that is the game's
rule, not this mod's. hash says so instead of ignoring you.

## For mod authors

If your mod answers the console with a Harmony prefix, its words are invisible to every list and autocomplete in
the game. Compile in `Hash.Api/HashCommands.cs` and declare them:

```csharp
using Hash.Api;

HashCommands.Add("snitch", "profiler: start, stop, top, report", "snitch start");
```

One file, no references, no hard dependency, and it puts the word in the game's own command list - so every tool
sees it, not only hash.

## Community

[![DooDesch Mods on Discord](https://mods.doodesch.de/img/card.svg)](https://mods.doodesch.de)

Join the DooDesch Mods Discord: update pings, polls on what comes next, and playtests of new mods.

This mod is written with help from generative AI tools (Anthropic Claude, OpenAI Codex).

If you have fun with it, a like on the [Thunderstore page](https://thunderstore.io/c/schedule-i/p/DooDesch/Hash/) really helps other people find it (thumbs up next to Download, you need to be logged in) - ty either way, and lemme know if anything breaks or you've got ideas

The hash service runs on a server I pay for. Tips: [ko-fi.com/doodesch](https://ko-fi.com/doodesch)
