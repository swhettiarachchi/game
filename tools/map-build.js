// Fills in cover, checks the map rules, and writes design/map/base_map.json. Run: node tools/map-build.js
const fs=require('fs'),path=require('path');const dir=path.join(__dirname,'../design/map/');
const m=JSON.parse(fs.readFileSync(dir+'base_map.source.json','utf8'));const R=m.rules,B=m.building;
let bad=0;const report=[];const check=(n,ok,d)=>{if(!ok)bad++;report.push(`${ok?'PASS':'FAIL'}  ${n}: ${d}`)};
const rect=(x,z,w,d,h,k)=>({x,z,w,d,h,k});
const solids=m.containers.map(c=>rect(c.x,c.z,c.rot?m.container.width:c.length,c.rot?c.length:m.container.width,m.container.height*(c.stacked?2:1),'container '+c.id));
const bld=rect((B.x[0]+B.x[1])/2,(B.z[0]+B.z[1])/2,B.x[1]-B.x[0],B.z[1]-B.z[0],B.roofY,'building');
const gapR=(a,b)=>{const dx=Math.max(0,Math.abs(a.x-b.x)-(a.w+b.w)/2),dz=Math.max(0,Math.abs(a.z-b.z)-(a.d+b.d)/2);return Math.hypot(dx,dz)-((dx||dz)?0:1)};
const pd=(x,z,r)=>Math.hypot(Math.max(0,Math.abs(x-r.x)-r.w/2),Math.max(0,Math.abs(z-r.z)-r.d/2));
let ov=[];solids.forEach((a,i)=>solids.slice(i+1).forEach(b=>{if(gapR(a,b)<1.2)ov.push(a.k+'/'+b.k)}));
check('Containers do not overlap or pinch (<1.2 m)',!ov.length,ov.join(', ')||'12 containers clear');
const A=m.areas,inA=(a,x,z,p=0)=>x>=a.x[0]+p&&x<=a.x[1]-p&&z>=a.z[0]+p&&z<=a.z[1]-p;
const g=m.fence,H=m.helicopterLanding;const cover=[];const walls=m.perimeterWalls.map(w=>rect(w.x,w.z,w.w,w.d,w.h,w.note));const all=()=>[...solids,...cover];
// The player's first view: the first 18 m from the start towards the fence gap stays open.
const firstView=(()=>{const [x,,z]=m.playerStart,dx=g.gapCentreX-x,dz=g.z-z,l=Math.hypot(dx,dz);return Array.from({length:19},(_,i)=>[x+dx/l*i,z+dz/l*i])})();
const keepClear=(r)=>firstView.some(p=>pd(p[0],p[1],r)<2)||pd(m.playerStart[0],m.playerStart[2],r)<3||pd(g.gapCentreX,g.z,r)<3.5||pd(B.mainDoor.x,B.mainDoor.z,r)<3||pd(B.eastDoor.x+1,B.eastDoor.z,r)<3||pd(H.x,H.z,r)<H.clearRadius||(r.z>116&&r.z<126);
const outdoor=['forest','yard','apron','eastAlley','escape'];
const pts=(st,areas)=>{const o=[];for(const n of areas){const a=A[n];for(let x=a.x[0]+1;x<a.x[1];x+=st)for(let z=a.z[0]+1;z<a.z[1];z+=st)o.push([x,z])}return o};
const hit=(p,q,r)=>{let t0=0,t1=1;const dx=q[0]-p[0],dz=q[1]-p[1];for(const [o,d,lo,hi] of [[p[0],dx,r.x-r.w/2,r.x+r.w/2],[p[1],dz,r.z-r.d/2,r.z+r.d/2]]){if(Math.abs(d)<1e-9){if(o<lo||o>hi)return false}else{let a=(lo-o)/d,b=(hi-o)/d;if(a>b)[a,b]=[b,a];t0=Math.max(t0,a);t1=Math.min(t1,b);if(t0>t1)return false}}return true};
// A sight line exists only at eye height, so only solids taller than 1.7 m block. The chain-link fence does not.
const blockers=()=>[...all().filter(r=>r.h>=1.7),...walls,bld];
const longLines=(st)=>{const bl=blockers(),P=pts(st,outdoor).filter(p=>!bl.some(r=>pd(p[0],p[1],r)===0)),out=[];for(let i=0;i<P.length;i++)for(let j=i+1;j<P.length;j++){const d=Math.hypot(P[i][0]-P[j][0],P[i][1]-P[j][1]);if(d>R.maxSight&&!bl.some(r=>hit(P[i],P[j],r)))out.push([P[i],P[j],d])}return out};
const before=longLines(4);report.push(`INFO  Section 10 alone leaves ${before.length} sampled sight lines over ${R.maxSight} m (longest ${before.reduce((a,b)=>Math.max(a,b[2]),0).toFixed(0)} m); high cover added to fix them`);
const cand=[];for(const n of ['forest','yard','apron','escape'])for(const [x,z] of pts(1,[n]))for(const [w,d] of (n==='forest'?[[6,4],[4,6],[3,3]]:[[5,1.2],[1.2,5],[2.4,1.2]])){const r=rect(x,z,w,d,n==='forest'?3:R.highCover,n==='forest'?'high rock':'high wall');if(x-w/2>=A[n].x[0]&&x+w/2<=A[n].x[1]&&z-d/2>=A[n].z[0]&&z+d/2<=A[n].z[1]&&!keepClear(r)&&!solids.some(s=>{const q=gapR(s,r);return q>=0&&q<1.4}))cand.push(r)}
let lines=before,step=4;for(let guard=0;guard<110;guard++){if(!lines.length){if(step===2)break;step=2;lines=longLines(2);continue}
 const stride=Math.ceil(lines.length/250);let best,bs=0;for(const c of cand){if(cover.some(s=>{const q=gapR(s,c);return q>=0&&q<1.4}))continue;let s=0;for(let i=0;i<lines.length;i+=stride)if(hit(lines[i][0],lines[i][1],c))s++;if(s>bs){bs=s;best=c}}if(!best)break;cover.push(best);lines=lines.filter(l=>!hit(l[0],l[1],best));}
