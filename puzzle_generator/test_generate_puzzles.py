"""Run from this folder with: python -m unittest"""
import json
import unittest
from pathlib import Path

import generate_puzzles as gp

PUZZLES = Path(__file__).resolve().parent.parent / "Assets" / "Puzzles"


def solutions(puzzle):
    n = puzzle["dimension"]
    grid = [[gp.BLANK] * n for _ in range(n)]
    for x, y, value in zip(puzzle["xs"], puzzle["ys"], puzzle["values"]):
        grid[y][x] = value
    return gp.count_solutions(grid, puzzle["horizones"], puzzle["vertzones"])


class GeneratorTest(unittest.TestCase):
    def test_period(self):
        self.assertEqual(gp.period((1, 1, 1, 1)), 1)
        self.assertEqual(gp.period((0, 1, 0, 1)), 2)
        self.assertEqual(gp.period((0, 1, 1, 0)), 3)
        self.assertEqual(gp.period((0, 0, 0, 1)), 4)

    def test_generated_puzzles_have_one_solution(self):
        for size in (4, 6):
            for difficulty in gp.DIFFICULTIES:
                with self.subTest(size=size, difficulty=difficulty):
                    for puzzle in gp.generate(size, difficulty, 5, seed=1):
                        self.assertEqual(solutions(puzzle), 1)

    def test_seed_is_reproducible_across_jobs(self):
        self.assertEqual(list(gp.generate(4, "hard", 10, seed=3)),
                         list(gp.generate(4, "hard", 10, seed=3, jobs=2)))

    def test_shipped_puzzles_have_one_solution(self):
        for size in gp.SIZES:
            for difficulty in gp.DIFFICULTIES:
                path = PUZZLES / f"puzzles_{difficulty}_{size}.json"
                with self.subTest(file=path.name):
                    for puzzle in json.loads(path.read_text())["puzzles"][:20]:
                        self.assertEqual(solutions(puzzle), 1)


if __name__ == "__main__":
    unittest.main()
