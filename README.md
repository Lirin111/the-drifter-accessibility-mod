# The Drifter Accessibility Mod

**Version 1.0.0**

A comprehensive accessibility modification for **The Drifter** point-and-click adventure game, designed specifically for blind and visually impaired players. This mod provides full Text-To-Speech (TTS) support for all game elements, enhanced keyboard navigation, and audio cues.

---

## Features

### 🔊 Complete Text-To-Speech Support

- **All Menus**: Main menu, pause menu, options, save/load screens
- **Character Dialog**: Full narration of all character conversations
- **Interactive Objects**: Hotspots, items, and NPCs are announced on hover
- **Inventory System**: Item names and descriptions with audio feedback
- **Dialog Choices**: Conversation options are read aloud
- **UI Elements**: Buttons, labels, sliders, and text fields
- **Game Notifications**: Achievements, chapter transitions, and status messages

### 🎮 Enhanced Navigation

- **Keyboard Shortcuts**: Extensive hotkey system (F1-F10) for accessibility features
- **Focus Announcement**: Know what UI element is currently selected
- **Menu Navigation**: Arrow keys to navigate all menus and options
- **Context Awareness**: Different announcement styles for different game contexts

### 🔧 Screen Reader Support

- **TOLK Library**: Supports multiple screen readers (JAWS, NVDA, Window-Eyes, SuperNova, System Access, ZoomText)
- **NVDA Direct Support**: Fallback direct communication with NVDA
- **SAPI Support**: Works with Windows built-in speech
- **Auto-Detection**: Automatically detects and uses available screen reader

---

## Installation

### Prerequisites

