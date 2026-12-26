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
