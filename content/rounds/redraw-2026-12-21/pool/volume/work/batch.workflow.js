export const meta = {
  name: 'pool-volume-batch',
  description: 'Draw free pool pictures in the approved style with volume; a critic for each set, then fixes',
  phases: [{ title: 'Draw' }, { title: 'Critic' }, { title: 'Fix' }],
}
const V='/tmp/claude-0/s/053257380659/scratchpad/mem/volume'
const C={type:'object',required:['pictures'],properties:{pictures:{type:'array',items:{type:'object',required:['code','names','volume','reads','fixes'],properties:{code:{type:'string'},names:{type:'string'},volume:{type:'integer',minimum:1,maximum:5},reads:{type:'integer',minimum:1,maximum:5},fixes:{type:'string'}}}}}}
const D={type:'object',required:['pictures'],properties:{pictures:{type:'array',items:{type:'object',required:['code','line','volume','reads','note'],properties:{code:{type:'string'},line:{type:'string',description:"save()'s line"},volume:{type:'number'},reads:{type:'number'},note:{type:'string',description:'one short sentence in Russian: what the picture shows now; and anything that differs from the title or subject'}}}}}}
const base=`Work ONLY in ${V} (never touch the repository, no git, no other folder). Read ${V}/STYLE.md first and follow it, look at ${V}/ex/approved.png (the look the owner approved) and read ${V}/ex/m1158.py or m1145.py as a worked example, then ${V}/vox.py (its docstrings). Do not change vox.py, paint.py, sheet.py, STYLE.md or pictures that are not in your list; helpers of your own go into files named after your set. The machine's four cores are shared by many artists: one script at a time, no loops of renders in the background, OMP_NUM_THREADS=1.`
const S=args.sets
const res=await pipeline(S,
 s=>agent(`You draw level pictures for the mobile puzzle game Bloomlings as an experienced pixel artist.
${base}

Your pictures (scripts pics/<code>.py, results pics/<code>.json through run() or save()) are listed in ${V}/set-${s.k}.md: code, size class, title, subject, what blind readers saw in the old picture and its flaws. Look at the old ones and at your work with: python3 sheet.py sheet-${s.k}.png ${s.codes.join(' ')}
Take each through the whole way: idea, model (look at hi), light, base, then the retouching by hand, looking at the sheet after each round; at least two rounds of looking and correcting a picture. Rebuild the sheet at the end.
Return the four results.`,{label:`draw ${s.k}`,phase:'Draw',schema:D}),
 (r,s)=>agent(`You are a demanding art director for a mobile puzzle game; you see these level pictures for the first time. The owner rejected an earlier style as "flat" and approved the one in ${V}/ex/approved.png (Read it first: that is the bar for volume, light and readability). Then Read ${V}/sheet-${s.k}.png: a row a picture: the old one | the new one | the new one at phone size | the smooth model. If a new picture's json is newer than the sheet, rebuild it: cd ${V} && python3 sheet.py sheet-${s.k}.png ${s.codes.join(' ')}
Before you read ${V}/set-${s.k}.md (titles and subjects), write down what a stranger would say each new picture shows (names). Then judge each against its title: volume (1-5: a round, solid, lit object seen in space, as good as the approved ones), reads (1-5: a stranger names it at once at phone size), and give concrete fixes with places (column, row from 0, or the part), most important first, at most five; "none" only for a clear 5 and 5. Watch for: flat frontal views, a face that looks wrong, merged parts, lone cells, ragged outlines, muddles of tones, likeness to a known film or game character, a subject far smaller than the grid. Do not change any file but the sheet.`,{label:`critic ${s.k}`,phase:'Critic',schema:C}).then(c=>({r,c}),()=>({r,c:null})),
 (x,s)=>x.c?agent(`You correct level pictures for the mobile puzzle game Bloomlings as an experienced pixel artist.
${base}

Four pictures of set ${s.k} (${s.codes.join(', ')}) are drawn already: scripts pics/<code>.py, results pics/<code>.json, sheet sheet-${s.k}.png, their titles and subjects in ${V}/set-${s.k}.md. An art director who saw them fresh says:
${JSON.stringify(x.c.pictures)}

Look at the sheet, read the scripts, and carry the fixes out with your own eye (where a fix would make a picture worse, do better instead). A picture with volume or reading at 3 or less may be rebuilt from its model on. Keep every picture inside the limits. After each round rebuild the sheet and look; stop when each is a clear 4-5 for both. Return the four results as they are now.`,{label:`fix ${s.k}`,phase:'Fix',schema:D}).then(f=>({k:s.k,critic:x.c.pictures,done:f?f.pictures:null,first:x.r?x.r.pictures:null})):({k:s.k,critic:null,done:x.r?x.r.pictures:null}))
return res