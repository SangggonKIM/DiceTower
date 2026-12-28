// 증강 카드 8종의 앞면(96x136)과 되풀이 동작 시트, 카드 뒷면, NEW! 딱지, 받기 버튼: node Tools/Art/augment-cards.mjs <출력 폴더>
// 동작은 t(0~1)로 한 바퀴 돌고, t = 0이면 멈춘 카드 그림과 똑같다. 새 움직임도 t = 0에서 0이 되는 식만 쓴다.
import path from 'node:path';
import fs from 'node:fs';
import { writeRgba } from './pixel-canvas.mjs';

const out=process.argv[2];
const FRAMES=16,SHEET_COLUMNS=4;
let t=0;
// 한 바퀴에 n번 흔들린다. ph는 시작 시점.
const sway=(amp,ph=0,n=1)=>amp*(Math.sin((t*n+ph)*2*Math.PI)-Math.sin(ph*2*Math.PI));
const turn=(n=1)=>t*n*2*Math.PI;
// at 언저리의 짧은 순간에만 0에서 1로 솟는다.
const bump=(at,width)=>{const d=Math.abs(t-at)/width;return d<1?Math.cos(d*Math.PI/2)**2:0};
const twinkle=i=>bump(.2+((i*37)%60)/100,.14);
const W=96,H=136,hex=c=>[1,3,5].map(i=>parseInt(c.slice(i,i+2),16)),B4=[0,8,2,10,12,4,14,6,3,11,1,9,15,7,13,5];
const R=(...c)=>c.map(hex);
const red=R('#2a0714','#5e0d22','#a31c33','#df3a44','#ff7f70','#ffd0b0'),blue=R('#0c1236','#1a2f78','#2857b8','#3d8df0','#8fd0ff','#eefaff'),gold=R('#38180c','#7a3c0e','#c07a18','#f0a52a','#ffd84a','#fff6c0'),grn=R('#071f1a','#0f4028','#1f7a35','#4fbb48','#a8ee78','#f0ffc8'),vio=R('#1a0c34','#35205a','#5b36a0','#8a50dc','#c79bff','#f4e6ff'),wht=R('#33204d','#6d5a92','#b6a5d0','#dcd0ec','#f3ecfb','#ffffff'),sun=R('#3a1048','#8a1f5c','#e0484c','#ff8a3c','#ffc84c','#fff2a8');
const pick=(r,t,x,y)=>{const v=Math.max(0,Math.min(.9999,t))*(r.length-1),i=Math.floor(v);return r[v-i>(B4[(y&3)*4+(x&3)]+.5)/16?i+1:i]};
const mk=()=>Array(W*H).fill(null),rnd=s=>()=>(s=Math.imul(s^s>>>15,2246822519)+0x9e3779b9|0,((s^s>>>13)>>>0)/4294967296);
class A{constructor(){this.p=mk();this.L=this.p}
 set(x,y,c){x=Math.round(x);y=Math.round(y);if(x>=0&&y>=0&&x<W&&y<H&&c)this.L[y*W+x]=c}
 bg(f){for(let y=0;y<H;y++)for(let x=0;x<W;x++)this.set(x,y,f(x,y))}
 rect(x,y,w,h,c){for(let j=0;j<h;j++)for(let i=0;i<w;i++)this.set(x+i,y+j,typeof c==='function'?c(x+i,y+j,i/w,j/h):c)}
 area(x0,y0,x1,y1,f){for(let y=Math.floor(y0);y<=y1;y++)for(let x=Math.floor(x0);x<=x1;x++)this.set(x,y,f(x,y))}
 poly(P,c){const ys=P.map(p=>p[1]);for(let y=Math.floor(Math.min(...ys));y<=Math.max(...ys);y++){const X=[];P.forEach((a,i)=>{const b=P[(i+1)%P.length];if((a[1]<=y+.5)!==(b[1]<=y+.5))X.push(a[0]+(y+.5-a[1])/(b[1]-a[1])*(b[0]-a[0]))});X.sort((a,b)=>a-b);for(let k=0;k+1<X.length;k+=2)for(let x=Math.ceil(X[k]-.5);x<X[k+1]-.5;x++)this.set(x,y,typeof c==='function'?c(x,y):c)}}
 disc(cx,cy,r,c,ry=r){this.area(cx-r,cy-ry,cx+r,cy+ry,(x,y)=>((x-cx)/r)**2+((y-cy)/ry)**2<=1?(typeof c==='function'?c(x,y):c):null)}
 // shaded capsule, used for fingers and arrows
 cap(x1,y1,x2,y2,r1,r2,ramp){const m=Math.max(r1,r2)+1;this.area(Math.min(x1,x2)-m,Math.min(y1,y2)-m,Math.max(x1,x2)+m,Math.max(y1,y2)+m,(x,y)=>{const dx=x2-x1,dy=y2-y1,t=Math.max(0,Math.min(1,((x-x1)*dx+(y-y1)*dy)/(dx*dx+dy*dy||1))),r=r1+(r2-r1)*t,u=(x-x1-dx*t)/r,v=(y-y1-dy*t)/r;return u*u+v*v<=1?pick(ramp,.62-.28*u-.36*v,x,y):null})}
 // f가 그린 것을 통째로 dy만큼 내려서 얹는다.
 lift(dy,f){const old=this.L,l=mk();this.L=l;f();this.L=old;l.forEach((c,i)=>{if(c)this.set(i%W,(i/W|0)+dy,c)})}
 layer(ol,f){const old=this.L,l=mk();this.L=l;f();this.L=old;for(let y=0;y<H;y++)for(let x=0;x<W;x++){const i=y*W+x;if(l[i])old[i]=l[i];else if(ol&&((x&&l[i-1])||(x<W-1&&l[i+1])||(y&&l[i-W])||(y<H-1&&l[i+W])))old[i]=ol}}
 // orthographic die: [front, top, right] values, angles in radians
 die(cx,cy,s,[yaw,pitch,roll],[f,t,r],ramp=wht,pip=[42,14,40],ol=ramp[0],shade){pitch=-pitch;const c=Math.cos,n=Math.sin,rot=([x,y,z])=>{let a=x*c(yaw)+z*n(yaw),b=-x*n(yaw)+z*c(yaw);x=a;z=b;a=y*c(pitch)-z*n(pitch);b=y*n(pitch)+z*c(pitch);y=a;z=b;return[x*c(roll)-y*n(roll),x*n(roll)+y*c(roll),z]};
  const X=[1,0,0],Y=[0,1,0],Z=[0,0,1],g=v=>v.map(q=>-q),F=[[Z,X,Y,f],[g(Z),g(X),Y,7-f],[g(Y),X,Z,t],[Y,X,g(Z),7-t],[X,g(Z),Y,r],[g(X),Z,Y,7-r]];
  const PP={1:[[0,0]],2:[[-1,-1],[1,1]],3:[[-1,-1],[0,0],[1,1]],4:[[-1,-1],[1,-1],[-1,1],[1,1]],5:[[-1,-1],[1,-1],[0,0],[-1,1],[1,1]],6:[[-1,-1],[1,-1],[-1,0],[1,0],[-1,1],[1,1]]};
  this.layer(ol,()=>{for(const[N,U,V,v]of F){const m=rot(N);if(m[2]<=.03)continue;const u=rot(U),w=rot(V),D=u[0]*w[1]-u[1]*w[0],lit=.62-.4*m[1]-.22*m[0]+.12*m[2],q=s*1.8;this.area(cx-q,cy-q,cx+q,cy+q,(x,y)=>{const dx=(x-cx)/s-m[0],dy=(y-cy)/s-m[1],a=(dx*w[1]-dy*w[0])/D,b=(u[0]*dy-u[1]*dx)/D;if(Math.abs(a)>1||Math.abs(b)>1)return null;const rr=v===1?.3:.2;for(const[i,j]of PP[v])if((a-i*.5)**2+(b-j*.5)**2<rr*rr)return v===1&&ramp===wht?(((a+.08)**2+(b+.08)**2<.03)?red[4]:red[3]):pip;const e=1-Math.max(Math.abs(a),Math.abs(b));let T=lit+(a+b)*-.06;if(e<2.1/s)T+=(a+b<0)?.2:-.16;const RR=shade?shade(x,y,ramp):ramp;if(RR!==wht&&pip[0]===255)T=.12+T*.66;return pick(RR,Math.min(.97,Math.max(.16,T)),x,y)})}})}
 spark(x,y,r,c=[255,250,214]){for(let i=-r;i<=r;i++){this.set(x+i,y,c);this.set(x,y+i,c)}if(r>2)for(const[a,b]of[[1,1],[1,-1],[-1,1],[-1,-1]])this.set(x+a,y+b,c);this.set(x,y,[255,255,255])}
}
const G={A:'0e11111f111111',B:'1e11111e11111e',C:'0e11101010110e',D:'1e11111111111e',E:'1f10101e10101f',F:'1f10101e101010',G:'0e11101713110f',H:'1111111f111111',I:'0e04040404040e',K:'11121418141211',L:'1010101010101f',M:'111b1515111111',N:'11191513111111',O:'0e11111111110e',P:'1e11111e101010',R:'1e11111e141211',S:'0f10100e01011e',T:'1f040404040404',U:'1111111111110e',V:'11111111110a04',W:'11111115151b11',X:'11110a040a1111',Y:'11110a04040404','+':'0004041f040400',' ':'00000000000000'};
function name(a,s,ramp){const w=s.length*7-1,x0=Math.round((W-w)/2),y0=117;a.layer(ramp[0],()=>a.area(5,113,90,128,(x,y)=>pick(ramp,y<114?.7:y>126?.18:.3,x,y)));a.layer(ramp[0],()=>[...s].forEach((c,i)=>{const g=G[c];for(let y=0;y<7;y++)for(let x=0;x<5;x++)if(parseInt(g.substr(y*2,2),16)>>(4-x)&1){a.set(x0+i*7+x,y0+y,y<3?[255,255,255]:ramp[5]);a.set(x0+i*7+x+1,y0+y,y<3?[255,255,255]:ramp[5])}}))}
// MIDAS의 손. a~e 살, p~s 금으로 변한 손톱, U~W 소매 끝, x~z 소매.
const goldLit=[gold[1],gold[3],gold[4],gold[5],gold[5],[255,255,255]],skin=R('#b8522c','#ea8850','#f6b87a','#fcdfa8','#fff6dc');
const handInk={a:skin[0],b:skin[1],c:skin[2],d:skin[3],e:skin[4],p:gold[2],q:gold[3],r:gold[4],s:gold[5],U:wht[3],V:wht[4],W:wht[5],x:red[1],y:red[2],z:red[3]};
const midasHand=[
'.........................WWWWWWWWWWWW.zzzzzzzyzyyx',
'..........................WWWWWWWWWWVW.zzyyzzyyyyy',
'...........................WWWWWWWWWWWW.zzzzzzyyyy',
'............................WWWWWWWWWWVW.zzyyzzyyy',
'.............................WWWWWWWWWWWV.zzzzzyyy',
'...........................ee.WWWWWWVWVWVV.yyyyzyy',
'..........................eeee.VWWWWWWWWWVV.zzyyzy',
'.........................eeeeed.WWWWWWVWVWVU.yyyyz',
'....................aaaaeeeeeeed.WWWWWWWWWWVV.zzyy',
'...................aeeeeeeeeeeddd.VWVWVWVWVWVU.yyy',
'..................aeeeeeeeeeeddddc.VWWWVWVWVWVU.yy',
'.................aeeeeeeeeeeedddddd.VWWWWWWVWVVU.y',
'................aeeeeeeeeeeedddddcdc.WWWWVWVWVWVU',
'...............aeeeeeeeeeeeedddddcccc.VWWWWWWVVVVU',
'..............aeeeeeeeeeeeeddddcdccbcb.UWVWVWVVVVU',
'.............aeeeedeeeeeeeeddddcccbcbbb.UVVVVVVVVU',
'............aeeeddeeeeeeeedddddccccccbbb.UVWWVWVVU',
'...........aeeddddeeeedddddddcccccccbbbba.UWVVVVVU',
'..........beeeddeeeeeedddddcdccccccbbbbaba.UWVVVVU',
'.........aeeeddbbeeedddcccdcccccccbbbbaaaa...VVVVU',
'.........aeedcaeeeeedddccbdccccccbcbbaaaa....UVVVU',
'........aeeddaeeeeeddcccbbccccbcbbbaaaaaa.....UUUU',
'........aeeddaeeeedddccbbacccccbcbbaaaaaa......UU',
'.......aeeddcbeeeeddcccbaaccccbbbbabaaacca',
'.......aeedcaeeeeddccccbbccccbcbbbbabaaccba',
'.......aeddcaeeeeddcbcbbacbcbbbbabaaaaccbba',
'......aeedcaeeeedddccbbabbcbcbbabaaaacbccba',
'......aeddcaeeeddcccbbbbbbbbbbabaaaabbccbba',
'.....aeddccbeedddccbbbbacbcbbababaabaccccba',
'......adccaeeeddccbbaaabbbbbababaabbacccbba',
'......accbaeeddccbbabacbbbbabbbaabbbaccbcba',
'.......aaaeeeddcbbaaadccabaaaaacbcbbaccccba',
'.........aeeeddccbbaadddcccbbadccccbaccccba',
'........aeeeeedcbbaaddddcccbaaccccbbacccbba',
'........aeeeeddcbbbaedddcccbbadcccbbaccbcba',
'........aeeeddccabaeeedcccbbadccbcbbacbbaba',
'.......aeeeddccccaaeeedccbcbaddccbcbabcbba',
'.......aeeddccbbaaaeeedcccbbaddcccbbaaaaa',
'.......aeedcbbbabaaeeddcccbbaddccbbaaaaa',
'......aeeddccbbaa.aeeddcccbbadccbbaa',
'......aeeddccbba..addddccbbbaccbbaaa',
'.....aeeedccbbaa...dccccbbabacbbaaa',
'.....aeedccbbaaa...adccbbaaa.aaaa',
'.....aeddccbaaa.....acbbaaa....a',
'....aeeddccbba.......abaaa',
'....psssccbbpp',
'....psssrqqpp',
'...rqsrrqqppp',
'...rrrrqrqqp',
'..rrssqqqqpp',
'..rrssqqqpp',
'..rrssqqqqp',
'.rrrrqrqqq',
'..rrqqqqq',
'..rrrqqqq',
'...rqqqq',
'.....q'];
const D=Math.hypot,cards={
'ODD RUSH':[red,a=>{const vx=76,vy=16;a.bg((x,y)=>{const an=Math.atan2(y-vy,x-vx),d=D(x-vx,y-vy),k=Math.sin(an*23+turn())+Math.sin(an*41+1-turn())*.7;return pick(red,.92-d/125+(k>.7?.2:k<-.6?-.14:0),x,y)});a.disc(vx,vy,11+sway(1.2),(x,y)=>pick(sun,1.1+sway(.12)-D(x-vx,y-vy)/22,x,y));
 const tr=(x,y,s,q)=>{for(let i=0;i<9;i++){const o=(i-4)/4*s*1.05,L=.35+((i*37)%11)/20+sway(.13,i*.31,2),ax=x+o*.75,ay=y+o*.62-Math.abs(o)*.1;a.poly([[ax-1.8,ay-1.8],[ax+1.8,ay+1.8],[ax+(vx-ax)*L,ay+(vy-ay)*L]],(X,Y)=>pick(sun,1-D(X-x,Y-y)/q,X,Y))}};
 const d1=sway(2,.5),d2=sway(2.4,.8),d3=sway(2,.15);tr(70+d1*.6,46-d1,9,46);a.die(70+d1*.6,46-d1,8,[.7+sway(.12),.5,.5+sway(.1,.3)],[1,3,2],red,[255,255,255]);tr(24-d2*.4,50+d2,11,70);a.die(24-d2*.4,52+d2,11,[-.5+sway(.14,.2),.45,-.35+sway(.1)],[5,1,3],red,[255,255,255]);tr(52,86+d3,20,100);a.die(51,87+d3,19,[.55+sway(.1),.5+sway(.06,.25),.18+sway(.05)],[3,5,6],red,[255,255,255]);const r=rnd(5);for(let i=0;i<34;i++){const x=r()*96,y=r()*112,q=D(x-vx,y-vy)||1,m=t*18;const fx=x+(x-vx)/q*m,fy=y+(y-vy)/q*m;if(bump(.55+(i%9)/22,.1)<.2)a.set(t<.8?fx:x,t<.8?fy:y,sun[4+(i&1)])}}],
'EVEN FLOW':[blue,a=>{a.bg((x,y)=>pick(blue,.08+y/210,x,y));const r=rnd(8);for(let i=0;i<40;i++){const x=r()*96,y=r()*60;a.set(x,y,twinkle(i)>.5?blue[1]:blue[3+(i%3)])};a.disc(74,26,16,(x,y)=>pick(blue,1.02-D(x-69,y-21)/56,x,y));for(const[x,y,q]of[[80,31,3],[69,33,2],[80,20,2]])a.disc(x,y,q,blue[4]);
 for(let k=0;k<3;k++)a.area(0,54,95,112,(x,y)=>{const h=62+k*7+Math.sin(x/9+k*2+turn())*3;return y>h?pick(blue,y<h+2?.8:.42-k*.06+Math.sin(x/5+y/3)*.07,x,y):null});
 // great curling wave
 const hole=(x,y)=>D((x-61)/33,(y-76)/31);a.layer(blue[0],()=>a.area(0,24,95,112,(x,y)=>D((x-30)/49,(y-80)/50)<1&&hole(x,y)>1?pick(blue,.5+Math.sin((hole(x,y)-x/90)*17-turn())*.2-(y-40)/300,x,y):null));
 for(let i=0;i<=17;i++){const t=-2.45+i*.137,x=30+49*Math.cos(t),y=80+50*Math.sin(t),q=3.4+(i%3)*.9+(i>12?1:0)+sway(.8,i*.17);a.layer(blue[2],()=>a.disc(x,y,q,(X,Y)=>pick(blue,1.05-(Y-y+q)/(q*8),X,Y)))}
 for(let i=0;i<5;i++)a.layer(blue[2],()=>a.disc(74-i*4+sway(1.4,i*.2),61+(i%2)*4-i+sway(1.6,i*.27),2.6-i*.25,blue[5]));for(let i=0;i<30;i++){const x=58+r()*36,y=44+r()*34;a.set(x+sway(2,i*.13),y+sway(3,i*.29),blue[5])};
 a.die(56,80+sway(2.2),15,[.5+sway(.08,.3),.5,-.2+sway(.09,.2)],[4,2,1],blue,[255,255,255]);
 a.area(0,84,95,112,(x,y)=>{const h=95+Math.sin(x/7+turn())*3;return y>h?pick(blue,y<h+2?1:.5+Math.sin(x/4+y*.8+turn())*.13-(y-h)/90,x,y):null});a.die(82,92+sway(2,.35),9,[-.45,.5,.2+sway(.14,.1)],[6,4,2],blue,[255,255,255]);a.die(22,96+sway(2,.6),10,[.5,.5,-.15+sway(.14,.5)],[2,6,3],blue,[255,255,255]);a.area(0,96,95,112,(x,y)=>{const h=104+Math.sin(x/6+2-turn())*2.4;return y>h?pick(blue,y<h+2?1:.62+Math.sin(x/3+y)*.12,x,y):null})}],
'LUCKY SIX':[grn,a=>{const cx=48,cy=60;a.bg((x,y)=>{const an=Math.atan2(y-cy,x-cx);return pick(grn,.62-D(x-cx,y-cy)/150+(Math.sin(an*12+turn())>0?.12:-.1),x,y)});
 const clo=(x,y,s,spin)=>{a.layer(grn[0],()=>a.cap(x,y,x+s*.8,y+s*2.2,.9,.9,grn.slice(1,4)));for(let i=0;i<4;i++){const q=spin+i*Math.PI/2,ux=Math.cos(q),uy=Math.sin(q);a.layer(grn[0],()=>{a.area(x-s*2,y-s*2,x+s*2,y+s*2,(X,Y)=>{const p=((X-x)*ux+(Y-y)*uy)/s,o=Math.abs(-(X-x)*uy+(Y-y)*ux)/s;const lobe=(p-1.08)**2+(o-.4)**2<.2,tip=p>.12&&p<1.1&&o<p*.74;return lobe||tip?pick(grn,o<.09&&p<1.1?.45:.86-(X-x+Y-y)/(s*8),X,Y):null})})}};
 for(const[x,y,s,z]of[[17,19,8,.8],[79,18,7.5,.6],[16,98,8,.6],[80,98,8,.95],[48,11,5,.8],[48,104,5,.7]])clo(x,y,s,z+sway(.16,x*.013));
 const ring=front=>a.layer(grn[0],()=>{a.area(2,18,93,102,(x,y)=>{const u=(x-cx)*.97+(y-cy)*.26,v=(y-cy)*.97-(x-cx)*.26,d=D(u/36,v/15),an=Math.atan2(v/15,u/36);if(d<.84||d>1.08||(v>0)!==front||(an>.02&&an<.5))return null;const run=t>0&&t<1?Math.cos((an-turn()-.5)/2)**24:0;return pick(gold,(front?.95-(d-.84)*1.4:.55)+run*.45,x,y)});if(front)a.poly([[72,64],[89,72],[88,53]],(x,y)=>pick(gold,.9-(y-58)/50,x,y))});
 ring(false);a.die(cx,cy+sway(1.6),22,[.5+sway(.17,.1),.72+sway(.07,.4),-.1+sway(.09)],[5,6,3],wht,grn[2],grn[0]);ring(true);a.spark(24,38,Math.round(4-3*bump(.3,.25)));a.spark(73,34,Math.round(3-2*bump(.55,.25)+sway(.6)));a.spark(30,88,Math.round(2+2*bump(.8,.18)))}],
'YACHT CLUB':[sun,a=>{const sea=Math.round(sway(1.8));a.bg((x,y)=>pick(sun,.1+y/88,x,y));a.disc(56,52,31,(x,y)=>y>44&&(y-44)%7<(y-40)/11?null:pick(sun,1.15-(y-20)/110,x,y));for(const[x,y,w]of[[6,16,26],[62,11,28],[2,32,15],[78,30,17]]){const m=Math.round(sway(2.2,w*.07));a.rect(x+4+m,y-2,w-9,2,sun[3]);a.rect(x+m,y,w,2,sun[2])}
 a.area(0,76,95,112,(x,y)=>pick(blue,.3+(112-y)/150+Math.sin(x*.5+y*1.7+turn())*.09,x,y));for(let y=77;y<112;y++){const w=(y-70)*.55;for(let x=56-w;x<56+w;x++)if(Math.sin(x*.9+y*2.3+turn(2))>.1)a.set(x,y,pick(sun,.95-(y-76)/90,Math.round(x),y))}
 for(const[x,y]of[[16,46],[25,41],[84,48]]){const f=sway(3,x*.05,2),b=y+sway(1.5,x*.03);a.poly([[x-5,b-3+f],[x,b],[x+5,b-3+f],[x,b+2]],sun[0])}
 a.lift(sea,()=>{ a.layer(sun[0],()=>{a.rect(42,12,2,76,gold[2]);a.poly([[45,14],[45,72],[83,72]],(x,y)=>pick(wht,.98-(x-45)/70-(((y-14)%15)<1?.3:0),x,y));a.poly([[41,20],[41,72],[14,72]],(x,y)=>pick(red,.82-(41-x)/60,x,y));a.poly([[44,6],[44,13],[56,9+sway(1.8,0,2)]],red[3])});
 for(const[i,j]of[[0,0],[1,0],[0,1],[1,1],[.5,.5]])a.disc(50.5+i*13,48+j*17,2.6,red[3]);
 for(let i=0;i<5;i++)a.die(23+i*12.4,81,5.2,[.38,.35,0],[5,5,5],wht);
 a.layer(sun[0],()=>a.poly([[5,87],[92,87],[80,103],[18,103]],(x,y)=>pick(gold,y<89?1:y>97&&y<100?.05:.78-(y-88)/36,x,y)));for(let i=0;i<5;i++)a.disc(30+i*9,93,1.4,gold[0]);});
 a.area(0,99,95,112,(x,y)=>{const h=103+Math.sin(x/5+turn())*2;return y>h?pick(blue,y<h+2?1:.6+Math.sin(x/3+y)*.12,x,y):null})}],
'FULL HOUSE':[vio,a=>{a.bg((x,y)=>pick(vio,.06+y/170,x,y));const r=rnd(21);for(let i=0;i<46;i++){const x=r()*96,y=r()*58;a.set(x,y,twinkle(i)>.5?vio[2]:wht[3+(i%3)])};a.disc(17,20,10,(x,y)=>D(x-21,y-17)<8?null:pick(gold,1-(y-10)/60,x,y));for(let n=-1;n<5;n++){const i=n+t;if(i>=0)a.disc(76+Math.sin(i*1.4)*4+i,24-i*5,(3+i*.8)*(i>4?5-i:1),(x,y)=>pick(vio,.62-i*.07,x,y));else if(t>0)a.disc(76,29-5*t,3*t,(x,y)=>pick(vio,.62,x,y))};
 a.poly([[0,92],[25,84],[70,84],[95,92],[95,112],[0,112]],(x,y)=>pick(grn,.42-(y-84)/90,x,y));a.poly([[39,96],[57,96],[68,112],[26,112]],(x,y)=>pick(gold,.75-(y-96)/60,x,y));
 a.layer(vio[0],()=>{a.rect(70,27,9,20,(x,y)=>pick(red,x<73?.62:.35,x,y));a.rect(68,25,13,3,red[2])});
 a.layer(vio[0],()=>a.rect(13,54,70,46,(x,y)=>pick(gold,(y%6===0?.62:.93)-(x-13)/170,x,y)));
 a.layer(vio[0],()=>a.poly([[48,18],[91,56],[5,56]],(x,y)=>pick(red,((y-18)%6===5?.34:.68)-(x-48)/190,x,y)));a.layer(vio[0],()=>a.rect(4,55,88,4,red[4]));a.layer(vio[0],()=>{a.disc(48,41,6,gold[4])});a.spark(48,41,Math.round(3+sway(1.4)),[255,255,255]);
 for(const x of[25,48,71])a.die(x,69-Math.round(2.4*bump(.2+(x-25)/230,.13)),8,[0,0,0],[3,3,3],red,[255,255,255]);for(const x of[26,70])a.die(x,90-Math.round(2.4*bump(.6+(x-26)/300,.13)),8,[0,0,0],[5,5,5],blue,[255,255,255]);
 a.layer(vio[0],()=>a.rect(41,82,14,18,(x,y)=>pick(gold,.42-(x-41)/60,x,y)));a.disc(52,92,1,gold[5]);for(const[x,y]of[[8,101],[88,101],[15,106],[82,107]])a.layer(grn[0],()=>{const m=sway(1.2,x*.01);a.disc(x+m,y,6,(X,Y)=>pick(grn,.65-(X-x-m+Y-y)/24,X,Y))})}],
'STRAIGHT':[vio,a=>{const C=[gold,red,vio,blue,grn];a.bg((x,y)=>{const b=Math.sin((x+y*1.1)/9-turn());return pick([hex('#080818'),hex('#141438'),hex('#25205c'),hex('#41307c')],.75-y/190+(b>.3?.14:0),x,y)});const r=rnd(3);for(let i=0;i<36;i++){const x=r()*70,y=r()*60;a.set(x,y,twinkle(i)>.5?vio[1]:wht[2+(i%4)])};for(let i=0;i<9;i++){const h=14+r()*26;a.rect(i*11,112-h,10,h,(x,y)=>(x%3===1&&y%4===1&&r()>.45)?gold[3]:hex('#10102c'))}
 for(let i=0;i<5;i++){const x=5+i*17-(i>3?1:0),y=88-i*14-Math.round(5*bump(.12+i*.12,.13)),c=C[i];a.layer(c[0],()=>{a.rect(x,y,16,114-y,(X,Y)=>pick(c,(X-x<2?.85:X-x>13?.3:.56)-(Y-y)/260,X,Y));a.poly([[x,y],[x+4,y-4],[x+19,y-4],[x+16,y]],(X,Y)=>pick(c,.92,X,Y))});a.die(x+8,y+9,6,[0,0,0],[i+1,1,1],wht,[36,18,44],c[0])}
 a.layer(grn[0],()=>{const P=[[4,70],[24,55],[40,42],[56,31],[72,22]];for(let i=0;i<4;i++){const b=bump(.14+i*.13,.14);a.cap(...P[i],...P[i+1],2.6+i*.5+b,3+i*.5+b,grn.slice(b>.45?3:2))}const h=2.4*bump(.68,.16);a.poly([[62,11-h],[88+h,8-h],[82+h*.5,34]],(x,y)=>pick(grn,1+h*.12-(x-63)/60,x,y))});a.spark(20,28,Math.round(3-2*bump(.35,.2)));a.spark(48,14,Math.round(2+2*bump(.72,.2)))}],
'GROUP UP':[vio,a=>{a.bg((x,y)=>pick(vio,.12+(y/220),x,y));for(const[x0,s]of[[8,1],[88,-1],[48,0]])a.area(0,0,95,96,(x,y)=>Math.abs(x-x0-(s*.42+sway(.14,x0*.004))*y)<3+y*.17&&(x+y)%2?pick(vio,.78-y/190,x,y):null);
 const r=rnd(12);for(let k=0;k<3;k++)for(let i=0;i<8;i++)a.die(i*14-3+(k%2)*7,58+k*9-Math.round(3*bump(.2+((i*3+k*5)%8)/12,.13)),5.5,[(r()-.5)*.5,.3,(r()-.5)*.4],[1+(i+k)%6,2,3],vio.slice(0,4+(k>1)),vio[0],vio[0]);
 a.disc(48,97,44,(x,y)=>pick(vio,.7-D(x-48,(y-97)*3)/110,x,y),14);for(let i=0;i<46;i++){const x=r()*94,y=r()*56,c=[red,gold,blue,grn][i%4][3+(i%2)];a.rect(x+sway(2,i*.11),(y+t*56)%56,2,1+(i%2),c)}
 const hop=4*bump(.3,.16)+2.4*bump(.68,.12);a.die(27,82,16.5,[.42,.42,-.05+sway(.035)],[1,1,6],wht);a.die(69,82,16.5,[-.42,.42,.05+sway(.035)],[1,1,1],wht);a.die(48,46-hop,18,[.45+sway(.06),.45,sway(.05,0,2)],[1,1,6],wht);
 a.lift(-Math.round(hop+3*bump(.36,.14)),()=>{a.layer(gold[0],()=>a.poly([[36,20],[36,6],[42,13],[48,3],[54,13],[60,6],[60,20]],(x,y)=>pick(gold,y>16?.5:.95-(x-36)/60,x,y)));for(const[x,c]of[[41,red],[48,blue],[55,grn]])a.rect(x-1,17,2,2,c[3])});a.spark(16,57,Math.round(3-2*bump(.4,.2)));a.spark(82,54,Math.round(3-2*bump(.7,.2)))}],
'MIDAS':[gold,a=>{const fx=47,fy=54,touch=bump(.5,.16);a.bg((x,y)=>{const an=Math.atan2(y-fy,x-fx);return pick(gold,.5+touch*.16-D(x-fx,y-fy)/160+(Math.sin(an*14+turn())>0?.1:-.1),x,y)});const r=rnd(9);
 const coin=(x,y,s)=>a.layer(gold[0],()=>{const hop=Math.round(2*bump(.52+D(x-fx,y-90)/420,.09));y-=hop;a.disc(x,y+2,s,gold[1],s*.5);const lit=.4*bump(.15+((x*7+(y+hop)*3)%70+70)%70/100,.1);a.disc(x,y,s,(X,Y)=>pick(gold,D((X-x)/s,(Y-y)/(s*.5))>.72?1:.68+lit-(X-x)/40,X,Y),s*.5)});for(let k=0;k<5;k++)for(let i=0;i<9;i++)coin(i*12+(k%2)*6-1+r()*2,88+k*6-Math.abs(i-4)*-1.6+r()*2,7);
 // 손을 떼면 금이 위로 걷히고, 다시 닿으면 끝까지 흘러내렸다가 처음 자리로 돌아온다.
 const ease=q=>q*q*(3-2*q),step=(q,p)=>ease(Math.max(0,Math.min(1,(t-q)/(p-q)))),flow=-17*step(.06,.34)+47*step(.45,.68)-30*step(.8,1),sheen=52+(t-.6)*230;
 a.die(47,78+Math.round(1.4*bump(.47,.06)),20,[.5,.5,-.08],[2,4,1],wht,[60,26,20],gold[0],(x,y)=>y>=82+flow+Math.sin(x/3+turn(2))*3+(x-47)*.25?wht:t>.58&&t<.84&&Math.abs(x*.5+y-sheen-18)<4?goldLit:gold);
 a.lift(Math.round(-8*bump(.28,.2)),()=>a.layer(gold[0],()=>midasHand.forEach((row,j)=>[...row].forEach((c,i)=>a.set(42+i,4+j,handInk[c])))));
 // 닿는 순간 손끝에서 퍼지는 불꽃
 if(t>.42&&t<.75)for(let i=0;i<9;i++){const q=(t-.42)/.33,an=-2.9+i*.37,far=8+q*(26+(i*5)%11);a.spark(46+Math.cos(an)*far,58+Math.sin(an)*far*.9,q<.35?2:q<.75?1:0)}
 [[18,32,4],[80,58,4],[14,66,2],[66,100,3],[26,12,2]].forEach(([x,y,s],i)=>a.spark(x,y,Math.round(s-(s-1)*bump(.2+i*.14,.16))))}]};
