"""Generate Fourier Sudoku puzzles as JSON the Unity game can load.

A random filled grid fixes the period of every row and column. Cells are then
blanked for as long as the puzzle still has exactly one solution; the
difficulty decides which cells may be blanked.

    python generate_puzzles.py --size 6 --difficulty medium --count 100
"""
import argparse
import json
import sys
from functools import lru_cache, partial
from multiprocessing import Pool
from pathlib import Path

import numpy as np

BLANK = -1
SIZES = (4, 6, 8)
DIFFICULTIES = ("easy", "medium", "hard")

# How many steps ahead a medium puzzle may require the player to look.
MEDIUM_DEPTH = {4: 1, 6: 2, 8: 3}

# Random 8x8 grids mostly have long, dull periods, so only keep grids where at
# least `minimum` rows and columns have one of `periods`.
SOURCE_RULES = {
    ("easy", 8): ((1, 2), 3),
    ("medium", 8): ((2, 3), 5),
    ("hard", 8): ((3, 4), 7),
}


# --- Rules of the game ------------------------------------------------------

@lru_cache(maxsize=None)
def period(line):
    """Smallest p such that known cells p apart always match."""
    n = len(line)
    for p in range(1, n):
        if all(len(set(line[i::p]) - {BLANK}) <= 1 for i in range(p)):
            return p
    return n


@lru_cache(maxsize=None)
def line_ok(line, target):
    """A full line must have the target period; a partial one must not exceed it."""
    return period(line) <= target if BLANK in line else period(line) == target


def moves(grid, rows, cols, y, x):
    """Values cell (y, x) can take without breaking its own row or column."""
    original = grid[y][x]
    allowed = []
    for value in (0, 1):
        grid[y][x] = value
        if line_ok(tuple(grid[y]), rows[y]) and line_ok(tuple(r[x] for r in grid), cols[x]):
            allowed.append(value)
    grid[y][x] = original
    return allowed


def cells(grid):
    return [(y, x) for y in range(len(grid)) for x in range(len(grid))]


def copy(grid):
    return [row[:] for row in grid]


def blanks(grid):
    return sum(row.count(BLANK) for row in grid)


def count_solutions(grid, rows, cols, limit=2):
    """Count solutions, stopping at `limit` (2 is enough to test uniqueness)."""
    for y, x in cells(grid):
        if grid[y][x] == BLANK:
            found = 0
            for value in moves(grid, rows, cols, y, x):
                grid[y][x] = value
                found += count_solutions(grid, rows, cols, limit - found)
                grid[y][x] = BLANK
                if found >= limit:
                    break
            return found
    return 1


# --- Blanking cells ---------------------------------------------------------

def blank_easy(grid, rows, cols):
    """Blank cells whose value follows directly from their row and column."""
    return blank_deduced(grid, lambda g, y, x: moves(g, rows, cols, y, x))


def blank_medium(grid, rows, cols, depth=None):
    """Blank cells whose value follows from looking a few steps ahead."""
    if depth is None:
        depth = MEDIUM_DEPTH[len(grid)]
    return blank_deduced(grid, lambda g, y, x: moves_ahead(g, rows, cols, y, x, depth))


def blank_deduced(grid, find_moves):
    # One pass is enough: blanking a cell never makes another easier to deduce.
    grid = copy(grid)
    for y, x in cells(grid):
        if len(find_moves(grid, y, x)) == 1:
            grid[y][x] = BLANK
    return grid


def moves_ahead(grid, rows, cols, y, x, depth):
    """Like moves(), but drops values that lead to a contradiction within `depth` steps."""
    if has_dead_end(grid, rows, cols):
        return []
    allowed = moves(grid, rows, cols, y, x)
    if depth == 0:
        return allowed
    return [v for v in allowed if not contradicts(grid, rows, cols, y, x, v, depth)]


def contradicts(grid, rows, cols, y, x, value, depth):
    grid = copy(grid)
    grid[y][x] = value
    if has_dead_end(grid, rows, cols):
        return True
    forced = [(i, j) for i, j in cells(grid)
              if grid[i][j] == BLANK and len(moves(grid, rows, cols, i, j)) == 1]
    return any(not moves_ahead(grid, rows, cols, i, j, depth - 1) for i, j in forced)


def has_dead_end(grid, rows, cols):
    return any(grid[y][x] == BLANK and not moves(grid, rows, cols, y, x) for y, x in cells(grid))


