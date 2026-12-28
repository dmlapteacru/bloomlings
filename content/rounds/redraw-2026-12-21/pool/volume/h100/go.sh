#!/bin/sh
# h100/go.sh t01 [codes…]: builds the pictures of the file and lays them on two sheets for a look
D=$(dirname "$0"); S=${OUT:-/tmp/claude-0/s/589535672954/scratchpad}; t=$1; shift
python3 "$D/$t.py" "$@" | sed 's/ {.*}//'
if [ $# -gt 0 ]; then python3 "$D/look.py" "$S/$t.png" "$@"; else
K=$(grep -o "@pic('P[0-9]*'" "$D/$t.py" | grep -o "P[0-9]*"); python3 "$D/look.py" "$S/${t}a.png" $(echo $K | cut -d' ' -f1-6); python3 "$D/look.py" "$S/${t}b.png" $(echo $K | cut -d' ' -f7-12); fi