const LABEL={'FULL HOUSE':'FULL HOUSE+','STRAIGHT':'STRAIGHT+'},corner=(x,y,q)=>{const a=Math.min(x,W-1-x),b=Math.min(y,H-1-y);return a+b<q||(a+b===q&&!1)};
const paint=(c,p,k,w,ox=0,oy=0)=>p.forEach((v,i)=>{if(v){const q=((oy+(i/k|0))*w+ox+i%k)*4;c[q]=v[0];c[q+1]=v[1];c[q+2]=v[2];c[q+3]=255}});
const frame=(src,ramp)=>src.map((c,i)=>{const x=i%W,y=i/W|0,e=Math.min(x,y,W-1-x,H-1-y);if(corner(x,y,4))return null;if(e<1||corner(x,y,5))return ramp[0];if(e<3||corner(x,y,8))return y>H-4||x>W-4?[214,196,180]:[255,248,232];if(e<4||corner(x,y,9))return ramp[0];return c});
const FILE={'FULL HOUSE':'full_house','STRAIGHT':'straight'};
for(const[n,[ramp,f]]of Object.entries(cards)){const slug=FILE[n]??n.toLowerCase().replace(' ','_'),rows=FRAMES/SHEET_COLUMNS,sheet=Buffer.alloc(W*SHEET_COLUMNS*H*rows*4);
 for(let k=0;k<FRAMES;k++){t=k/FRAMES;const a=new A();f(a);name(a,LABEL[n]||n,ramp);const p=frame(a.p,ramp);paint(sheet,p,W,W*SHEET_COLUMNS,(k%SHEET_COLUMNS)*W,(k/SHEET_COLUMNS|0)*H);if(k===0){const one=Buffer.alloc(W*H*4);paint(one,p,W,W);writeRgba(path.join(out,slug+'.png'),W,H,one)}}
 writeRgba(path.join(out,slug+'_loop.png'),W*SHEET_COLUMNS,H*rows,sheet)}
