# Beyond The Last Goodbye : Team 15

# Members

- Project Manager — Justin Mexil (@justin2flyy)
- Communications Lead — Antonio Johnson (@johnsonantonio2004-creator)
- Git Master — Javin Vezinat (@JavinVez)
- Design Lead — Isaac Moreno (@IsaacMoreno7)
- Quality Assurance Tester — Jacob Wear (@Jacob-Wear)

# About Our Software

Beyond The Last Goodbye is a single-player 2D dungeon crawler built in Godot with C#. Choose one of three classes and fight through four chapters.

## Platforms Tested on

Windows: C# build, asset import. 

macOS: setup instructions are provided below. Godot provides a .NET editor for macOS; 

# Important Links

- [Kanban board](https://trello.com/b/pkMnrOM0/beyond-the-last-goodbye)

## Designs (PNG)

- [Playable classes](Designs/classes.png)
- [Regular enemies](Designs/enemies.png)
- [Chapter bosses](Designs/bosses.png)
- Room layouts: [Level 1](Designs/level-1-rooms.png), [Level 2](Designs/level-2-rooms.png), [Level 3](Designs/level-3-rooms.png), [Level 4](Designs/level-4-rooms.png)

# How to Run Dev and Test Environment

Choose the instructions for your operating system:

- [Windows setup](#dependencies)
- [Mac setup](#mac-setup-not-yet-tested)

The Dependencies and Commands sections immediately below are the **Windows walkthrough**. Mac users should skip to their section instead of entering the PowerShell commands.

## Dependencies

- **Windows x64** for the walkthrough below.
- **Godot 4.7.2 .NET** (the edition with C# support).
- **.NET 8 SDK** (the development kit, not just the runtime).
- **Git for Windows** to download the project.
- An internet connection for the downloads and the first build's NuGet package restore.

The versions above match `BeyondTheGoodbye.csproj`, which uses `Godot.NET.Sdk/4.7.2` and targets `net8.0`. You do not need Visual Studio or Godot export templates to build and play in the editor.

### Downloading Dependencies

1. Open the [Godot 4.7.2 download page](https://godotengine.org/download/archive/4.7.2-stable/). Under Windows, download **.NET / x86_64**. The Standard edition cannot run this project's C# scripts.
2. In File Explorer, right-click the downloaded ZIP and choose **Extract All**. Open the extracted folder. Keep `GodotSharp` and the editor executables together; do not run the editor from inside the ZIP. Keep this folder available for step 4 below.
3. Open the [.NET 8 download page](https://dotnet.microsoft.com/download/dotnet/8.0). Under **Build apps - SDK**, download and run the **Windows x64 installer**. Complete the installation.
4. Download and install [Git for Windows](https://git-scm.com/downloads). Keep the installer option that allows Git to be used from the command line.
5. Close any already-open terminal windows. Open the Windows Start menu, search for **PowerShell**, and open it. Administrator access is not needed for the commands below.
6. Enter each command below separately, pressing **Enter** after each one. Copy only the command text, not the surrounding Markdown fences.

```powershell
git --version
dotnet --list-sdks
```

The first command should print `git version` followed by a version number. The second should list an `8.0.xxx` SDK and its installation folder; the patch number can vary. If a command is not recognized or no 8.0 SDK is listed, finish the corresponding installation and reopen PowerShell before continuing.

## Commands

### 1. Download the completed project

Use the **`final-version` branch** for these instructions. As reviewed on December 3, 2026, it contains the completed four-chapter project. It was merged into `dev` in PR #42, and those two branches have identical files at that point. GitHub's default branch, `main`, still contains only a template README and cannot be used to build the game.

In File Explorer, open a folder where you want to keep the project. Click the address bar, type `powershell`, and press **Enter**. This opens PowerShell in that folder. Run:

```powershell
git clone --branch final-version https://github.com/CSC-3380-Fall-2026/Team-15.git
cd Team-15
git branch --show-current
```

The clone command downloads the files into a new `Team-15` folder. `cd Team-15` moves PowerShell into it. The last command should print `final-version`.

If Git says `Team-15` already exists and is not empty, choose a different parent folder and repeat this step there. Keep any existing work; do not delete it to follow this guide.

### 2. Confirm the folder

Keep using the same PowerShell window. Run:

```powershell
Get-Location
Get-Item .\project.godot, .\BeyondTheGoodbye.csproj, .\Scenes\Main.tscn
```

The location should end in `Team-15`, and all three files should be listed without errors. This is the **project root**: the folder containing `project.godot`. There is no additional game subfolder to enter. Keep this location handy when importing into Godot.

### 3. Build the C# code

From that same `Team-15` folder, run:

```powershell
dotnet build BeyondTheGoodbye.csproj
```

Wait until PowerShell returns to its prompt. The first build downloads packages from NuGet using the included `NuGet.Config`. A successful build prints **Build succeeded.** and **0 Error(s)**. This compiles the game; it does not open a game window. If the build fails, resolve the error before continuing.

### 4. Open the project in Godot

1. In File Explorer, return to the extracted Godot folder from the dependency steps.
2. Double-click `Godot_v4.7.2-stable_mono_win64.exe`. The `mono` name identifies the .NET edition.
3. In Godot's Project Manager, click **Import**. Browse to the `Team-15` folder reported by `Get-Location`, select **project.godot**, and open it. Confirm the import. Open the imported project if the editor does not open automatically.
4. Wait for Godot to finish importing the artwork and audio. The editor's FileSystem panel should show folders such as `Art`, `Audio`, `Scenes`, and `Scripts` under `res://` (`res://` means the project root).

### 5. Play and stop the game

1. With the Godot editor focused, press **F5** (Run Project), or click its Run Project/play button. Use F5 to launch the configured main scene, `Scenes/Main.tscn`.
2. The game should show the **Beyond the Goodbye** title screen with **Begin a new journey**, **Continue your journey**, **Settings**, and **How to play**. Continue is disabled when there is no saved journey.
3. Click **Begin a new journey**, select a class, then click **Carry the lantern**. On the story screen, click **Follow the lantern** to enter the first chapter, **The House of Stillness**. Starting a new journey replaces the single saved journey if one already exists.
4. Click inside the game view so it receives your keyboard and mouse input. Use the controls below.
5. To stop playing from the editor, return focus to the Godot editor and press **F8**, or click its Stop button. Press F5 to run again after making changes.

### 6. Run the automated checks (optional)

These checks exercise the campaign, rooms, classes, skills, bosses, and save/load behavior. They run inside Godot; `dotnet test` is not the test entry point for this project.

Stop any running game first. In PowerShell, make sure you are still in the `Team-15` project root (repeat the folder checks in step 2 if needed), then run:

```powershell
dotnet build BeyondTheGoodbye.csproj
```

Continue only if the build succeeds. Set the Godot path using a file picker so you do not have to type a machine-specific path:

```powershell
Add-Type -AssemblyName System.Windows.Forms
$godotPicker = New-Object System.Windows.Forms.OpenFileDialog
$godotPicker.Title = 'Select the Godot 4.7.2 .NET console executable'
$godotPicker.Filter = 'Godot console executable|Godot_v4.7.2-stable_mono_win64_console.exe'
if ($godotPicker.ShowDialog() -ne 'OK') { throw 'No Godot executable selected. Repeat the file-picker step.' }
$godotExe = $godotPicker.FileName
& $godotExe --version
```

In the file picker, browse to your extracted Godot folder and select `Godot_v4.7.2-stable_mono_win64_console.exe`. The version output should start with `4.7.2.stable.mono`. Then run the following commands **one at a time**:

```powershell
& $godotExe --headless --editor --path . --import
$LASTEXITCODE
& $godotExe --headless --path . -- --test-suite
$LASTEXITCODE
```

Wait for each Godot command to finish before entering the next line. The import command prepares the assets without a window; its exit code should be `0`. Stop if it fails. The test command should print `PASS` lines, finish with `FOUR_LEVEL_TESTS_PASSED` followed by the check count, and return exit code `0`. A failure prints an error and returns a nonzero exit code. The `--` before `--test-suite` is required to pass the test flag to the game. `.` means the current project folder.

Tests use `user://four-level-tests.json`, separate from the normal `user://journey.json` campaign save. Passing these automated checks does not verify visual quality or combat balance; use step 5 for a manual play check.

### Troubleshooting

| What you see | What to check |
| --- | --- |
| `git` or `dotnet` is not recognized | Install the corresponding dependency, then close and reopen PowerShell. |
| `Project file does not exist` | Repeat step 2. Run the build from the folder containing `BeyondTheGoodbye.csproj`. A clone of `main` does not contain the game. |
| NuGet restore or SDK download error | Check your internet access to `api.nuget.org`, confirm the .NET SDK is installed, and retry the build. Keep the included `NuGet.Config`. |
| C# support or .NET assembly errors in Godot | Use Godot **4.7.2 .NET**, keep its `GodotSharp` folder beside the executable, and confirm the C# build succeeds. |
| Missing imported artwork/audio | Open the project in the editor and let importing finish, or run the headless import command in step 6 before testing. |
| An individual room opens instead of the title screen | Stop the game and use **F5 (Run Project)**. F6 runs the currently selected scene. |

## Mac setup (not yet tested)

These instructions match the repository's C# project and the [official Godot 4.7.2 downloads](https://godotengine.org/download/archive/4.7.2-stable/). They have not been executed on a Mac. Use a desktop session with a display to play the game.

### 1. Install the tools for your system

**macOS**

1. Open the Apple menu and select **About This Mac**. If it lists an Apple chip (such as M1 or M2), choose **Arm64** for the .NET SDK. If it lists an Intel processor, choose **x64**.
2. From the [Godot 4.7.2 archive](https://godotengine.org/download/archive/4.7.2-stable/), download **macOS - .NET - Universal**. Extract the download and move the Godot app into Applications. Use the .NET edition, not Standard.
3. From the [.NET 8 download page](https://dotnet.microsoft.com/download/dotnet/8.0), choose the **macOS installer** under **Build apps - SDK**, matching the architecture from step 1. Open the downloaded installer and complete it.
4. Open **Terminal** from Applications → Utilities. Enter `git --version`. If macOS prompts you to install its command line developer tools, complete that installation, reopen Terminal, and run the command again. If Git is still missing, follow the [Git installation options for macOS](https://git-scm.com/downloads/mac).

On your Mac, run these commands separately in Terminal:

```sh
git --version
dotnet --list-sdks
```

Expect a Git version and an SDK entry beginning with `8.0.`. If a command is missing or the SDK is not listed, finish that tool's installation before continuing. These commands use Terminal, not Windows PowerShell.

### 2. Download and check the project

The following commands download a new `Team-15` folder into your home folder. `cd` changes the current folder; `$HOME` refers to your home folder. Run one line at a time and stop if any command fails:

```sh
cd "$HOME"
git clone --branch final-version https://github.com/CSC-3380-Fall-2026/Team-15.git
cd Team-15
git branch --show-current
pwd
ls project.godot BeyondTheGoodbye.csproj Scenes/Main.tscn
```

The branch command should print `final-version`. `pwd` prints the full project folder path; keep it for the import step. `ls` should list all three files without errors. `main` is not the completed game branch as of the review date above.

If your home folder already contains a `Team-15` folder, stop before cloning. In Finder, create a new empty folder with a name of your choice. In Terminal, type `cd ` (including the space), drag that new folder into Terminal to insert its path, then press Enter. Run the commands above starting with `git clone`. Do not delete an existing project to follow this guide.

### 3. Build

While still inside the downloaded `Team-15` folder, run:

```sh
dotnet build BeyondTheGoodbye.csproj
```

Wait for **Build succeeded.** and **0 Error(s)**. The first build needs internet access to restore packages from NuGet. If it fails, stop and resolve the reported error; do not treat a failed build as a successful installation.

### 4. Import and play

1. Open the Godot .NET app from Applications.
2. In Godot's Project Manager, click **Import**, browse to the project folder printed by `pwd`, and select `project.godot`. Confirm the import and open the project.
3. Wait for the artwork and audio imports to finish. Click the editor's **Run Project** play button. Using the button avoids laptop function-key differences.
4. Expect the **Beyond the Goodbye** title screen. Click **Begin a new journey**, choose a class, click **Carry the lantern**, then **Follow the lantern**. A new journey replaces an existing saved journey.
5. Click inside the game view to give it keyboard focus. Use the controls below. To end the session, click the Godot editor's **Stop** button.

The optional PowerShell test commands in the Windows section are Windows-specific. The game's test entry point is still the Godot argument `-- --test-suite`, but no Mac test run is claimed here.

### Controls

- WASD or arrow keys to move, mouse to aim, left click to attack, Space to dodge.
- Q/F/R for skills, E to interact, I for inventory, M for map, Esc to pause.
