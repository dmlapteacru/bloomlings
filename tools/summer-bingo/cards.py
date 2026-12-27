"""Summer Bingo's four cards: which level picture lies in which cell. Writes the client's `SummerBingoData.cs`.

    python3 tools/summer-bingo/cards.py [--show]

The 64 pictures of the summer series (content/events/summer-fest/series.json) by four themes of 16, set out so that no row or column has two Hard levels and
every one takes about as long as the others (the cubes of its four pictures). The same numbers give the same cards. A card's layout never changes once its event
has begun: a line is paid under its place, not under its pictures."""
import json, os, sys
import numpy as np
ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'); EVENT = os.path.join(ROOT, 'content/events/summer-fest'); OUT = os.path.join(ROOT, 'client/Assets/Bloomlings/Meta/MiniGames/SummerBingoData.cs')
CARDS = [
    ('Beach', '9104 9107 9010 9106 9005 9110 9009 9109 9012 9108 9105 9121 9130 9137 9133 9142'),       # umbrella, ring, shells, mask, ball, bucket, castles, crab, surf, boat, duck, shore, pool, terrace
    ('Treats', '9103 9003 9101 9007 9004 9002 9018 9013 9116 9117 9102 9140 9126 9136 9128 9144'),      # strawberry, ices, pineapple, lemonade, melons, corn, cocktails, popcorn, cotton candy, stands
    ('Meadow', '9001 9119 9111 9113 9112 9011 9125 9019 9139 9129 9132 9127 9141 9143 9014 9122'),      # sun, rainbow, sunflowers, ladybug, dragonfly, kites, hammocks, lake, campfire, picnic, camp, basket, barbecue
    ('Festival', '9114 9017 9015 9016 9006 9115 9008 9145 9118 9138 9124 9131 9120 9020 9123 9134'),    # camera, wheels, lanterns, speaker, glasses, cap, flip-flops, drum, games, pier, tent, stages, party
]
LINES = [[4 * r + c for c in range(4)] for r in range(4)] + [[4 * r + c for r in range(4)] for c in range(4)]


def laid(codes, size, hard, seed):
    """The order of a card's cells whose lines are the most alike, no line with two Hard levels: pairs of cells exchanged while that helps, from a few hundred starts."""
    r = np.random.default_rng(seed); best = None
    def cost(o): s = np.array([sum(size[o[i]] for i in L) for L in LINES], float); h = [sum(o[i] in hard for i in L) for L in LINES]; return s.std() + 5000 * sum(max(0, q - 1) for q in h)
    for _ in range(60):
        o = [codes[i] for i in r.permutation(16)]; c = cost(o); better = True
        while better:
            better = False
            for a in range(16):
                for b in range(a):
                    o[a], o[b] = o[b], o[a]; q = cost(o)
                    if q < c - 1e-9: c, better = q, True
                    else: o[a], o[b] = o[b], o[a]
        if best is None or c < best[0] - 1e-9: best = (c, list(o))
    # the shortest level without Hard comes to the upper left corner where that is free: whole rows and columns change places, so the lines stay the same
    o = best[1]; i = min((k for k in range(16) if o[k] not in hard), key=lambda k: size[o[k]]); g = np.array(o).reshape(4, 4); g[[0, i // 4]] = g[[i // 4, 0]]; g[:, [0, i % 4]] = g[:, [i % 4, 0]]; return [str(q) for q in g.ravel()]


def main():
    levels = json.load(open(f'{EVENT}/series.json'))['levels']; pictures = {l['picture']: json.load(open(f'{EVENT}/game/pictures/{l["picture"]}.json')) for l in levels}
    size = {p: d['w'] * d['h'] for p, d in pictures.items()}; hard = {l['picture'] for l in levels if l['class'] != 'Normal'}; cards = [(n, laid(['P' + q for q in s.split()], size, hard, 11 + k)) for k, (n, s) in enumerate(CARDS)]
    all_ = [q for _, c in cards for q in c]; assert sorted(all_) == sorted(size) and len(set(all_)) == 64, 'the cards hold every level of the series once'
    if '--show' in sys.argv:
        for n, c in cards:
            print(n, 'lines (cubes, Hard):', [(sum(size[c[i]] for i in L), sum(c[i] in hard for i in L)) for L in LINES])
            for r in range(4): print('   ', *(f'{q}{"!" if q in hard else " "}{size[q]:5}' for q in c[4 * r:4 * r + 4]))
    rows = '\n'.join(f'            // {n}\n            new[]\n            {{\n' + '\n'.join('                ' + ', '.join(f'"{q}"' for q in c[4 * r:4 * r + 4]) + ',' for r in range(4)) + '\n            },' for n, c in cards)
    open(OUT, 'w').write(f'''using System.Collections.Generic;

namespace Bloomlings.Client.Meta.MiniGames
{{
    /// <summary>
    /// Summer Bingo's four cards: the level pictures of the summer series by their codes, four rows of four a card. Written by
    /// <c>tools/summer-bingo/cards.py</c>, never by hand: no row or column has two Hard levels, and all take about as long.
    /// </summary>
    public static class SummerBingoData
    {{
        public static readonly IReadOnlyList<string>[] Cards =
        {{
{rows}
        }};
    }}
}}
''')
    print('written', os.path.relpath(OUT, ROOT))


if __name__ == '__main__': main()
