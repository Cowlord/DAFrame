# 🪟 DAFrame

**DAFrame** is a lightweight AvaloniaUI .NET application designed to inspect and manipulate the window state of the 1999 MMORPG *Dark Ages* by KRU Interactive. With a symbolic cow-themed overlay, it helps test resolution constraints, DPI scaling, and fullscreen behavior in legacy GDI-based applications.

---

## 🐮 Project Identity

- **Name:** DAFrame
- **Framework:** AvaloniaUI (.NET 8.0)
- **Theme:** Cow + Frame + DPI Inspector
- **Target App:** `Darkages.exe`
- **Executable Path:** `C:\Program Files (x86)\KRU\Dark Ages\Darkages.exe`
- **Window Class:** `Darkages`
- **Window Title:** `Darkages`

---

## 🚀 Features

- 🔍 Detect window position, size, and state
- 📐 Resize and reposition the game window
- 🧭 Toggle between Normal, Minimized, and Maximized states
- 🪟 Cross-platform UI with AvaloniaUI (primarily for Windows)
- ⚡ **Borderless Mode** - Force remove window decorations (Nuclear Option)
- 🔧 **Aggressive Multi-Method Resize** - Tries 6+ different Windows APIs
- 📊 **Window Style Inspector** - Shows detailed window flags and properties
-  Useful for testing wrappers like DxWnd, dgVoodoo2, or WineD3D

---

## ⚠️ Dark Ages Specific Limitations

**DAFrame successfully manipulates Dark Ages windows BUT:**

- ✅ Window position, size, and style changes **WORK**
- ✅ Borderless mode (removing title bar) **WORKS**
- ❌ Game's internal **DirectDraw rendering** is locked at **1280×960**
- ❌ Window changes don't affect the game's render resolution

**Why?** Dark Ages (1999) uses DirectDraw in exclusive mode with hardcoded resolution. The window is just a "frame" for the fixed-size DirectDraw surface.

**Solution:** Use **dgVoodoo2** or **DxWnd** to intercept DirectX calls and force custom resolutions. See `NOTES.md` for detailed instructions.

---

## 🛠️ Requirements

- .NET 8.0 SDK or later
- Windows 10/11 (for P/Invoke functionality)
- Visual Studio 2022 or VS Code (recommended for building)

---

## 📦 Installation

1. Clone or download this repository
2. Open `DAFrame.sln` in Visual Studio or run `dotnet restore` in the terminal
3. Build and run the project with `dotnet run` or F5 in Visual Studio

---

## 🧑‍💻 Usage

1. Launch DAFrame
2. The **window title** is pre-filled with `Darkages`
3. Click `🔍 Check` to view current position and size
4. Modify width/height/position fields as needed
5. Click `📏 Resize Window` to apply changes
6. Use state buttons (Normal/Minimize/Maximize) to test fullscreen or minimized behavior

---

## 🏗️ Project Structure

```plaintext
DAFrame/
├── Assets/
│   └── AppIcon.ico          # Cow-themed application icon
├── Services/
│   └── WindowsApiService.cs # Windows API P/Invoke wrapper
├── ViewModels/
│   └── MainWindowViewModel.cs # MVVM ViewModel with window manipulation logic
├── Views/
│   └── MainWindow.axaml     # Main UI layout
├── App.axaml                # Application entry point
├── Program.cs               # .NET application startup
└── DAFrame.csproj           # Project configuration

```

---

## 🧱 Core APIs Used

| API            | Purpose                        |
|----------------|--------------------------------|
| `FindWindow`   | Locate window by title         |
| `GetWindowRect`| Retrieve position and size     |
| `MoveWindow`   | Resize and reposition window   |
| `ShowWindow`   | Change window state            |
| `IsWindow`     | Validate window handle         |

---

## 🧠 Symbolic Overlay Concepts

- 🐄 **Cow Head** → Legacy renderer detection
- 🪟 **Window Frame** → GDI/GDI+ boundary mapping
- 📐 **DPI Grid** → Resolution scaling matrix
- ↔️ **Arrows** → Manipulation toggles

---

## 🎨 Technology Stack

- **UI Framework:** AvaloniaUI 11.3.6
- **MVVM:** CommunityToolkit.Mvvm 8.2.1
- **Platform:** .NET 8.0
- **Interop:** Windows P/Invoke (user32.dll)

---

## 📜 License

MIT License — free to use, remix, and integrate into your symbolic tooling suite.
