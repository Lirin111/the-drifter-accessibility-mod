# Installation Guide - The Drifter Accessibility Mod

This guide will walk you through installing the accessibility mod for The Drifter game.

---

## Step 1: Install Prerequisites

### 1.1 Install a Screen Reader (if not already installed)

**Recommended: NVDA (Free and Open Source)**

1. Go to https://www.nvaccess.org/download/
2. Download the latest version
3. Run the installer
4. NVDA will start automatically after installation

**Alternative Screen Readers:**
- JAWS (Commercial): https://www.freedomscientific.com/products/software/jaws/
- Window-Eyes (if already installed)
- System Access
- ZoomText
- Windows Narrator (built-in, but limited support)

### 1.2 Install .NET 6.0 Runtime

1. Go to https://dotnet.microsoft.com/download/dotnet/6.0
2. Download ".NET 6.0 Runtime" (x64)
3. Run the installer

### 1.3 Install MelonLoader

1. **Download MelonLoader**:
   - Go to https://github.com/LavaGang/MelonLoader/releases
   - Download the latest `MelonLoader.Installer.exe`

2. **Run MelonLoader Installer**:
   - Launch `MelonLoader.Installer.exe`
   - Click "Select" and navigate to your The Drifter installation folder
   - Find `TheDrifter.exe` (usually in `C:\Program Files (x86)\Steam\steamapps\common\The Drifter\` or `C:\GOG Games\The Drifter\`)
   - Select `TheDrifter.exe` and click "Open"
   - Click "Install" or "Automated Installation"
   - Wait for installation to complete

3. **Verify Installation**:
   - You should see a `MelonLoader` folder in your game directory
   - There should also be a `Mods` folder

---

## Step 2: Install the Accessibility Mod

### 2.1 Locate Your Game Folder

**For Steam:**
```
C:\Program Files (x86)\Steam\steamapps\common\The Drifter\
```

**For GOG:**
```
C:\GOG Games\The Drifter\
```

**For other installations:**
- Right-click The Drifter in your library
- Select "Properties" or "Manage"
- Click "Browse Local Files" or "Show in Folder"

### 2.2 Install Mod Files

1. **Copy Main DLL**:
   - Take `TheDrifterAccessibility.dll`
   - Copy it to `[Game Folder]\Mods\`
   - If the `Mods` folder doesn't exist, create it

2. **Copy Screen Reader DLLs**:
   - Copy these files to the game root folder (same folder as `TheDrifter.exe`):
     - `Tolk.dll`
     - `nvdaControllerClient32.dll`
     - `nvdaControllerClient64.dll`

### Final Folder Structure

```
The Drifter\
├── TheDrifter.exe
├── Tolk.dll                          ← New
├── nvdaControllerClient32.dll        ← New
├── nvdaControllerClient64.dll        ← New
├── MelonLoader\
│   └── (MelonLoader files)
└── Mods\
    └── TheDrifterAccessibility.dll   ← New
```

---

## Step 3: First Launch

1. **Start Your Screen Reader**:
   - Make sure NVDA (or your screen reader) is running before launching the game

2. **Launch The Drifter**:
   - Start the game normally (via Steam, GOG, or the executable)
   - MelonLoader console window will appear briefly
   - Wait for the game to load

3. **Verify Mod Loading**:
   - Once the main menu loads, you should hear:
     - "The Drifter Accessibility Mod Loaded. Press F1 for help."
   - If you hear this, the mod is working! 🎉

4. **If You Don't Hear Anything**:
   - Check the MelonLoader console for errors
   - Press F2 to toggle accessibility (might be disabled)
   - See Troubleshooting section below

---

## Step 4: Configure and Test

1. **Press F1** to hear the help menu and all keyboard shortcuts

2. **Test Navigation**:
   - Use **Arrow Keys** to navigate the main menu
   - Press **Enter** to select options
   - Each button should be announced as you hover over it

3. **Adjust Settings**:
   - Navigate to **Options → Accessibility** in the game
   - Enable features like "Hotspot Highlighter" for better navigation
   - Adjust volume levels as needed

---

## Troubleshooting

### Issue: No Speech Output

**Solution 1**: Check Screen Reader
- Make sure NVDA or another screen reader is running
- Test that your screen reader works in other applications
- Try pressing F2 to toggle accessibility on/off

**Solution 2**: Check Mod Loading
- Look for the `MelonLoader\Latest.log` file in your game folder
- Open it in Notepad
- Search for "Accessibility" to see if the mod loaded
- Look for any error messages

**Solution 3**: Verify File Locations
- Ensure `TheDrifterAccessibility.dll` is in the `Mods` folder
- Ensure screen reader DLLs are in the game root folder
- File names must match exactly (case-sensitive on some systems)

### Issue: Game Won't Launch

**Solution 1**: Reinstall MelonLoader
- Run the MelonLoader installer again
- Select "Uninstall"
- Then reinstall MelonLoader

**Solution 2**: Check .NET Runtime
- Ensure .NET 6.0 Runtime is installed
- Try installing both x86 and x64 versions

**Solution 3**: Disable Other Mods
- Move other mods out of the `Mods` folder temporarily
- Test if the accessibility mod works alone

### Issue: Mod Loads But Some Features Don't Work

**Solution 1**: Update MelonLoader
- Download the latest version of MelonLoader
- Reinstall it

**Solution 2**: Check Game Version
- Make sure your game is updated to the latest version
- Verify game files in Steam/GOG

**Solution 3**: Report the Issue
- Check the mod's GitHub page for known issues
- Report the problem with your log file

### Issue: Speech is Too Fast/Slow

**Solution**: Adjust Screen Reader Settings
- This is controlled by your screen reader, not the mod
- For NVDA:
  - Press `NVDA + Control + UpArrow` to speed up
  - Press `NVDA + Control + DownArrow` to slow down
- Adjust speech rate in your screen reader settings

### Issue: Too Many Announcements

**Solution**: Use Toggle Keys
- Press **F4** to disable menu announcements
- Press **F5** to disable dialog announcements
- Press **F6** to disable hotspot announcements
- Press **F7** to disable inventory announcements
- Press **F8** to stop current speech

---

## Uninstallation

To remove the accessibility mod:

1. Delete `TheDrifterAccessibility.dll` from the `Mods` folder
2. (Optional) Delete the screen reader DLLs from the game root:
   - `Tolk.dll`
   - `nvdaControllerClient32.dll`
   - `nvdaControllerClient64.dll`
3. (Optional) To remove MelonLoader entirely:
   - Run the MelonLoader installer
   - Select your game
   - Click "Uninstall"

---

## Getting Help

- **GitHub Issues**: [Report bugs and request features]
- **Discord**: [Join the Accessibility Gaming Discord]
- **Email**: accessibility-mods@example.com
- **Reddit**: r/accessiblegaming

---

## Next Steps

Once installed:
1. Read the [README.md](README.md) for full feature list
2. Press F1 in-game to learn all keyboard shortcuts
3. Check out gameplay tips for blind players
4. Provide feedback to help improve the mod!

---

**Happy gaming!** 🎮♿