const nh=cover.length;const left=longLines(2);if(process.argv.includes("-v"))for(let i=0;i<left.length;i+=Math.ceil(left.length/12))console.log(JSON.stringify(left[i]));check(`No ground sight line over ${R.maxSight} m`,!left.length,left.length?`${left.length} remain, longest ${left.reduce((a,b)=>Math.max(a,b[2]),0).toFixed(1)} m`:`${nh} high cover pieces, 2 m sampling`);
// Low cover: fill any spot in a fight area further than half the max gap from cover.
for(const n of ['yard','escape']){const a=A[n];for(let k=0;k<200;k++){let w=null,wd=R.coverMaxGap/2+0.6;for(const [x,z] of pts(1,[n])){if(!inA(a,x,z,2))continue;const d=Math.min(...all().map(r=>pd(x,z,r)),n==='escape'?bld&&pd(x,z,bld):1e9);if(d<=wd)continue;const r=rect(x,z,(x+z)%2?2.4:0.8,(x+z)%2?0.8:2.4,R.lowCover,'barrier');if(keepClear(r))continue;w=r;wd=d}if(!w)break;cover.push(w)}
 const far=pts(1,[n]).filter(([x,z])=>inA(a,x,z,2)&&!(n==='escape'&&Math.hypot(x-H.x,z-H.z)<H.clearRadius+4)&&!(n==='escape'&&z<128)&&Math.min(...all().map(r=>pd(x,z,r)))>R.coverMaxGap/2+1.5);
 check(`Cover within reach everywhere in ${n}`,!far.length,far.length?`${far.length} open spots, e.g. ${far[0]}`:`no spot over ${R.coverMaxGap/2+1.5} m from cover`)}
