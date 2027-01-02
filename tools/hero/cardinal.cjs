/** Cardinal pixel animation. Run from root with node tools/hero/cardinal.cjs. */
const fs=require('fs'), {PNG}=require('pngjs'),{GIFEncoder,quantize,applyPalette}=require('gifenc')
const dir='art/hero-v2/c/', read=f=>PNG.sync.read(fs.readFileSync(dir+f+'.png'))
const head=read('right'), idle=read('idle-right')
const w=48,h=44, sheet=new PNG({width:w*8,height:h*16}), metadata=[]
const colors='100d21 272049 49377d 7154a4 9074a8 bda3cc e4d3e7 fff7f0 fffdf7 733e30 f49d69 ffd59f b46a16 f8bc29 fff18d 08393f 087366 1da890 76e7bc d9ffe2'.split(' ').map(v=>parseInt(v+'ff',16))
const round=Math.round
let frame
function dot(x,y,c){
 x=round(x);y=round(y)
 if(x<1||x>=47||y<1||y>=43)throw Error([x,y])
 frame.data.writeUInt32BE(colors[c],(y*w+x)*4)
}
function line(c,x,y,a,b){
 const n=Math.max(1,Math.abs(a-x),Math.abs(b-y))
 for(let i=0;i<=n;i++)dot(x+(a-x)*i/n,y+(b-y)*i/n,c)
}
function poly(c,...p){
 const ys=p.filter((_,i)=>i%2)
 for(let y=Math.min(...ys);y<=Math.max(...ys);y++){
  let xs=[]
  for(let i=0,j=p.length-2;i<p.length;j=i,i+=2){
   let a=p[i+1],b=p[j+1]
   if((a>y)!=(b>y))xs.push(round(p[i]+(y-a)*(p[j]-p[i])/(b-a)))
  }
  xs.sort((a,b)=>a-b)
  for(let k=0;k<xs.length;k+=2)line(c,xs[k],y,xs[k+1],y)
 }
 for(let i=0;i<p.length;i+=2)line(c,p[i],p[i+1],p[(i+2)%p.length],p[(i+3)%p.length])
}
function shoe(x,y,near){
 poly(0,x-2,y-3,x+1,y-3,x+3,y-1,x+3,y,x-2,y)
 line(near?7:5,x-1,y-1,x+2,y-1);dot(x,y-2,6);line(2,x-1,y,x+1,y)
}
function blade(x,y,a,b){
 for(const [i,j] of [[1,0],[-1,0],[0,1],[0,-1]])line(0,x+i,y+j,a+i,b+j)
 const flat=Math.abs(b-y)<Math.abs(a-x)
 line(17,x,y+(flat?1:0),a-1,b+(flat?1:0))
 line(19,x,y,a,b)
 if(!flat)line(18,x-1,y,a-1,b-1)
 const u=x+Math.sign(a-x),v=y+Math.sign(b-y)
 if(flat){line(12,u,v-2,u,v+2);line(13,u,v-1,u,v+1)}
 else{line(12,u-2,v,u+2,v);line(13,u-1,v,u+1,v)}
 dot(u,v,14);dot(x-1,y,10);dot(x,y,11)
}
// shoulder, dip, near/far foot X and lift, robe wake, free hand, hilt and tip
const walk=[
 [1,0,29,0,19,1,4,20,26,30,25,37,32],
 [1,1,27,0,20,2,5,21,27,30,26,37,33],
 [1,0,24,0,24,3,4,23,26,29,26,35,34],
 [1,-1,21,0,28,2,3,25,25,28,26,33,34],
 [1,0,19,1,29,0,4,27,25,27,26,32,35],
 [1,1,20,2,27,0,5,26,26,28,27,33,36],
 [1,0,24,3,24,0,4,24,26,29,26,35,34],
 [1,-1,28,2,21,0,3,22,25,30,25,37,32]]
const cast=[
 [-1,1,19,0,29,0,1,25,22,29,23,34,14],
 [2,1,19,0,29,0,4,22,24,34,21,44,20],
 [2,2,19,0,29,0,5,21,25,33,22,43,23],
 [0,1,19,0,29,0,3,24,25,30,24,38,30]]