t=0;
// 뒷면: 앞면과 같은 크기와 테두리. 와인색 마름모 무늬 가운데에 주사위 메달.
{const a=new A(),wine=R('#22060f','#4a0a1c','#7a1230','#a8233f','#d8505a','#ffd0b0'),cx=47.5,cy=67.5;
 a.bg((x,y)=>{const u=Math.abs(((x+y)%12+12)%12-6),v=Math.abs(((x-y)%12+12)%12-6);return u<1||v<1?wine[3]:pick(wine,.3-D(x-cx,y-cy)/420,x,y)});
 for(let y=4;y<H-4;y++)for(let x=4;x<W-4;x++){const e=Math.min(x,y,W-1-x,H-1-y);if(e===8||e===10)a.set(x,y,gold[e===8?3:2]);if(e<8)a.set(x,y,wine[1])}
 for(const[x,y]of[[9,9],[W-10,9],[9,H-10],[W-10,H-10]])a.layer(gold[0],()=>a.poly([[x,y-5],[x+5,y],[x,y+5],[x-5,y]],gold[4]));
 a.layer(gold[0],()=>a.disc(cx,cy,27,(x,y)=>pick(gold,.86-(x-cx+y-cy)/90,x,y)));a.disc(cx,cy,23,(x,y)=>pick(wine,.34-(y-cy)/90,x,y));
 for(let i=0;i<16;i++){const q=i*Math.PI/8;a.disc(cx+25*Math.cos(q),cy+25*Math.sin(q),1.2,gold[5])}
 a.die(cx,cy+1,13,[.5,.5,0],[5,1,3],wht,wine[2],wine[0]);a.spark(33,52,2);a.spark(64,83,2);
 const one=Buffer.alloc(W*H*4);paint(one,frame(a.p,wine),W,W);writeRgba(path.join(out,'card_back.png'),W,H,one)}