// Walk test on a 0.5 m grid with agent radius; two routes = no single 3 m wide block can cut start from goal.
const S=0.5,X0=-41,Z0=-1,W=164,D=334;const ok=new Uint8Array(W*D),id=(x,z)=>Math.round((z-Z0)/S)*W+Math.round((x-X0)/S);
const obs=[...all(),...walls];for(let i=0;i<W*D;i++){const x=X0+(i%W)*S,z=Z0+Math.floor(i/W)*S;let f=outdoor.some(n=>inA(A[n],x,z,0));if(Math.abs(z-g.z)<R.agentRadius&&Math.abs(x-g.gapCentreX)>g.gapWidth/2-R.agentRadius)f=false;if(f&&obs.some(r=>pd(x,z,r)<R.agentRadius))f=false;if(f&&!inA(A.eastAlley,x,z)&&pd(x,z,bld)<R.agentRadius)f=false;ok[i]=f?1:0}
const flood=(s,block)=>{const seen=new Uint8Array(W*D),q=[id(...s)];if(!ok[q[0]])return seen;seen[q[0]]=1;while(q.length){const i=q.pop(),x=i%W;for(const j of [x>0?i-1:-1,x<W-1?i+1:-1,i-W,i+W])if(j>=0&&j<W*D&&ok[j]&&!seen[j]&&!(block&&block(X0+(j%W)*S,Z0+Math.floor(j/W)*S))){seen[j]=1;q.push(j)}}return seen};
const st=[0,5],door=[B.mainDoor.x,89],east=[B.eastDoor.x+1,B.eastDoor.z];const f1=flood(st);
check('Start reaches main door',f1[id(...door)],'through the fence gap and yard');check('Start reaches east door',f1[id(...east)],'by the east alley');
const f2=flood([10,124]);check('Escape ground reaches helicopter',f2[id(H.x,H.z)],'from the building north side');
let iso=0;for(let i=0;i<W*D;i++)if(ok[i]&&!f1[i]&&!f2[i])iso++;check('No sealed pockets where the player can get stuck',iso===0,iso?`${iso} grid cells`:'all outdoor ground is connected');
const routes=(s,t,zr,xr)=>{const cuts=[];for(let z=zr[0];z<=zr[1];z+=1.5)for(let x=xr[0];x<=xr[1];x+=1.5){if(Math.hypot(x-s[0],z-s[1])<3||Math.hypot(x-t[0],z-t[1])<3)continue;const f=flood(s,(a,b)=>Math.abs(a-x)<1.5&&Math.abs(b-z)<1.5);if(!f[id(...t)])cuts.push([x,z])}return cuts};
let c=routes([-12,37],[-6,86],[42,82],[-33,33]);check('Yard has two routes',!c.length,c.length?'single choke at '+c[0]:'no single 3 m block can close it');
c=routes([10,124],[0,142],[128,138],[-28,28]);check('Escape ground has two routes',!c.length,c.length?'single choke at '+c[0]:'no single 3 m block can close it');
check('Dome and pad fit on the roof without touching',Math.hypot(B.dome.x-B.pad.x,B.dome.z-B.pad.z)>B.dome.radius+B.pad.radius&&B.dome.x-B.dome.radius>=B.x[0]&&B.dome.z+B.dome.radius<=B.z[1]&&B.pad.x+B.pad.radius<=B.x[1]&&B.pad.z-B.pad.radius>=B.z[0],`gap ${(Math.hypot(B.dome.x-B.pad.x,B.dome.z-B.pad.z)-B.dome.radius-B.pad.radius).toFixed(1)} m`);
const r2=v=>Math.round(v*100)/100;m.cover=cover.map((r,i)=>({id:i+1,kind:r.k,x:r2(r.x),z:r2(r.z),w:r.w,d:r.d,h:r.h}));
fs.writeFileSync(dir+'base_map.json',JSON.stringify(m,null,1));
const col={forest:'#dfe6ee',yard:'#cfd6e0',apron:'#c4ccd8',eastAlley:'#c4ccd8',escape:'#d8dfe9'};let s=`<svg xmlns="http://www.w3.org/2000/svg" viewBox="-44 -169 88 173" width="704" height="1384" font-family="sans-serif" font-size="2"><rect x="-44" y="-169" width="88" height="173" fill="#70768b"/>`;
const rr=(x,z,w,d,f)=>`<rect x="${x-w/2}" y="${-(z+d/2)}" width="${w}" height="${d}" fill="${f}"/>`;for(const n in A){const a=A[n];s+=rr((a.x[0]+a.x[1])/2,(a.z[0]+a.z[1])/2,a.x[1]-a.x[0],a.z[1]-a.z[0],col[n])}
s+=rr(bld.x,bld.z,bld.w,bld.d,'#545968')+`<circle cx="${B.dome.x}" cy="${-B.dome.z}" r="5" fill="#eee"/><circle cx="${B.pad.x}" cy="${-B.pad.z}" r="6" fill="none" stroke="#e0b040" stroke-width=".5"/><circle cx="${H.x}" cy="${-H.z}" r="7" fill="none" stroke="#c03030" stroke-width=".5"/>`;
s+=rr((g.x[0]+g.gapCentreX-1.5)/2,g.z,g.gapCentreX-1.5-g.x[0],.4,'#222')+rr((g.x[1]+g.gapCentreX+1.5)/2,g.z,g.x[1]-g.gapCentreX-1.5,.4,'#222');
m.containers.forEach((k,i)=>{const r=solids[i];s+=rr(r.x,r.z,r.w,r.d,k.stacked?'#8a3a30':'#3f5a44')+`<text x="${r.x}" y="${-r.z+.7}" text-anchor="middle" fill="#fff">${k.id}</text>`});walls.forEach(r=>s+=rr(r.x,r.z,r.w,r.d,'#111'));cover.forEach(r=>s+=rr(r.x,r.z,r.w,r.d,r.h>2?'#2f3036':'#b08030'));
s+=`<circle cx="0" cy="-5" r="1" fill="#2060d0"/></svg>`;fs.writeFileSync(dir+'base_map.svg',s);
report.push(`INFO  ${nh} high and ${cover.length-nh} low cover pieces generated`);fs.writeFileSync(dir+'map-check.txt',report.join('\n')+'\n');console.log(report.join('\n'));process.exit(bad?1:0);
