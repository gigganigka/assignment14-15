const vm=require('node:vm'),fs=require('node:fs'),path=require('node:path'),assert=require('node:assert/strict');
const html=fs.readFileSync(path.join(__dirname,'../Assets/WebGLTemplates/Coinbound/index.html'),'utf8');
const source=[...html.matchAll(/<script>([\s\S]*?)<\/script>/g)].map(x=>x[1]).join('\n');
function fixture(reject=false){
 const ids={};let loader,resumes=0;const messages=[];
 for(const id of ['play','status','progress','unity-canvas','gate'])ids[id]={style:{},hidden:false,disabled:false,focus(){},addEventListener(){}};
 const window={devicePixelRatio:3,CoinboundAudio:{resume(){resumes++;return Promise.resolve();}}};
 const instance={SendMessage(...args){messages.push(args);}};
 const context={window,document:{getElementById:id=>ids[id],createElement:()=>({}),body:{appendChild:s=>loader=s}},location:{reload(){}},Math,Promise,createUnityInstance:()=>reject?Promise.reject(Error('load failed')):Promise.resolve(instance)};
 vm.runInNewContext(source,context);return {ids,window,messages,get loader(){return loader},get resumes(){return resumes}};
}
(async()=>{
 const f=fixture();f.ids.play.onclick();assert(f.ids.play.hidden);assert.notEqual(f.ids.gate.style.display,'none');assert.equal(f.resumes,0);
 await f.loader.onload();await Promise.resolve();assert.equal(f.ids.play.textContent,'START WITH SOUND');assert(!f.ids.play.hidden);assert.notEqual(f.ids.gate.style.display,'none');assert.equal(f.resumes,0,'Async load cannot impersonate a user gesture');
 f.ids.play.onclick();assert.equal(f.resumes,1);assert.equal(f.ids.gate.style.display,'none');assert.equal(JSON.stringify(f.messages),JSON.stringify([['SoundPass','ResumeFromGesture']]));
 const bad=fixture(true);bad.ids.play.onclick();await bad.loader.onload();await Promise.resolve();await Promise.resolve();assert.equal(bad.ids.play.textContent,'RELOAD');assert.notEqual(bad.ids.gate.style.display,'none');
 console.log('PASS actual Web template: load gate, second explicit gesture, Unity resume message and load-error recovery. Not a Safari/Unity runtime test.');
})().catch(e=>{console.error(e);process.exitCode=1;});
