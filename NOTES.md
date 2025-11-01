# Dark Ages Resolution Investigation

## What We Discovered:

1. **Window manipulation WORKS** - We can change window size, position, and style
2. **DirectDraw resolution is LOCKED** - Dark Ages renders at 1280×960 internally
3. **Borderless mode SUCCESS** - Window decorations removed, but game still renders at fixed size

## Diagnostic Output:
```
Borderless applied. Style: 0x16CA0000→0x96080000
Target: 1286×989 | Actual: 1286×989
```

## The Problem:
Dark Ages (1999) uses DirectDraw in exclusive mode with a hardcoded resolution:
- Client area: 1280×960 (the actual game rendering)
- Frame: 6×29 (borders and title bar)
- Total window: 1286×989

The game's DirectDraw surface is created at 1280×960 and cannot be changed via window manipulation.

## Solutions to Try:

### 1. Registry Search
Dark Ages may store resolution in:
- `HKEY_CURRENT_USER\Software\KRU\Dark Ages`
- `HKEY_LOCAL_MACHINE\Software\KRU\Dark Ages`
- Config files in game directory

### 2. DirectX Wrappers
- **dgVoodoo2**: Translates DirectDraw → Direct3D 11, allows custom resolutions
- **DxWnd**: Intercepts DirectX calls, can force windowed mode and custom resolutions
- **DXGL**: DirectDraw → OpenGL wrapper

### 3. Launch Parameters
Some old games accept command-line parameters like:
- `-width 2560 -height 1440`
- `-res 2560x1440`
- `-window`

### 4. Community Patches
Search for "Dark Ages widescreen patch" or "Dark Ages resolution mod"

## What DAFrame Can Do:
✅ Find and inspect windows
✅ Change window position and size
✅ Remove window decorations (borderless)
✅ Diagnose window styles and capabilities
❌ Cannot change DirectDraw rendering resolution
❌ Cannot modify game's internal graphics settings

## Recommendation:
Use **dgVoodoo2** with DAFrame:
1. Install dgVoodoo2 in Dark Ages directory
2. Configure dgVoodoo2 for custom resolution
3. Launch Dark Ages (will use dgVoodoo2)
4. Use DAFrame to make it borderless and position it

This combination gives you full control over both the window AND the rendering.
