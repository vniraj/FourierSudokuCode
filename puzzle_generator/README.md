# Puzzle generator

Creates the puzzle files the game loads.

```sh
pip install -r requirements.txt
python generate_puzzles.py --size 6 --difficulty medium --count 100 --jobs 4
```

This writes `puzzles_medium_6.json`. To use it, replace the file of the same
name in `../Assets/Puzzles/`. Run with `--help` for all options.

## How it works

1. Fill a grid at random and record the period of each row and column.
   For 8x8, only grids with enough short periods are kept.
2. Blank cells while the puzzle still has exactly one solution:
   - **easy**: each blank follows directly from its row and column
   - **medium**: blanks may need looking a few steps ahead (`--depth`)
   - **hard**: searches for as many blanks as possible

Easy puzzles, and all 4x4 puzzles, are fast. 6x6 hard takes a few seconds per
puzzle. 8x8 medium and hard can take a minute or more each, so use `--jobs`,
or a lower `--depth` for medium.

## File format

`xs` and `ys` are the column and row of each given cell and `values` its colour
(0 or 1). `horizones` and `vertzones` are the row and column periods. The game
draws the grid transposed, so rows here appear as columns on screen.

## The puzzles in `Assets/Puzzles/`

These came from an earlier notebook, so rerunning this script will not recreate
them exactly. The 8x8 medium and hard sets were made with a look-ahead of 0,
which makes them easier than what this script produces by default.

## Tests

```sh
python -m unittest
```