// NEW! 딱지
{const w=40,h=17,g=Array(w*h).fill(null),dot=(x,y,c)=>{if(x>=0&&y>=0&&x<w&&y<h)g[y*w+x]=c};
 for(let y=0;y<h;y++)for(let x=0;x<w;x++){const e=Math.min(x,y,w-1-x,h-1-y),k=Math.min(x,w-1-x)+Math.min(y,h-1-y);if(k<2)continue;dot(x,y,e<1||k<3?gold[0]:e<2||k<4?gold[5]:y<8?red[3]:red[2])}
 const glyph={...G,'!':'04040404040004'},ink=(ox,oy,c)=>{let x=4;for(const s of'NEW!'){const q=glyph[s];for(let j=0;j<7;j++)for(let i=0;i<5;i++)if(parseInt(q.substr(j*2,2),16)>>(4-i)&1){dot(x+i+ox,5+j+oy,c);dot(x+i+1+ox,5+j+oy,c)}x+=s==='W'?8:s==='!'?0:8}};
 for(const[x,y]of[[1,1],[0,1],[1,0]])ink(x,y,gold[0]);ink(0,0,[255,255,255]);
 const one=Buffer.alloc(w*h*4);paint(one,g,w,w);writeRgba(path.join(out,'card_new.png'),w,h,one)}
// 카드 옆에 붙는 세로로 긴 "받기" 버튼 바탕. 글자는 게임에서 얹는다.
{const w=26,h=50,g=Buffer.alloc(w*h*4),dot=(x,y,v)=>{const q=(y*w+x)*4;g[q]=v[0];g[q+1]=v[1];g[q+2]=v[2];g[q+3]=255};
 for(let y=0;y<h;y++)for(let x=0;x<w;x++){const e=Math.min(x,y,w-1-x,h-1-y),k=Math.min(x,w-1-x)+Math.min(y,h-1-y);if(k<3)continue;
  dot(x,y,e<1||k<4?gold[0]:y>h-5?gold[1]:e<2||k<5?gold[5]:y<h*.45?gold[4]:gold[3])}
 writeRgba(path.join(out,'card_claim.png'),w,h,g)}