const dash=[
 [2,3,20,0,28,0,3,25,28,30,27,38,32],
 [5,5,15,1,30,0,8,19,27,34,26,44,28],
 [4,4,17,2,29,0,7,20,28,33,26,42,30],
 [2,2,19,0,28,0,5,22,27,31,26,38,33]]
function pose([lean,dip,n,nl,f,fl,wake,r,s,x,y,a,b],act,i,west){
 const u=24+lean,v=19+dip,k=24+round(lean/2),j=26+round(dip*.65)
 const l=Math.min(n,f)-2,t=Math.max(n,f)+2,z=34-round(wake*.53),e=18-wake
 shoe(f,38-fl,false)
 poly(0,k-3,j-2,k+3,j-2,t,35-fl,t-1,36-fl,k,36,l-1,36-nl,e,34,e+2,z,k-4,j+2)
 poly(4,k-2,j,k+2,j,t-1,34-fl,t-3,35-fl,k,35,l,35-nl,e+1,33)
 poly(6,k,j,k+2,j,t-2,34-fl,t-4,34-fl)
 line(7,k+2,j+2,t-2,33-fl)
 // Back vent, lifted by the stride
 poly(1,k-4,j,e,z,e-2,z-1,e,z+2,k-2,j+4)
 poly(6,k-3,j,e,z,e+2,z+1,k-2,j+2)
 line(8,k-4,j+1,e+2,z)
 shoe(n,38-nl,true)
 poly(1,k-3,j,k+2,j,n+3,35-nl,n+1,36-nl,n-3,36-nl,k-5,33)
 poly(5,k-3,j,k+1,j,n+2,35-nl,n-3,35-nl,k-4,32)
 poly(7,k,j,n+1,34-nl,n-2,35-nl,k-2,31)
 line(8,k-1,j+2,n,33-nl)
 line(6,k-3,j+2,n-3,34-nl)
 // Far arm, guard and blade
 poly(0,u-1,v-1,u+2,v-1,x,y-2,x,y+2,k+1,j+1)
 poly(5,u,v,u+2,v,x-1,y-1,x-1,y+1,k,j)
 line(7,u+1,v,x-2,y-1)
 if(!west)blade(x,y,a,b)
 // Wrap collar, obi and tail
 poly(0,u-3,v-3,u+1,v-3,u+3,v+1,k+2,j,k-4,j)
 poly(7,u-2,v-2,u+1,v-2,u+2,v+1,k+1,j-1,k-3,j-1)
 line(1,u,v-2,u+2,v+2);line(2,u+2,v+1,k-1,j-2)
 line(15,k-4,j-1,k+2,j-1);line(16,k-3,j-2,k+1,j-2);dot(k,j-2,17)
 line(15,k,j-1,k-wake,31);line(16,k+1,j,k-wake+1,30)
 // West faces the viewer with the sword arm in front. Switch wrists before
 // rasterizing the near sleeve. Reflect only after resolving the layer order.
 if(west){line(10,x-1,y-1,x,y-1);r=x;s=y}
 // Wide near sleeve drapes below the moving wrist.
 const m=r-4,q=s+2
 poly(0,u-3,v-1,u,v,r+1,s-2,r+1,s,m+1,q+1,m-2,q,m-2,s-2,u-5,v+2)
 poly(4,u-3,v,u,v+1,r,s-1,m+1,q,m-1,q-1,m-1,s-2)
 poly(6,u-3,v,u-1,v+1,r-1,s-2,m,q-1,m-1,s-2)
 poly(8,u-3,v,u-1,v+1,r-2,s-2,m-1,s)
 line(7,m,s+1,r-2,s-1);line(1,r-2,s,r,s-2)
 dot(r,s-1,11);dot(r-1,s,10)
 if(west)blade(x,y,a,b)
 if(!west&&act===2&&i===0){line(11,r+1,s-1,r+2,s-3);dot(r+1,s-3,11)}
 // Crown and face are the approved C pixels. Two locks stream behind the head.
 const dx=lean,dy=dip
 const ax=16+dx-wake,ay=16+dy-round(wake*.7)+(i%4===1?1:0)
 poly(0,u-1,9+dy,u-4,16+dy,ax+2,ay+1,ax,ay+2,ax+1,ay-1,u-6,11+dy)
 line(2,ax+1,ay,u-4,12+dy);line(3,ax+2,ay-1,u-5,12+dy)
 poly(0,u-4,11+dy,u-3,16+dy,ax+4,ay+3,ax+2,ay+4,ax+3,ay+1)
 line(2,ax+3,ay+2,u-4,14+dy)
 for(let yy=4;yy<=17;yy++)for(let xx=yy<11?15:19;xx<31;xx++){
  if(yy===17&&xx>21)continue
  let j=(yy*w+xx)*4
  if(head.data[j+3])head.data.copy(frame.data,((yy+dy)*w+xx+dx)*4,j,j+4)
 }
}
const front=read('front'),back=read('back')
function stamp(src,x,y,a,b){
 const n=(y*src.width+x)*4
 if(src.data[n+3])src.data.copy(frame.data,(b*w+a)*4,n,n+4)
}
function westPose(p,row,i){
 if(p)pose(p,row,i,true)
 else{
  PNG.bitblt(idle,frame,i*w,0,w,h,0,0)
  // The near arm crosses the obi. The free hand sits behind the tunic.
  const y=i>=2?25:26
  poly(1,22,y-8,24,y-8,29,y-2,28,y+1,22,y+2,19,y)
  poly(5,22,y-7,24,y-7,28,y-2,26,y,21,y+1,20,y)
  poly(7,22,y-7,24,y-6,27,y-3,23,y-1,20,y)
  line(6,20,y,25,y-3);line(2,26,y,28,y-2)
  blade(29,y,34,y+8)
 }
 const original=frame
 frame=new PNG({width:w,height:h})
 for(let y=0;y<h;y++)for(let x=0;x<w;x++)stamp(original,x,y,w-1-x,y)
}
// Each row specifies blade hand and point in the south camera view.
// North has separate over-shoulder strike keys and reversed foot order.
const strike=[[31,22,39,17],[27,26,25,36],[26,27,23,37],[29,26,33,35]]
const raise=[[16,23,9,18],[17,16,19,6],[16,17,16,7],[17,24,9,29]]
const rush=[[31,26,39,30],[31,23,39,16],[32,24,41,20],[31,26,38,32]]
// Front/back steps: the planted foot supports a stable robe. The passing
// knee lifts its own hem and folds. Never drive both outer edges by stride.
function walkVertical(north,i){
 const src=north?back:front
 const phase=(i+(north?4:0))%8
 const bob=[1,1,0,0,1,1,0,0][phase]
 const hair=[0,0,1,1,0,0,-1,-1][phase]
 const swing=[1,1,0,-1,-1,-1,0,1][phase]
 const fold=[-1,-1,0,0,1,1,0,0][phase]
 const lifts=[0,0,0,0,1,2,3,1]
 const left=lifts[phase],right=lifts[(phase+4)%8]
 // Alternate heel and toe. Lifted shoes move inwards below the knee.
 for(const side of [-1,1]){
  const lift=side<0?left:right
  const foot=24+side*(lift>=2?2:3),sole=38-lift
  const x=foot-2
  for(let y=sole-4;y<=sole;y++)line(0,x,y,x+3,y)
  line(2,x+1,sole,x+2,sole)
  line(north?5:7,x+1,sole-1,x+2,sole-1)
  line(north?2:5,x+1,sole-2,x+2,sole-2)
  if(!lift)dot(x+1,sole-1,8)
 }
 // Paneled silk. Waist stays at x=24. Shadows change places with the knees.
 const waist=22+bob
 const l=36-Math.min(2,left),r=36-Math.min(2,right)
 const knee=24+fold
 poly(1,20,waist,27,waist,30,32,30,r-1,27,r,24,36,20,l,17,l-1,17,32)
 poly(5,21,waist,26,waist,29,32,29,r-1,knee,35,18,l-1,18,32)
 for(const side of [-1,1]){
  const hem=side<0?l:r,outer=side<0?18:29
  const inner=knee+(side<0?-1:0),raised=hem<36
  poly(raised?6:7,inner,waist+1,inner+side*2,waist+1,outer,hem-2,inner+side*2,hem-1,inner,hem-1)
  line(raised?4:5,inner+side,waist+4,outer-side,hem-2)
  line(raised?7:8,inner+side,waist+6,inner+side,hem-1)
  line(6,outer,hem-2,inner+side*3,hem-1)
  if(raised)line(7,inner+side,hem-4,outer-side,hem-3)
 }
 line(north?5:2,24,waist+1,knee,35)
 if(!north){
  for(const side of [-1,1]){
   const x=24+side*2+fold, y=30+side+fold*side
   line(15,24+side,waist,x,y);line(16,23+side,waist,x-1,y-1)
   dot(x-1,y,0)
  }
 }
 // Retain the approved collar, face and crown. Hair tips lag the shoulders.
 for(let y=4;y<=22;y++)for(let x=12;x<=34;x++){
  const lock=y>=14&&y<=19&&(north?x>=29:x<=18)
  stamp(src,x,y,x+(lock?hair:0),y+bob)
 }
 // Shoulders remain fixed. Sleeves overlap the waist and travel in opposition.
 for(const side of [-1,1]){
  const sword=side===(north?-1:1)
  const dy=(sword?swing:-swing)*(north?-1:1)
  const hand=26+dy
  const outer=side<0?16:31,inside=outer-side*4
  const top=20+bob
  poly(1,inside,top-1,outer-side*2,top,outer,hand-2,outer,hand,outer-side*2,hand+1,inside,hand)
  poly(5,inside,top,outer-side,hand-3,outer-side,hand,inside-side,hand-1)
  poly(7,inside,top,inside,hand-3,outer,hand-1,outer-side,hand-3)
  line(6,inside,top+2,outer-side,hand-2)
  line(2,outer-side,hand,inside,hand-2)
  if(!sword){
   dot(outer-side*2,hand, north?4:10)
   dot(outer-side*3,hand-1,north?5:11)
  }
 }
 const x=north?17:30,y=26+(north?-swing:swing)
 const a=north?12:35,b=y+8
 blade(x,y,a,b)
 return [x,y,a,b]
}
function vertical(north,row,i){
 const src=north?back:front, sign=north?-1:1
 if(row===1)return walkVertical(north,i)
 const phase=(i+(north?4:0))%8
 const dip=[[0,0,-1,0],[0,1,0,-1,0,1,0,-1],[1,0,2,1],[2,4,3,1]][row][i]
 const shift=row===2?[0,-1,0,1][i]*sign:0
 const hair=row===0?[0,1,1,0][i]:[0,2,1,0][i]
 if(row===0){
  for(let y=4;y<39;y++)for(let x=10;x<38;x++){
   const tail=y>=12&&y<=19&&(north?x>=29:x<=18)
   const arm=y>=22&&(north?x<=16:x>=31)
   if(y===21&&dip<0)stamp(src,x,y,x,y)
   stamp(src,x,y,x+(tail&&y>13?sign*hair:0),y+(arm&&i>=2?-1:y<=21?dip:0))
  }
  return north?[17,26,12,i>=2?33:34]:[30,26,35,33]
 }
 const mid=24+shift, waist=23+round(dip*.6)
 const lift=row===3?[0,2,1,0,0,0,0,0]:[0,0,0,0,0,0,0,0]
 const spread=row===2?5:4
 const lowL=38-lift[phase],lowR=38-lift[(phase+4)%8]
 const flare=row===3?[1,4,3,1][i]:[0,2,2,1][i]
 for(const side of [-1,1]){
  const x=24+side*spread,y=side<0?lowL:lowR
  poly(0,x-2,y-3,x+1,y-3,x+2,y,x-2,y)
  line(5,x-1,y-1,x+1,y-1);dot(x,y-1,8);dot(x,y,2)
 }
 // Split hem follows the planted foot while the other knee rises.
 poly(1,mid-4,waist,mid+4,waist,31+flare,lowR-5,29,lowR-2,24,36,18,lowL-2,16-flare,lowL-5)
 for(const side of [-1,1]){
  const low=(side<0?lowL:lowR)-3,edge=24+side*(6+flare)
  poly(5,mid,waist,mid+3*side,waist,edge,low-2,24+5*side,low,24,35)
  poly(7,mid+side,waist+1,mid+2*side,waist+1,edge-side,low-2,24+4*side,low,24+2*side,low)
  line(6,mid+side,waist+3,24+side,34)
  line(4,mid+side*3,waist+5,edge,low-2)
  line(8,mid+side*2,waist+4,24+side*4,low-1)
 }
 line(1,mid,waist,24,35)
 poly(1,mid-4,17+dip,mid+3,17+dip,mid+4,waist,mid-4,waist)
 poly(7,mid-3,18+dip,mid+2,18+dip,mid+3,waist,mid-3,waist)
 if(!north){
  line(1,mid-2,18+dip,mid+1,21+dip);line(2,mid+2,18+dip,mid-2,waist)
  for(const side of [-1,1]){
   const x=mid+side*2+flare
   line(15,mid+side,waist,x,31+side);line(16,mid+side+1,waist,x+1,31+side)
  }
 }
 line(15,mid-4,waist,mid+3,waist);line(16,mid-3,waist-1,mid+3,waist-1);dot(mid,waist-1,17)
 const keys=row===2?(north?raise:strike)[i]:rush[i]
 let [x,y,a,b]=keys
 if(north&&row!==2){x=47-x;a=47-a}
 function arm(side,u,v){
  const root=mid+side*3,top=18+dip,hem=Math.max(top+5,v+2),end=u+side*2
  poly(0,root-side,top,root+side,top-1,end,v-2,end,hem-1,u-side*2,hem,root-side,top+4)
  poly(5,root,top,root+side,top,u+side,v-1,u+side,hem-2,u-side,hem-1,root-side,top+3)
  poly(7,root,top,root+side,top,u+side,v-1,u-side,hem-2,root-side,top+3)
  line(6,root,top+3,u-side,hem-2);line(1,u-1,v,u+1,v-1)
  dot(u,v,10);dot(u,v-1,11)
 }
 arm(-sign,row===2?mid-sign*4:mid-sign*(6+flare),row===2?22+dip:26)
 arm(sign,x,y)
 if(north)blade(x,y,a,b)
 for(let v=4;v<=19;v++)for(let u=12;u<=34;u++){
  if(v>=17&&(north?u<21||u>=30&&v>17:u>20))continue
  const drift=v>12&&(north?u>=29:u<=18)?sign*hair:0
  stamp(src,u,v,u+shift+drift,v+dip)
 }
 if(!north)blade(x,y,a,b)
 return [x,y,a,b]
}
const rows=[Array(4).fill(null),walk,cast,dash]
for(let d=0;d<4;d++)for(let row=0;row<4;row++)rows[row].forEach((p,i)=>{
 frame=new PNG({width:w,height:h})
 const lift=i>=2?1:0
 let keys=p?p.slice(-4):[29,26-lift,34,34-lift]
 if(d===0){
  if(!p)PNG.bitblt(idle,frame,i*w,0,w,h,0,0)
  else pose(p,row,i,false)
 }else if(d===2){
  westPose(p,row,i)
  keys[0]=47-keys[0];keys[2]=47-keys[2]
 }else keys=vertical(d===3,row,i)
 const y=h*(4*d+row)
 PNG.bitblt(frame,sheet,0,0,w,h,w*i,y)
 metadata.push({action:['idle','walk','cast','dash'][row],direction:d*2,index:i,rect:[w*i,y,w,h],pivot:[24,39],grip:keys.slice(0,2),tip:keys.slice(2),ticks:row===0?10:row===1?3:row===2?[1,2,1,2][i]:2,loop:row<2,flip:false})
})
const unique=new Set(),gait={2:[],6:[]}
for(const m of metadata){
 const [x,y]=m.rect,cell=new PNG({width:w,height:h})
 PNG.bitblt(sheet,cell,x,y,w,h,0,0)
 const solid=new Set()
 for(let p=0;p<w*h;p++){
  const a=cell.data[4*p+3]
  if(!a)continue
  if(a!==255||p%w===0||p%w===w-1||p<w||p>=w*39)throw Error('Invalid alpha or edge at '+m.rect)
  solid.add(p)
 }
 if(Math.floor(Math.max(...solid)/w)!==38)throw Error('Foot drift '+m.rect)
 for(const [x,y] of [m.grip,m.tip])if(!solid.has(y*w+x))throw Error('Anchor '+m.rect)
 if(m.action==='walk' && gait[m.direction]){
  // Measure the uninterrupted robe below the knees, excluding the sword.
  let width=0,run=0
  for(let x=0;x<w;x++){
   run=solid.has(33*w+x)?run+1:0
   width=Math.max(width,run)
  }
  gait[m.direction].push(width)
 }
 const queue=[solid.values().next().value]
 solid.delete(queue[0])
 while(queue.length){
  const p=queue.pop()
  for(const offset of [-w-1,-w,-w+1,-1,1,w-1,w,w+1])
   if(solid.delete(p+offset))queue.push(p+offset)
 }
 if(solid.size)throw Error('Detached pixels '+m.rect)
 unique.add(cell.data.toString('base64'))
}
for(const widths of Object.values(gait)){
 if(widths.length!==8 || Math.max(...widths)-Math.min(...widths)>1)
  throw Error('Unstable walking hem '+widths)
}
if(unique.size!==80)throw Error('Duplicate or missing frame')
console.log('Cardinal 80 unique, soles, anchors, alpha, connectivity PASS')
const target='Shoushan/Assets/Resources/HeroC.bytes',encoded=PNG.sync.write(sheet)
if(!fs.existsSync(target)||!encoded.equals(fs.readFileSync(target)))fs.writeFileSync(target,encoded)
fs.writeFileSync(dir+'cardinal.json',JSON.stringify({origin:'top-left',standingHeight:35,tickRate:30,frames:metadata},null,0)+'\n')
const gif=GIFEncoder(), scale=3,W=w*scale*4,H=h*scale*4
const ticks=rows.map((_,i)=>metadata.filter(m=>m.rect[1]===i*h).flatMap(m=>Array(m.ticks).fill(m.index)))
function sample(tick){
 return ticks.map((sequence,i)=>sequence[tick%(i<2?sequence.length:30)]??-1)
}
for(let tick=0;tick<120;){
 const indices=sample(tick)
 let stop=tick+1
 while(stop<120 && sample(stop).every((id,i)=>id===indices[i]))stop++
 let buf=new Uint8Array(W*H*4)
 for(let d=0;d<4;d++)for(let row=0;row<4;row++){
  const id=Math.max(0,indices[row]),R=indices[row]>=0?row:0
  for(let y=0;y<h;y++)for(let x=0;x<w;x++){
   const a=(((d*4+R)*h+y)*sheet.width+id*w+x)*4
   const c=sheet.data[a+3]?sheet.data.subarray(a,a+4):((x-24)**2+25*(y-39)**2<72?[16,27,36,255]:((row+d)%2?[44,66,78,255]:[36,55,66,255]))
   for(let l=0;l<scale;l++)for(let dx=0;dx<scale;dx++)buf.set(c,4*((y*scale+l+d*H/4)*W+x*scale+dx+row*W/4))
  }
 }
 const palette=quantize(buf,256)
 gif.writeFrame(applyPalette(buf,palette),W,H,{palette,delay:(round(stop*100/30)-round(tick*100/30))*10})
 tick=stop
}
gif.finish()
fs.writeFileSync(dir+'cardinal.gif',gif.bytes())
