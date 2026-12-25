"""P1139: a plump pink belt bag with a blue zipped pocket, a chunky golden pull and a purple strap with its buckle looped above it."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import save
# The model gave the places, set19_belt.py painted the shapes; these are the cells gone over by hand.
ART="""
 0 .............NNNNNNNNN.............
 1 .........VVVVNSSBBBBNNVVVV.........
 2 .......VVHHHHNSBBBBBNNHHHHVV.......
 3 .....VVHHHHHHNBBNNBBNNHHHHHHVV.....
 4 ....VHHHHHVVVNBBNNBBNNVVVHHHHHV....
 5 ...VHHHHVVVVVNBBBBBBNNVVVVVHHHHV...
 6 ..VHHHVVVV...NNNNNNNNN...VVVVHHHV..
 7 .VHHHVVV...................VVVHHHV.
 8 .VHHVVV.....................VVVHHV.
 9 .VHHVV.......................VVHHV.
10 .VHHVV.......................VVHVV.
11 .VHHHVV.....................VVVVVV.
12 ..VHHHV.....................VVVVV..
13 ..VVHHVV...............RRRRRRRRRR..
14 ..RRRRRRRRRRRRRRRRRRRRRRPPPPPPPPPR.
15 .RPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPR
16 RPPPKKKKKKKKKKKKKKPPPPPPPNNNNNPPPPR
17 RPPKKKKKPPPPPPPPPPPNNNNNNYYYYYNPPRR
18 RPPKKPPPNNNNNNNNNNNYYYYYYYYYYYNPRRR
19 RPPKKPPNYYYYYYYYYYYYYYYYYYYYYYNPRRR
20 RPPKKPPNYYYYYYYYYYYYYYYYYYNNNNNPRRR
21 RPPKKPPNYYYYYYYYYYYYNNNNNNBBBBNPRRR
22 .RPPPPPNNNNNYYYNNNNNBBBBBBBBBNNPRR.
23 .RPPPPPNBSSNYYYYYNBBBBBBBBBBBNNRRR.
24 ..RPPPPNBSSNYYYYYNBBBBBBBBBBNPRRR..
25 ..RPPPPPNBSNYYNYYNBBBBBBBBBNPRRRR..
26 ...RPPPPNBBNYYNYYNBBBBBBBNNPRRRR...
27 ....RPPPPNNNYYYYYNBBBBNNNNPRRRR....
28 .....RPPPPPNNYYYNNNNNNNNPPRRRRR....
29 ......RRPPPPNNNNNNNNNNPPPRRRR......
30 ........RRRPPPPPPPPPPPPRRRR........
31 ...........RRRRRRRRRRRRR...........
"""
r=[q.split()[-1] for q in ART.strip().splitlines()];assert len({len(q) for q in r})==1,[(i,len(q)) for i,q in enumerate(r)]
save('P1139',r)