1. **The Drifter** game (Steam or GOG version)
2. **MelonLoader** v0.6.0 or higher ([Download](https://melonwiki.xyz/#/))
3. A screen reader installed (NVDA recommended - [Download](https://www.nvaccess.org/download/))

### Installation Steps

1. **Install MelonLoader**:
   - Download MelonLoader for Unity games
   - Run the installer and point it to `TheDrifter.exe`
   - MelonLoader will create necessary folders

2. **Install the Accessibility Mod**:
   - Copy `TheDrifterAccessibility.dll` to `[Game Folder]/Mods/`
   - Ensure `Tolk.dll`, `nvdaControllerClient32.dll`, and `nvdaControllerClient64.dll` are in the game root folder

3. **Launch the Game**:
   - Start The Drifter
   - MelonLoader will load the accessibility mod
   - You should hear "The Drifter Accessibility Mod Loaded. Press F1 for help."

---

## Usage

### Keyboard Shortcuts

| Key | Function |
|-----|----------|
| **F1** | Show help and list all keyboard shortcuts |
| **F2** | Toggle accessibility features on/off |
| **F3** | Repeat last spoken text |
| **F4** | Toggle menu announcements |
| **F5** | Toggle dialog announcements |
| **F6** | Toggle hotspot announcements |
| **F7** | Toggle inventory announcements |
| **F8** | Stop current speech immediately |
| **F9** | Announce current location/scene |
| **F10** | Announce currently focused element |
| **Arrow Keys** | Navigate menus and dialog options |
| **Enter/Space** | Activate focused element |
| **Escape** | Cancel or go back |
| **Tab** | Cycle through interactive elements |
| **H** | Highlight all hotspots in current scene |

### Navigation Tips

1. **Menus**: Use Up/Down arrows to navigate menu items, Enter to select
2. **Dialog Choices**: Arrow keys to cycle through conversation options
3. **Inventory**: Use Left/Right arrows to browse inventory items
4. **Hotspots**: Move mouse or use Tab to cycle through interactive objects
5. **Volume Sliders**: Left/Right arrows to adjust, each step is announced

### Game-Specific Features

- **Character Speech**: Automatically announces who is speaking and what they say
- **Interactive Objects**: Hover over objects to hear their descriptions
- **Inventory Pickup**: Announces when items are added or removed
- **Scene Changes**: Announces when you move to a new location
- **Quest Updates**: Important notifications are read aloud

---

## Troubleshooting

### No Speech Output

1. **Check Screen Reader**: Ensure NVDA or another screen reader is running
2. **Check Mod Loading**: Look in `MelonLoader/Latest.log` for initialization messages
3. **Press F2**: Make sure accessibility isn't disabled (press F2 to toggle)
4. **Check DLLs**: Verify `Tolk.dll` and NVDA DLLs are in the game folder

### Speech is Interrupted

- Press **F3** to repeat the last spoken text
- Press **F8** to stop current speech
- Adjust speech rate in your screen reader settings

### Mod Not Loading

1. Verify MelonLoader is installed correctly
2. Check `MelonLoader/Latest.log` for error messages
3. Ensure the mod DLL is in the `Mods` folder
4. Make sure you have .NET 6.0 Runtime installed

### Game Crashes

- Update MelonLoader to the latest version
- Check for conflicts with other mods
- Report the issue with log files from `MelonLoader/Latest.log`

---

## Accessibility Settings

The mod respects The Drifter's built-in accessibility settings:

- **Hotspot Highlighter**: Shows interactive objects (helpful when combined with TTS)
- **HD Dialogue Font**: Larger text (useful for partially sighted players)
- **Dialog Volume**: Adjust voice-over volume
- **Notifications**: Controls topic notification announcements

Access these in: **Main Menu → Options → Accessibility**

---

## Technical Details

### Architecture

- **MelonLoader**: Mod loader for Unity games
- **Harmony**: Runtime code patching for hooking into game systems
- **TOLK**: Screen reader abstraction library
- **NVDA Controller**: Direct NVDA communication

### Patched Systems

The mod intercepts and enhances these game systems:

- `QuestText` - Core text rendering
- `GuiSpeechBoxComponent` - Character dialog
- `DialogTree` / `DialogOption` - Conversation system
- `Button` / `Label` / `Slider` - UI components
- `Hotspot` / `Character` / `Prop` - Interactive objects
- `Inventory` - Item management
- All menu systems (Main, Pause, Options, etc.)

### Performance

- **Minimal Impact**: Hooks are lightweight and don't affect game performance
- **Async Processing**: Speech processing doesn't block game execution
- **Smart Filtering**: Avoids repeating the same text unnecessarily

---

## Known Limitations

1. **Mini-games**: Some mini-games may have limited accessibility
2. **Visual Puzzles**: Puzzles requiring visual observation need descriptive solutions
3. **Mouse-Only Actions**: Some actions may require mouse input (keyboard alternatives being developed)
4. **Typing Speed**: Very fast dialog may be difficult to follow (use F3 to repeat)

---

## Future Improvements

- [ ] Audio cues for gameplay events
- [ ] Spatial audio for object locations
- [ ] Enhanced puzzle descriptions
- [ ] Customizable speech rate
- [ ] Configuration file for settings
- [ ] Gameplay hints for blind players
- [ ] Controller navigation support

---

## Credits

**Developed by**: Accessibility Modding Community

**Libraries Used**:
- **TOLK** by Davy Kager - Screen reader abstraction
- **NVDA Controller Client** by NV Access
- **MelonLoader** by LavaGang
- **Harmony** by Andreas Pardeike

**Special Thanks**:
- Powerhoof (The Drifter developers)
- NVDA community
- Blind gaming community for testing and feedback

---

## Support & Feedback

- **Issues**: Report bugs via GitHub Issues
- **Discord**: Join the Accessibility Gaming Discord
- **Email**: accessibility-mods@example.com

---

## License

This mod is released under the **MIT License**.

```
MIT License

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND.
```

---

## Version History

### v1.0.0 (Initial Release)
- Full TTS support for menus and dialogs
- Character speech announcements
- Hotspot and inventory TTS
- Keyboard navigation enhancements
- TOLK and NVDA screen reader support
- F1-F10 accessibility hotkeys

---

**Enjoy playing The Drifter with full accessibility!** 🎮♿
