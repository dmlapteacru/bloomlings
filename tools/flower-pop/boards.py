"""Flower Pop's stage boards (the owner's Flower_Pop.zip of 2026-12-19, "Bloomlings · Flower Pop · Японский пруд").

His pack holds two playable boards, play.json and mix.json (his paths: play 21, 4, 19, 5; mix 0, 23, 24), and reference.json
(any flower clears it, for checking the chain only). The game's six stages are his play (his four basic flowers), his mix (the mint, orange and rose
come in) and four more boards drawn here
from fixed seeds by his own rules (logic.js, ported below as plan()): each kept only when it cannot be cleared in fewer than its
stage's cans (a breadth-first search over the flowers left), its best first tap leaves at least a third of the flowers, and its
types and numbers grow with the stage (the mint, orange and rose flowers come in from stage 3, more numbers 2 from stage 5). Prints the boards as JSON for
prepare_flowerpop.py; deterministic.

Usage: python3 -I tools/flower-pop/boards.py <his FlowerPop folder>
"""
import json, os, random, sys

DIRS = [(0, -1), (1, -1), (1, 0), (1, 1), (0, 1), (-1, 1), (-1, 0), (-1, -1)]


def plan(types, board, start):
    """His logic.js: the flowers a tap on start pops (the chain), as a set of cells."""
    todo, seen = [(320, start)], set()
    while todo:
        todo.sort()
        t, i = todo.pop(0)
        f = board[i]
        if f == '.' or i in seen:
            continue
        seen.add(i)
        for d in types[f[0]][1:]:
            dx, dy = DIRS[d]
            for k in range(1, int(f[1]) + 1):
                x, y = i % 5 + k * dx, i // 5 + k * dy
                if not (0 <= x < 5 and 0 <= y < 5):
                    break
                todo.append((t + 95 + k * 120, 5 * y + x))
    return seen


def least(types, board, cap=99):
    """The fewest taps that clear the board (breadth-first over the sets of flowers left), or cap + 1 when it takes more."""
    start = frozenset(i for i, f in enumerate(board) if f != '.')
    frontier, depth, seen = {start}, 0, {start}
    while frontier and depth <= cap:
        if frozenset() in frontier:
            return depth
        nxt = set()
        for left in frontier:
            b = [board[i] if i in left else '.' for i in range(25)]
            for i in left:
                after = left - plan(types, b, i)
                if after not in seen:
                    seen.add(after)
                    nxt.add(after)
        frontier, depth = nxt, depth + 1
    return cap + 1


def best_first(types, board):
    flowers = [i for i, f in enumerate(board) if f != '.']
    return max(len(plan(types, board, i)) for i in flowers) / len(flowers)


STAGES = [
    # (seed, letters with weights, numbers with weights, empty cells, fewest taps)
    (31, 'BBVVDDLLTPYG', '11112', 5, 4),
    (47, 'BBVVDDLLTPYG', '11112', 5, 4),
    (59, 'BVDLBVDLPYT', '111122', 4, 5),
    (73, 'BVDLBVDLPYTG', '111122', 4, 5),
]


def draw(types, seed, letters, numbers, empty, taps):
    rnd = random.Random(seed)
    for _ in range(200000):
        cells = [rnd.choice(letters) + rnd.choice(numbers) for _ in range(25)]
        for i in rnd.sample(range(25), empty):
            cells[i] = '.'
        if best_first(types, cells) <= 0.8 and least(types, cells, taps) == taps:
            return cells
    raise SystemExit(f'no board for seed {seed}')


def main():
    if len(sys.argv) != 2:
        sys.exit(__doc__)
    folder = sys.argv[1]
    play = json.load(open(os.path.join(folder, 'config', 'play.json')))
    mix = json.load(open(os.path.join(folder, 'config', 'mix.json')))
    types = play['types']
    boards = []
    for name, cfg in (('play', play), ('mix', mix)):
        cells = ' '.join(cfg['rows']).split(' ')
        boards.append({'source': name, 'cells': cells, 'fewest': least(types, cells)})
    for seed, letters, numbers, empty, taps in STAGES:
        cells = draw(types, seed, letters, numbers, empty, taps)
        boards.append({'source': f'seed {seed}', 'cells': cells, 'fewest': least(types, cells)})
    print(json.dumps({'types': types, 'colors': play['colors'], 'timingMs': play['timingMs'], 'boards': boards}, indent=1))


if __name__ == '__main__':
    main()
