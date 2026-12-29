# GameSlider

**December 12, 2015 · C# · Windows Forms · System.Drawing**  
Restored in December 2026 with .NET 11.

I wanted to understand how a game draws a world from a grid. I started with 240 cells, two tile types and a character at a fixed position. Each tile measured 40 pixels, so the entire scene fit in an 800 × 480 drawing area before scaling.

![GameSlider showing a small yellow robot on a single row of ground tiles against a blue sky](docs/screenshots/gameslider.png)

**Left / Right** moves the robot one tile. **R** resets the scene.

## What I built in 2015

The original program separated the map, drawing code and window into different files. A background thread drew bitmaps and counted frames per second. The map marked the bottom row as dirt and the rest as air, but the renderer drew dirt in every cell.

That mismatch is the most interesting part of the restoration. The map already knew where the ground belonged. The drawing loop needed to read it.

## How a frame works now

| Step | Source | What it does |
| --- | --- | --- |
| 1 | [level.cs](WindowsFormsApplication14/level.cs) | Fills a 20 × 12 grid with 220 air cells and 20 ground cells. |
| 2 | [Game.cs](WindowsFormsApplication14/Game.cs) | Keeps the player inside the grid and checks the destination tile. |
| 3 | [GameWin.cs](WindowsFormsApplication14/GameWin.cs) | Handles the arrow keys and asks Windows to repaint after movement. |
| 4 | [GEngine.cs](WindowsFormsApplication14/GEngine.cs) | Draws the sky, ground tiles and character at the current window scale. |

## What changed in 2026

I kept the grid and fixed-size window. I replaced the continuous render thread with a double-buffered panel, added horizontal movement and reset, and drew a small robot and ground tiles in code. The original third-party textures are excluded.

This is a rendering prototype. It has no scoring, enemies or jumping. The date above comes from the original source timestamps. The screenshot shows the restored version.

## Run locally

On Windows with the .NET 11 SDK, run this from the repository root.

```cmd
dotnet run --project WindowsFormsApplication14/CSharp_Game_01.csproj -c Release
```

### Check the renderer

```cmd
dotnet build WindowsFormsApplication14.sln -c Release
dotnet WindowsFormsApplication14\bin\Release\net11.0-windows\CSharp_Game_01.dll --self-test
```

The [self-test](WindowsFormsApplication14/GameChecks.cs) checks the ground row, both screen edges and reset. It draws two frames in memory to verify that the robot moves and leaves the sky clear behind it.


## SDL window exercises

Open WindowsFormsApplication14.sln and select a startup project. LegacySdlWindow preserves the December 2015 SDL2 source. It waits for console input after creating a window. ConsoleStartup.cpp bridges the older SDL entry point to modern MSVC. MouseInputDemo is the SDL3 adaptation with a working event loop and mouse coordinate logging.

Run Build-All.cmd with .NET 11 SDK, Visual Studio MSBuild, the MSVC v142 x86 toolset and a Windows SDK. PracticeProjects.slnf opens only the two C++ projects. Both build for Win32. The required SDL2, SDL3 and GLEW files and license notices are under third_party. The SDL DLLs copy to each output directory during the build.

SourceDates.csv maps the copied files to their original paths and UTC timestamps. The Content column identifies adaptations. Git does not store Windows file dates. Run Restore-SourceDates.ps1 after checkout to apply the recorded dates to the copies.

## Learning archive

Select the project as the startup project. It targets .NET Framework 4.5 and uses Windows Forms.

### [Keyboard motion](Learning/KeyboardMotion)

Connected the original input and settings classes to the drawing area. Arrow keys move the dot in 16-pixel steps within the panel.

![Starting position](docs/learning/KeyboardMotion0.png)

![Ten steps right](docs/learning/KeyboardMotion1.png)

![Ten steps down](docs/learning/KeyboardMotion2.png)

[Original file dates and adaptation notes](Learning/SourceDates.csv)
