# The Drifter – Accessibility Mod v1.0.0

**Developer:** Lirin's Workspace  
**Screen reader:** NVDA (direct API — no Tolk initialisation issues)  
**Engine:** MelonLoader for Unity

---

## What this mod does

Provides full Text-To-Speech accessibility for **The Drifter** (Powerhoof), a point-and-click adventure game, so it can be played by blind and visually impaired players.

**Announced via NVDA:**
- All menus (main menu, pause, options, save/load)
- Character dialogue and narration (with speaker name)
- Hotspots, props and characters on controller hover
- Inventory items when cycling with bumpers or the inventory wheel
- Item-combining wheel (right stick cycling without queueing)
- Chapter title cards ("Chapter 1: Welcoming Party", etc.)
- Travel map locations
- Dialog / topic choices
- Achievements, UI notifications

---

## Requirements

- **The Drifter** (Steam) – tested on the current Steam release
- **NVDA** screen reader running before you start the game ([download](https://www.nvaccess.org/download/))
- Windows 10 / 11 (64-bit)

---

## Installation

> **Everything MelonLoader needs is already included in this package.**  
> You do **not** need to install MelonLoader separately.

1. Locate your game folder.  
   Default Steam path: `C:\Program Files (x86)\Steam\steamapps\common\The Drifter\`

2. **Extract the contents of this ZIP directly into the game folder.**  
   All files and folders in the ZIP map to the game root — just drag them in and confirm any merge prompts.

3. Start NVDA (if not already running).

4. Launch **The Drifter** normally (Steam or the `.exe` directly).

5. You will hear: *"The Drifter Accessibility Mod Loaded."* — the mod is active.

That's it.

---

## Troubleshooting

| Symptom | Fix |
|---|---|
| No speech at all | Make sure NVDA is running **before** starting the game |
| Game crashes on startup | Check that `version.dll` (MelonLoader) is in the game root, not the Mods folder |
| Speech queues instead of interrupting | Ensure you are using this full package — older DLL builds had this issue |
| "Mod not loaded" in MelonLoader log | Confirm `TheDrifterAccessibility.dll` is inside the `Mods\` folder |

MelonLoader logs are written to `MelonLoader\Latest.log` in the game folder — check there if anything goes wrong.

---

## Credits

- **Mod developer:** Lirin's Workspace  
- **Game:** The Drifter by Powerhoof  
- **MelonLoader:** https://melonwiki.xyz  
- **NVDA Controller Client:** NV Access
