// Our own icon set. Things and people are photos of our own 3D models (Icons action in tools/unity.ps1 writes design/icons/photo).
// Signs are thin and exact, like the marks in a real sight.
// node tools/icons.js  writes design/icons/*.svg, unity/Assets/_Game/UI/Icons/*.png and design/icons/preview.png
const fs=require('fs'),path=require('path'),{execFileSync}=require('child_process');
const root=path.join(__dirname,'..'),src=path.join(root,'design/icons'),out=path.join(root,'unity/Assets/_Game/UI/Icons');
const edge=['C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe','C:/Program Files/Microsoft/Edge/Application/msedge.exe','C:/Program Files/Google/Chrome/Application/chrome.exe'].find(fs.existsSync);
const L=(d,w)=>`<path d="${d}" stroke="#fff" stroke-width="${w}" fill="none" stroke-linecap="butt" stroke-linejoin="miter"/>`;
const F=d=>`<path d="${d}" fill="#fff"/>`;
const C=(x,y,r)=>`<circle cx="${x}" cy="${y}" r="${r}" fill="#fff"/>`;
// A photo with its middle at x, y
const P=(name,x,y,w,h,turn=0)=>`<image href="data:image/png;base64,${fs.readFileSync(path.join(src,'photo',name+'.png')).toString('base64')}" x="${x-w/2}" y="${y-h/2}" width="${w}" height="${h}" transform="rotate(${turn} ${x} ${y})"/>`;
const ticks=[-1,1].flatMap(s=>[13,20].map(d=>`M${48+s*d} 45 V51 M45 ${48+s*d} H51`)).join(' ');
const icons={
 fire:P('round',48,48,96,96,40),
 aim:`<circle cx="48" cy="48" r="31" stroke="#fff" stroke-width="3" fill="none"/>${L('M48 5 V41 M48 55 V91 M5 48 H41 M55 48 H91',2.4)}${L(ticks,2)}${C(48,48,2.6)}`,
 cancel:L('M26 26 L70 70 M70 26 L26 70',5),
 crouch:P('crouch',48,48,90,90),
 stand:P('stand',48,48,92,92),
 jump:P('jump',48,43,84,84)+L('M30 90 H66',2.5),
 reload:P('magazine',48,48,60,60)+L('M27 80 A38 38 0 0 1 27 16',3)+L('M69 16 A38 38 0 0 1 69 80',3)+F('M22 11 L34 11 L30 22 Z')+F('M74 85 L62 85 L66 74 Z'),
 auto:P('round',48,48,58,58)+L('M12 30 V12 H30 M66 12 H84 V30 M84 66 V84 H66 M30 84 H12 V66',3),
 pause:F('M34 24 H41 V72 H34 Z')+F('M55 24 H62 V72 H55 Z'),
 grenade:P('grenade',48,48,86,86),
 sprint:P('sprint',48,48,92,92),
 health:L('M6 52 H28 L36 34 L48 76 L59 18 L68 52 H90',7), // a pulse line. Never a cross
 goal:`<path d="M48 12 L84 48 L48 84 L12 48 Z" stroke="#fff" stroke-width="4" fill="none"/>${F('M48 38 L58 48 L48 58 L38 48 Z')}`,
 layout:L('M48 16 V80 M16 48 H80',3)+F('M48 6 L56 19 H40 Z')+F('M48 90 L56 77 H40 Z')+F('M6 48 L19 40 V56 Z')+F('M90 48 L77 40 V56 Z'),
 arrow:F('M48 10 L70 84 L48 70 L26 84 Z')
};
// Weapon photos for the cards
const wide={rifle:P('card rifle',128,48,256,96),pistol:P('card pistol',128,48,256,96)};
fs.mkdirSync(src,{recursive:true});fs.mkdirSync(out,{recursive:true});
const svg=(b,w)=>`<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 ${w} 96" width="${w*2}" height="192">${b}</svg>`;
const all={...Object.fromEntries(Object.entries(icons).map(([k,b])=>[k,[b,96]])),...Object.fromEntries(Object.entries(wide).map(([k,b])=>['card '+k,[b,256]]))};
const only=process.argv.slice(2);
function shot(html,file,w,h,clear){const tmp=path.join(src,'_page.html');fs.writeFileSync(tmp,html);execFileSync(edge,['--headless=new','--disable-gpu','--hide-scrollbars',clear?'--default-background-color=00000000':'--default-background-color=ff2a3142',`--window-size=${w},${h}`,`--screenshot=${file}`,'file:///'+tmp.replace(/\\/g,'/')],{stdio:'ignore'});fs.unlinkSync(tmp);}
let cells='';
for(const [k,[b,w]] of Object.entries(all)){fs.writeFileSync(path.join(src,k+'.svg'),svg(b,w));
 if(!only.includes('preview'))shot(`<body style="margin:0">${svg(b,w)}`,path.join(out,k+'.png'),w*2<500?600:w*2,192+200,true);
 cells+=`<div style="display:inline-block;margin:14px;text-align:center;font:13px sans-serif;color:#cdd"><div style="width:${w==96?110:230}px;height:110px;border-radius:60px;background:rgba(8,11,16,.55);display:flex;align-items:center;justify-content:center;box-shadow:inset 0 0 0 1.5px rgba(255,255,255,.28)">${svg(b,w).replace(/width="\d+" height="192"/,`height="66"`)}</div>${k}</div>`;}
shot(`<body style="margin:10px;background:linear-gradient(90deg,#39415a,#c9d2e4)">${cells}`,path.join(src,'preview.png'),1130,520,false);
console.log(Object.keys(all).length,'icons');
