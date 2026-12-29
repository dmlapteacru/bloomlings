// node --test tools/rounds/test/repeats.test.mjs — a subject drawn before is found by its title, whatever became of the picture (the owner, 2026-12-28)
import test from 'node:test';import assert from 'node:assert/strict';
import {everShown,repeats} from '../lib.mjs';
const shown=everShown(),of=(subject,id='P9999')=>repeats({id,title:subject,subject},shown).map(o=>o.id);
test('approved, rejected, removed and event pictures are all compared',()=>{const was=new Set(shown.map(o=>o.was.split(' ')[0]));for(const k of ['в','отклонена','удалена','событие'])assert.ok(was.has(k),k);
 assert.ok(of('единорог').includes('P0088'),'approved');assert.ok(of('петушок').includes('P1094'),'another ending');assert.ok(of('губка Боб').includes('P0101'),'removed');assert.ok(of('будка-фонарь на скале').length===0);});
test('a picture is not its own repeat, and every word of the subject must be there',()=>{assert.ok(!of('единорог','P0088').includes('P0088'));assert.deepEqual(of('единорог на самокате'),[]);});
