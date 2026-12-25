#!/bin/sh
# copies the drafts of the pool pictures into the repository's study folder
V=/tmp/claude-0/s/053257380659/scratchpad/mem/volume; D=/home/user/bloomlings/content/rounds/redraw-2026-12-21/pool/volume
mkdir -p $D/pics $D/ex; cp $V/vox.py $V/paint.py $V/sheet.py $V/review.py $V/STYLE.md $V/sets.json $D/; cp $V/ex/*.py $V/ex/approved.png $D/ex/
for f in $V/pics/P[0-9][0-9][0-9][0-9].py $V/pics/P[0-9][0-9][0-9][0-9].json; do cp "$f" $D/pics/; done
sed -i "s#sys.path.insert(0,'/tmp/claude-0/[^']*')#sys.path.insert(0,__import__('os').path.dirname(__import__('os').path.dirname(__import__('os').path.abspath(__file__))))#" $D/pics/*.py $D/ex/*.py
