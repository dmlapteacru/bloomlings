// Small hand-made levels with Bloom's closed bud (17 §8 «Bloom Закрытый бутон», the owner, 2026-12-24; README «Bud»),
// shared by test/bud.test.mjs, test/perf.test.mjs and verify.mjs --fixtures (the fast twin must play them exactly as the
// reference), and by the C# conformance fixture's bud cases (core/tests/.../Fixtures/export-reference.cjs, RoundBudTests).
//
// The board (picture rows top first): R on top, B under it, then a G rectangle (2×5) between two A columns at the bottom,
// by the open ring round the picture that the entry opens onto. The G rectangle touches that ring, so without a bud its
// bottom row would be targets from the start; R, the ends of B and both A columns are reachable at once.
//   RRRRRRR
//   BBBBBBB
//   AGGGGGA
//   AGGGGGA
import {boardOf} from '../lib.mjs';

const ROWS=['RRRRRRR','BBBBBBB','AGGGGGA','AGGGGGA'];
export function budBoard(){const b=boardOf({id:'T',title:'t',rows:ROWS}),at=(x,y)=>(b.h-1-(y+2))*b.w+x+2;
 const rect=(x0,y0,x1,y1)=>{const cs=[];for(let y=y0;y<=y1;y++)for(let x=x0;x<=x1;x++)cs.push(at(x,y));return cs.sort((p,q)=>p-q);};
 return {b,at,rect,g:rect(1,2,5,3),left:rect(0,2,0,3),right:rect(6,2,6,3)};}
const base=b=>({id:1,w:b.w,h:b.h,rowsBottomFirst:b.rowsBottomFirst,entries:b.entries});
// pods 0 G 10, 1 R 7, 2 B 7, 3 A 4 in four columns; one bud over the G rectangle counting `count` units of any work
export function budToy(count=10){const {b,g}=budBoard();
 return {...base(b),capacity:5,pods:[{color:'G',count:10},{color:'R',count:7},{color:'B',count:7},{color:'A',count:4}],tray:[[0],[1],[2],[3]],buds:[{cells:g,count}]};}
// two buds counting in parallel: bud 0 over G, bud 1 over the left A column
export function budPair(c0=10,c1=7){const lv=budToy(c0),{left}=budBoard();return {...lv,buds:[...lv.buds,{cells:left,count:c1}]};}
// the G work split into four pods on top of four columns (R, B, A behind three of them) and four places: tapping the four
// G pods first fills the row while the bud is closed (a jam)
export function budJam(){const {b,g}=budBoard();
 return {...base(b),capacity:4,pods:[{color:'G',count:3},{color:'G',count:3},{color:'G',count:2},{color:'G',count:2},{color:'R',count:7},{color:'B',count:7},{color:'A',count:4}],
  tray:[[0,4],[1,5],[2,6],[3]],buds:[{cells:g,count:10}]};}
// a shutter, a bud and the repair reached by the same clear (the 7th R): a shutter over the right A column counting R 7,
// the bud over G counting 7, the repair of R at 7 (four places at the start)
export function budAll(){const {b,g,right}=budBoard();
 return {...base(b),pods:[{color:'G',count:10},{color:'R',count:7},{color:'B',count:7},{color:'A',count:4}],tray:[[0],[1],[2],[3]],
  shutters:[{cells:right,material:'R',count:7}],buds:[{cells:g,count:7}],repair:{material:'R',count:7}};}
const tap=pod=>({type:'tap',pod});
// each toy with a winning route (verify.mjs --fixtures, perf.test.mjs)
export function budCases(){return [
 {name:'bud',definition:budToy(),route:[tap(0),tap(1),tap(2),tap(3)]},
 {name:'bud 18',definition:budToy(18),route:[tap(1),tap(2),tap(3),tap(0)]},
 {name:'bud pair',definition:budPair(),route:[tap(0),tap(1),tap(2),tap(3)]},
 {name:'bud pair equal',definition:budPair(10,10),route:[tap(1),tap(0),tap(2),tap(3)]},
 {name:'bud jam',definition:budJam(),route:[tap(0),tap(4),tap(1),tap(5),tap(2),tap(6),tap(3)]},
 {name:'bud all',definition:budAll(),route:[tap(1),tap(0),tap(2),tap(3)]}];}

// Small hand-made levels with Drop's well (17 §8 «Drop Колодец», the owner, 2026-12-27; README «Well»), shared the same
// way by test/well.test.mjs, test/perf.test.mjs, verify.mjs --fixtures and the C# conformance fixture's well cases.
//
// The board (picture rows top first): an empty 5×2 area for the well, closed in by G above, B at both sides and A under
// it; the ring round the picture that the entry opens onto reaches R, the ends of G, both B columns and the A row at
// once, the well only when one of its neighbours is gone.
//   RRRRRRR
//   GGGGGGG
//   B.....B
//   B.....B
//   BAAAAAB
const WELL=['RRRRRRR','GGGGGGG','B.....B','B.....B','BAAAAAB'];
export function wellBoard(rows=WELL){const b=boardOf({id:'T',title:'t',rows}),at=(x,y)=>(b.h-1-(y+2))*b.w+x+2;
 const rect=(x0,y0,x1,y1)=>{const cs=[];for(let y=y0;y<=y1;y++)for(let x=x0;x<=x1;x++)cs.push(at(x,y));return cs.sort((p,q)=>p-q);};
 return {b,at,rect,well:rect(1,2,5,3)};}
