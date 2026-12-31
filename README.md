# Fourier Sudoku

A puzzle game made with Unity. Fill the grid with two colours so that every row
and column repeats with the period shown beside it. Grids are 4x4, 6x6 or 8x8,
in three difficulties, with a daily puzzle and a tutorial. All artwork and animations are hand-drawn with [Aseprite](https://github.com/aseprite/aseprite), without using gen-AI. Aseprite project files are included.

## Running the game

Open this folder in Unity **2022.3.32f1** and play `Assets/Scenes/Main Menu Scene.unity`.

## Layout

- `Assets/`: `Scenes`, `Scripts`, `Prefabs`, `Sprites`, `Fonts` and `Puzzles`, plus TextMesh Pro
- `ArtSource/`: Aseprite sources for the sprites
- `Packages/`, `ProjectSettings/`: Unity configuration
- `puzzle_generator/`: Python script that creates the puzzle files
