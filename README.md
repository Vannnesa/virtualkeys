# VirtualKeysMod for Stardew Valley Android

This mod adds virtual PageUp/PageDown buttons for Stardew Valley Android version.

## Features
- Virtual touch buttons for PageUp/PageDown
- Works even when menu is open
- Fully customizable XY coordinates
- Support for both touch and physical buttons

## Automatic Building

This repository uses GitHub Actions to automatically build the mod. Every time you push changes to the main branch, it will automatically:

1. Build the mod with .NET 7.0
2. Create a ready-to-use mod package
3. Upload the artifact to the Actions tab

## How to Get the Built Mod

### Option 1: GitHub Actions (Recommended)
1. Go to the "Actions" tab in this repository
2. Click on the latest workflow run
3. Download the "VirtualKeysMod" artifact

### Option 2: Build Locally (if you have .NET 7.0 installed)

**Windows:**
```powershell
.\build.ps1