def blank_hard(grid, rows, cols):
    """Search for the most blanks that still leave a single solution.

    A full search is far too slow, so it stops once the best score has been
    reached twice in a row without improving.
    """
    best_score = 0
    hits = 0

    def search(grid):
        nonlocal best_score, hits
        if hits > 1:
            return grid
        best, removed = copy(grid), blanks(grid)
        for y, x in cells(grid):
            original = grid[y][x]
            if original == BLANK:
                continue
            grid[y][x] = BLANK
            if count_solutions(grid, rows, cols) == 1:
                candidate = search(copy(grid))
                if blanks(candidate) > removed:
                    best, removed = candidate, blanks(candidate)
                    if removed > best_score:
                        best_score, hits = removed, 0
                    if removed == best_score:
                        hits += 1
            grid[y][x] = original
        return best

    return search(copy(grid))


# --- Building puzzles -------------------------------------------------------

def random_grids(size, difficulty, rng, batch=20000):
    """Yield random filled grids that satisfy SOURCE_RULES."""
    periods, minimum = SOURCE_RULES.get((difficulty, size), ((), 0))
    weights = 1 << np.arange(size)
    # Period of every possible full line, indexed by the line read as binary.
    table = np.array([period(tuple((n >> i) & 1 for i in range(size))) for n in range(2 ** size)])
    while True:
        grids = rng.integers(0, 2, (batch, size, size))
        found = np.concatenate([table[grids @ weights],
                                table[grids.transpose(0, 2, 1) @ weights]], axis=1)
        for grid in grids[np.isin(found, periods).sum(axis=1) >= minimum]:
            yield grid.tolist()


def make_puzzle(grid, difficulty, depth=None):
    rows = [period(tuple(row)) for row in grid]
    cols = [period(col) for col in zip(*grid)]
    if difficulty == "easy":
        grid = blank_easy(grid, rows, cols)
    elif difficulty == "medium":
        grid = blank_medium(grid, rows, cols, depth)
    else:
        grid = blank_hard(grid, rows, cols)
    return to_record(grid, rows, cols)


def to_record(grid, rows, cols):
    """Convert to the game's format: xs are columns and ys are rows of the given cells."""
    given = [(y, x) for y, x in cells(grid) if grid[y][x] != BLANK]
    return {
        "xs": [x for _, x in given],
        "ys": [y for y, _ in given],
        "values": [grid[y][x] for y, x in given],
        "horizones": rows,
        "vertzones": cols,
        "dimension": len(grid),
    }


def generate(size, difficulty, count, seed=None, jobs=1, depth=None):
    """Yield `count` distinct puzzles. The same seed gives the same puzzles for any `jobs`."""
    grids = random_grids(size, difficulty, np.random.default_rng(seed))
    make = partial(make_puzzle, difficulty=difficulty, depth=depth)
    seen = set()
    pool = Pool(jobs) if jobs > 1 else None
    try:
        while len(seen) < count:
            chunk = [next(grids) for _ in range(jobs * 4)]
            for puzzle in (pool.imap(make, chunk) if pool else map(make, chunk)):
                key = json.dumps(puzzle)
                if key not in seen and len(seen) < count:
                    seen.add(key)
                    yield puzzle
    finally:
        if pool:
            pool.terminate()


def main():
    parser = argparse.ArgumentParser(description="Generate Fourier Sudoku puzzles.")
    parser.add_argument("--size", type=int, choices=SIZES, required=True)
    parser.add_argument("--difficulty", choices=DIFFICULTIES, required=True)
    parser.add_argument("--count", type=int, default=100)
    parser.add_argument("--seed", type=int, help="make the output reproducible")
    parser.add_argument("--jobs", type=int, default=1, help="number of worker processes")
    parser.add_argument("--depth", type=int, help="medium only: steps to look ahead "
                        "(default 1, 2 or 3 for size 4, 6 or 8)")
    parser.add_argument("--out", type=Path, help="default: puzzles_<difficulty>_<size>.json")
    parser.add_argument("--force", action="store_true", help="overwrite an existing file")
    args = parser.parse_args()
    if args.count < 1 or args.jobs < 1:
        parser.error("--count and --jobs must be at least 1")
    if args.depth is not None and (args.difficulty != "medium" or args.depth < 0):
        parser.error("--depth needs --difficulty medium and cannot be negative")

    out = args.out or Path(f"puzzles_{args.difficulty}_{args.size}.json")
    if out.exists() and not args.force:
        parser.error(f"{out} already exists (use --force to overwrite)")

    puzzles = []
    for puzzle in generate(args.size, args.difficulty, args.count, args.seed, args.jobs, args.depth):
        puzzles.append(puzzle)
        print(f"\r{len(puzzles)}/{args.count}", end="", file=sys.stderr, flush=True)
    out.write_text(json.dumps({"puzzles": puzzles}))
    print(f"\nWrote {out}", file=sys.stderr)


if __name__ == "__main__":
    main()