// pods 0 A 5 + 5 for the well, 1 B 6, 2 G 7, 3 R 7 in four columns; one well of A counting 5
export function wellToy(count=5){const {b,well}=wellBoard();
 return {...base(b),capacity:5,pods:[{color:'A',count:5+count},{color:'B',count:6},{color:'G',count:7},{color:'R',count:7}],tray:[[0],[1],[2],[3]],wells:[{cells:well,material:'A',count}]};}
// a well of a material with no cell on the board (D), its work split between two pods that wait for it at once
export function wellOnly(){const {b,well}=wellBoard();
 return {...base(b),capacity:5,pods:[{color:'D',count:4},{color:'D',count:6},{color:'A',count:5},{color:'B',count:6},{color:'G',count:7},{color:'R',count:7}],
  tray:[[0,5],[1],[2],[3],[4]],wells:[{cells:well,material:'D',count:10}]};}
// two wells of one material side by side (a B wall between them): both take deliveries at once, the nearer first
export function wellPair(c0=5,c1=5){const {b,rect}=wellBoard(['RRRRRRR','GGGGGGG','B..B..B','B..B..B','BAAAAAB']);
 return {...base(b),capacity:5,pods:[{color:'A',count:5+c0+c1},{color:'B',count:8},{color:'G',count:7},{color:'R',count:7}],tray:[[0],[1],[2],[3]],
  wells:[{cells:rect(1,2,2,3),material:'A',count:c0},{cells:rect(4,2,5,3),material:'A',count:c1}]};}
// four places and the well's work split over four pods, the A row that closes it behind them: the four first is a jam
export function wellJam(){const {b,well}=wellBoard();
 return {...base(b),capacity:4,pods:[{color:'D',count:3},{color:'D',count:3},{color:'D',count:2},{color:'D',count:2},{color:'A',count:5},{color:'B',count:6},{color:'G',count:7},{color:'R',count:7}],
  tray:[[0,4],[1,5],[2,6],[3,7]],wells:[{cells:well,material:'D',count:10}]};}
// a delivery that ends four counters at once: the well (A 5), a shutter over the left of R (A 7), a bud over the right of R (7 of
// any work) and the repair (A 7, four places at the start)
export function wellAll(){const {b,rect}=wellBoard(['RRRRRRR','GGGGGGG','B..BBBB','B..BBBB','BAABBBB']);
 return {...base(b),pods:[{color:'A',count:7},{color:'B',count:15},{color:'G',count:7},{color:'R',count:7}],tray:[[0,2],[1],[3]],
  wells:[{cells:rect(1,2,2,3),material:'A',count:5}],shutters:[{cells:rect(0,0,2,0),material:'A',count:7}],buds:[{cells:rect(4,0,6,0),count:7}],repair:{material:'A',count:7}};}
// an empty cell with the latch's key beside the well, closed in by B: only the well's opening reaches it; the G and R pods
// stand behind the latch
export function wellLatch(){const {b,at,rect}=wellBoard(['RRRRRRR','GGGGGGG','B..BBBB','B...BBB','BAABBBB']);
 return {...base(b),capacity:5,pods:[{color:'A',count:7},{color:'B',count:14},{color:'G',count:7},{color:'R',count:7}],tray:[[1],[0,2,3]],
  wells:[{cells:rect(1,2,2,3),material:'A',count:5}],latches:[{column:1,depth:1,key:at(3,3)}]};}
// each toy with a winning route
export function wellCases(){return [
 {name:'well',definition:wellToy(),route:[tap(0),tap(1),tap(2),tap(3)]},
 {name:'well late',definition:wellToy(10),route:[tap(3),tap(2),tap(0),tap(1)]},
 {name:'well only',definition:wellOnly(),route:[tap(0),tap(1),tap(2),tap(3),tap(4),tap(5)]},
 {name:'well pair',definition:wellPair(),route:[tap(0),tap(1),tap(2),tap(3)]},
 {name:'well pair uneven',definition:wellPair(5,10),route:[tap(1),tap(0),tap(2),tap(3)]},
 {name:'well jam',definition:wellJam(),route:[tap(0),tap(4),tap(1),tap(5),tap(2),tap(6),tap(3),tap(7)]},
 {name:'well all',definition:wellAll(),route:[tap(0),tap(1),tap(2),tap(3)]},
 {name:'well latch',definition:wellLatch(),route:[tap(0),tap(1),tap(2),tap(3)]}];}

