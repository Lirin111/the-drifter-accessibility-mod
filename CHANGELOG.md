# Changelog - The Drifter Accessibility Mod

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

---

## [1.0.0] - 2025-01-XX (Initial Release)

### Added

#### Core Accessibility Features
- **Text-to-Speech System**: Complete TTS integration using TOLK library
- **Screen Reader Support**: Compatible with JAWS, NVDA, Window-Eyes, SuperNova, System Access, ZoomText, and SAPI
- **Auto-Detection**: Automatically detects and uses available screen readers
- **Fallback Support**: Direct NVDA communication when TOLK is unavailable

#### Text-to-Speech Coverage
- **Main Menu**: All buttons and options announced
- **Pause Menu**: Complete navigation support
- **Options Menu**: All settings announced with current values
- **Accessibility Menu**: Settings changes announced in real-time
- **Save/Load Menu**: Save slot navigation with announcements
- **Dialog System**: Full character speech with character names
- **Dialog Choices**: Conversation options read with position (e.g., "1 of 3")
- **Hotspots**: Interactive objects announced on hover
- **Characters**: NPC names and descriptions announced
- **Props**: Scenery descriptions announced
- **Inventory**: Item names and descriptions with pickup/remove notifications
- **UI Labels**: Important notifications and status messages
- **UI Buttons**: All clickable buttons with enabled/disabled state
- **UI Sliders**: Volume controls with percentage announcements
- **Text Fields**: Input fields with current text

#### Keyboard Navigation
- **F1**: Show comprehensive help message with all shortcuts
- **F2**: Toggle entire accessibility system on/off
- **F3**: Repeat last spoken text
- **F4**: Toggle menu announcements
- **F5**: Toggle dialog announcements
- **F6**: Toggle hotspot announcements
- **F7**: Toggle inventory announcements
- **F8**: Stop current speech immediately
- **F9**: Announce current location/scene name
- **F10**: Announce currently focused UI element
- **Arrow Keys**: Navigate all menus and options
- **Enter/Space**: Activate focused elements
- **Escape**: Cancel/back with audio confirmation
- **Tab**: Cycle through interactive elements (planned)
- **H**: Highlight hotspots (uses existing game feature)

#### Game System Integration
- **Character Dialog**: Patches GuiSpeechBoxComponent for speech announcements
- **Dialog Trees**: Patches DialogTree and DialogOption for conversation navigation
- **Hotspot System**: Patches Hotspot, Character, and Prop for object interaction
- **Inventory System**: Patches Inventory and inventory GUI components
- **Menu Systems**: Patches all GUI menus (Main, Pause, Options, etc.)
- **UI Components**: Patches Button, Label, Slider, TextField for TTS
- **Text Rendering**: Patches QuestText for core text display
- **Scene Loading**: Announces scene changes
- **Preferences**: Saves and loads accessibility settings

#### Technical Implementation
- **MelonLoader Integration**: Full mod loader support
- **Harmony Patching**: 20+ patch classes for comprehensive coverage
- **Clean Architecture**: Modular design with separate concerns
- **Error Handling**: Robust exception handling with logging
- **Performance**: Minimal impact on game performance
- **Smart Filtering**: Avoids repeating identical text
- **Context Awareness**: Different announcement styles for different situations

#### Documentation
- **README.md**: Comprehensive feature documentation
- **INSTALLATION.md**: Step-by-step installation guide
- **CHANGELOG.md**: Version history tracking
- **Inline Documentation**: Extensive code comments and XML docs

#### Build System
- **MSBuild Project**: Standard .NET 6.0 project structure
- **Build Script**: Automated build and deployment batch script
- **Assembly Info**: Proper versioning and metadata

### Known Limitations
- Some mini-games may have limited accessibility
- Visual puzzles require descriptive workarounds
- Certain actions may require mouse input
- Very fast dialog may be challenging to follow (use F3 to repeat)

### Dependencies
- .NET 6.0 Runtime
- MelonLoader v0.6.0+
- Harmony library (included with MelonLoader)
- Tolk.dll (included)
- nvdaControllerClient32.dll and nvdaControllerClient64.dll (included)
- Unity Engine (game dependency)
- The Drifter game

### Technical Details
- **Target Framework**: .NET 6.0
- **Game Framework**: PowerTools.Quest (Unity-based point-and-click framework)
- **Mod Loader**: MelonLoader
- **Patching Library**: Harmony 2.x
- **Screen Reader Interface**: TOLK + NVDA Controller Client
- **Language**: C# 11.0

---

## [Unreleased]

### Planned Features
- [ ] Audio cues for gameplay events (footsteps, object pickup, etc.)
- [ ] Spatial audio hints for object locations
- [ ] Enhanced puzzle descriptions and hints
- [ ] Configurable speech rate within mod
- [ ] Configuration file (INI or JSON) for user preferences
- [ ] Gameplay walkthrough tips for blind players
- [ ] Controller navigation improvements
- [ ] Object relative positioning (e.g., "door to the left")
- [ ] Room description on entry
- [ ] Auto-navigate to nearest hotspot feature
- [ ] Waypoint system for complex navigation
- [ ] Tutorial mode for first-time blind players
- [ ] Achievement announcements
- [ ] Chapter transition narration
- [ ] Combat/action sequence audio cues
- [ ] Puzzle solution hints system
- [ ] Customizable announcement verbosity levels
- [ ] Multi-language support
- [ ] macOS screen reader support (VoiceOver)
- [ ] Linux screen reader support (Orca)

### Future Improvements
- [ ] Performance optimization for low-end systems
- [ ] Reduced memory footprint
- [ ] Caching system for frequently announced text
- [ ] Smarter context detection for announcement filtering
- [ ] Integration with game's existing accessibility settings
- [ ] Automatic game version detection and compatibility warnings
- [ ] In-game accessibility settings menu
- [ ] Save per-character accessibility preferences
- [ ] Export/import accessibility settings
- [ ] Community-contributed audio descriptions
- [ ] Modding API for custom TTS extensions

### Bug Fixes
- None yet (initial release)

---

## Version Numbering

This project follows [Semantic Versioning](https://semver.org/):

- **MAJOR** version for incompatible API changes or game updates
- **MINOR** version for new functionality in a backward compatible manner
- **PATCH** version for backward compatible bug fixes

---

## Contributing

Contributions are welcome! If you'd like to contribute:

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

Please ensure:
- Code follows C# conventions
- All public methods have XML documentation
- Changes are tested with a screen reader
- Changelog is updated

---

## Support

For bug reports, feature requests, or questions:
- **GitHub Issues**: [Create an issue]
- **Discord**: [Accessibility Gaming Community]
- **Email**: accessibility-mods@example.com

---

**Thank you for using The Drifter Accessibility Mod!**
