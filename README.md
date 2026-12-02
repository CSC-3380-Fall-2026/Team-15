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

Windows (C# build verified).

# Important Links

- [Kanban board](https://trello.com/b/pkMnrOM0/beyond-the-last-goodbye)
- [Class ability designs](class_ability_sheets.pdf)
- Code standards: [EditorConfig](.editorconfig)

## Designs (PNG)

- [Playable classes](Designs/classes.png)
- [Regular enemies](Designs/enemies.png)
- [Chapter bosses](Designs/bosses.png)
- Room layouts: [Level 1](Designs/level-1-rooms.png), [Level 2](Designs/level-2-rooms.png), [Level 3](Designs/level-3-rooms.png), [Level 4](Designs/level-4-rooms.png)

# How to Run Dev and Test Environment

## Dependencies

- Godot 4.7.2 .NET
- .NET 8 SDK
- Git

### Downloading Dependencies

1. Download [Godot 4.7.2 .NET](https://godotengine.org/download/archive/4.7.2-stable/) for Windows. Extract the full package and keep the GodotSharp folder beside the editor.
2. Install the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) and [Git](https://git-scm.com/downloads).

## Commands

    git clone --branch main https://github.com/CSC-3380-Fall-2026/Team-15.git
    cd Team-15
    dotnet build BeyondTheGoodbye.csproj

In Godot .NET, choose **Import**, select **project.godot** in the cloned folder, and press **F5** once the project opens.

### Controls

- WASD or arrow keys to move, mouse to aim, left click to attack, Space to dodge.
- Q/F/R for skills, E to interact, I for inventory, M for map, Esc to pause.
