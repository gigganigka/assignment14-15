// Execute the actual shipped helper using Web Audio/browser test doubles.
const vm=require('node:vm'),fs=require('node:fs'),assert=require('node:assert/strict'),path=require('node:path');
const source=fs.readFileSync(path.join(__dirname,'../Assets/WebGLTemplates/Coinbound/audio-unlock.js'),'utf8');
const handlers={};let calls=0;
class AudioContext {
 constructor(options){this.options=options;this.state='suspended';}
 resume(){calls++;this.state='running';return Promise.resolve();}
}
const window={AudioContext,addEventListener(name,callback){handlers[name]=callback;}};
vm.runInNewContext(source,{window,Set,Proxy,Reflect,Promise});
(async()=>{
 const a=new window.AudioContext({sampleRate:44100});
 assert(a instanceof AudioContext);assert.equal(a.options.sampleRate,44100);
 assert.equal(calls,0,'No automatic resume or premature fake gesture');
 await handlers.pointerdown();assert.equal(a.state,'running');assert.equal(calls,1);
 await handlers.touchend();assert.equal(calls,1,'Running context is not restarted');
 a.state='interrupted';await handlers.keydown();assert.equal(calls,2,'Interrupted iOS context retries on a genuine gesture');
 a.state='closed';await handlers.pointerdown();assert.equal(calls,2,'Closed context ignored');
 const b=new window.AudioContext();b.resume=()=>{calls++;return Promise.reject(new Error('blocked'));};
 await handlers.pointerdown();assert.equal(calls,3,'A rejected resume does not break page input');
 b.resume=()=>{calls++;throw new Error('interrupted');};await handlers.touchend();assert.equal(calls,4);
 const empty={addEventListener(){}};vm.runInNewContext(source,{window:empty,Set,Proxy,Reflect,Promise});await empty.CoinboundAudio.resume();
 console.log('PASS actual audio-unlock.js: constructor compatibility, gesture-only resume, interruption, rejection, closed/no-context cases. Not a Safari/Unity runtime test.');
})().catch(error=>{console.error(error);process.exitCode=1;});