// Small hand-made levels with Bloom's seed (17 §8 «Bloom Семечко», the owner, 2026-12-28; README «Seed»), shared the same way
// by test/seed.test.mjs, verify.mjs --fixtures and the C# conformance fixture's seed cases. A seed is {parent, child,
// columns}: the parent stands in the tray, the child in no column of it.
export const plant=(seed,column)=>({type:'plant',seed,column});
// the bud toys' board without a bud; the R pod carries a G capsule for the first or the second column
export function seedToy(){const {b}=budBoard();
 return {...base(b),capacity:5,pods:[{color:'R',count:7},{color:'B',count:7},{color:'A',count:4},{color:'G',count:4},{color:'G',count:6}],tray:[[0,3],[1],[2]],seeds:[{parent:0,child:4,columns:[0,1]}]};}
// two parents of equal work on both sides of the entry (A left, D right): tapped at one moment, their seeds ripen at one
// moment, and both capsules may go to either column
export function seedPair(){const {b}=wellBoard(['RRRRRRR','BBBBBBB','AGGGGGD','AGGGGGD']);
 return {...base(b),capacity:5,pods:[{color:'A',count:2},{color:'D',count:2},{color:'R',count:7},{color:'B',count:7},{color:'G',count:4},{color:'G',count:6}],tray:[[0,2],[1,3]],
  seeds:[{parent:0,child:4,columns:[0,1]},{parent:1,child:5,columns:[0,1]}]};}
// a closed latch on top of the second column (its key inside G, closed in at the start): the A pod's capsule may stand before it
export function seedLatch(){const {b,at}=wellBoard(['RRRRRRR','BBBBBBB','AGG.GGA','AGGGGGA']);
 return {...base(b),capacity:5,pods:[{color:'A',count:4},{color:'G',count:4},{color:'R',count:7},{color:'B',count:7},{color:'G',count:5}],tray:[[0],[2,3],[1]],
  latches:[{column:1,depth:0,key:at(3,2)}],seeds:[{parent:0,child:4,columns:[1,2]}]};}
// a linked pair (R, B) under both parents' row: the capsule stands before one of its members
export function seedLink(){const {b}=budBoard();
 return {...base(b),capacity:5,pods:[{color:'A',count:4},{color:'G',count:4},{color:'R',count:7,group:'x'},{color:'B',count:7,group:'x'},{color:'G',count:6}],tray:[[0,2],[1,3]],seeds:[{parent:0,child:4,columns:[0,1]}]};}
// four places, three of them held by pods closed in by B: the capsule (closed in as well) before the B pod is a jam, in the
// other column the level wins
export function seedJam(){const {b}=wellBoard(['BBBBBBB','BGGDDRB','BGGDDRB','BBBBBBB','AAAAAAA']);
 return {...base(b),capacity:4,pods:[{color:'A',count:7},{color:'B',count:18},{color:'G',count:4},{color:'D',count:4},{color:'R',count:1},{color:'R',count:1}],tray:[[0,1],[2,3,4]],seeds:[{parent:0,child:5,columns:[0,1]}]};}
// the parent's last clear also opens a shutter, a bud and the fifth place (budAll with the G work split)
export function seedAll(){const lv=budAll();
 return {...lv,pods:[{color:'G',count:4},...lv.pods.slice(1),{color:'G',count:6}],seeds:[{parent:1,child:4,columns:[1,2]}]};}
// a parent whose whole work is deliveries to a well (wellOnly with the G work split); the D 4 pod shares the well with it
export function seedWell(){const lv=wellOnly();
 return {...lv,pods:[...lv.pods.slice(0,4),{color:'G',count:3},lv.pods[5],{color:'G',count:4}],seeds:[{parent:1,child:6,columns:[0,3]}]};}
// each toy with a winning route
export function seedCases(){return [
 {name:'seed',definition:seedToy(),route:[tap(0),plant(0,0),tap(4),tap(3),tap(1),tap(2)]},
 {name:'seed right',definition:seedToy(),route:[tap(2),tap(0),plant(0,1),tap(3),tap(4),tap(1)]},
 {name:'seed pair',definition:seedPair(),route:[tap(0),plant(0,0),tap(1),plant(1,0),tap(5),tap(4),tap(2),tap(3)]},
 {name:'seed latch',definition:seedLatch(),route:[tap(0),plant(0,1),tap(1),tap(4),tap(2),tap(3)]},
 {name:'seed open latch',definition:seedLatch(),route:[tap(1),tap(0),plant(0,1),tap(4),tap(2),tap(3)]},
 {name:'seed link',definition:seedLink(),route:[tap(0),plant(0,0),tap(1),tap(4),tap(2)]},
 {name:'seed jam',definition:seedJam(),route:[tap(2),tap(3),tap(4),tap(0),plant(0,1),tap(1),tap(5)]},
 {name:'seed all',definition:seedAll(),route:[tap(1),plant(0,2),tap(0),tap(4),tap(2),tap(3)]},
 {name:'seed well',definition:seedWell(),route:[tap(2),tap(0),tap(1),plant(0,3),tap(6),tap(3),tap(4),tap(5)]}];}
