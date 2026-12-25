"""Records: every picture of the game says where it comes from. This writes both places for pictures made here by a script, so none is forgotten
and a rebuilt picture's hash is never stale.

    records('egg-trail', "Egg Trail's map page (2026-12-25)", 'By `tools/egg-trail/`, ...', [('eggtrail-logo.png', 'the title ...'), ...])

It keeps one marked section in `Art/Decor/SOURCE.md` (rewritten whole) and a row a file in `client/THIRD_PARTY_NOTICES.md`. A row is (file, what it is[,
what it was made from, whose that is]); without the last two it is painted here, the project's own work. A look test asks for both (see any `*LookTests`)."""
import os
from PIL import Image
from sheet import REPO, DECOR, sha
SOURCE = os.path.join(REPO, 'client', 'Assets', 'Bloomlings', 'Art', 'Decor', 'SOURCE.md')
NOTICES = os.path.join(REPO, 'client', 'THIRD_PARTY_NOTICES.md')
PATH = 'client/Assets/Bloomlings/Art/Decor/Resources/Decor/'


def records(key, title, intro, tool, rows):
    size = lambda n: '{} × {}'.format(*Image.open(os.path.join(DECOR, n)).size) + (' JPEG' if n.endswith('.jpg') else '')
    for r in rows: assert os.path.exists(os.path.join(DECOR, r[0])), r[0]
    a, b = f'<!-- artkit:{key} -->', f'<!-- /artkit:{key} -->'
    body = '\n'.join([a, f'## {title}', '', intro, '', '| File | What | Source | Size | SHA-256 |', '|---|---|---|---|---|'] + [f'| `{r[0]}` | {r[1]} | {r[2] if len(r) > 2 else "none: made by the script"} | {size(r[0])} | `{sha(os.path.join(DECOR, r[0]))}` |' for r in rows] + [b])
    s = open(SOURCE, encoding='utf-8').read()
    s = s[:s.index(a)] + body + s[s.index(b) + len(b):] if a in s else s.rstrip('\n') + '\n\n' + body + '\n'
    open(SOURCE, 'w', encoding='utf-8', newline='\n').write(s)
    lines = open(NOTICES, encoding='utf-8').read().split('\n')
    for r in rows:
        row = f'| `{PATH}{r[0]}` | {r[1][:1].upper() + r[1][1:]} | ' + (f'Made here for this project from {r[2]} ({tool})' if len(r) > 2 else f'Made here for this project ({tool})') + f' | {r[3] if len(r) > 3 else "The project" + chr(39) + "s own work"} | `client/Assets/Bloomlings/Art/Decor/SOURCE.md` |'
        lines = [l for l in lines if not l.startswith(f'| `{PATH}{r[0]}` |')]
        at = max(i for i, l in enumerate(lines) if l.startswith(f'| `{PATH}')); lines.insert(at + 1, row)
    open(NOTICES, 'w', encoding='utf-8', newline='\n').write('\n'.join(lines)); print(f'{len(rows)} pictures recorded in SOURCE.md and THIRD_PARTY_NOTICES.md')
