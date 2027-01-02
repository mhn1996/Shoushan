/** Right-facing pixel animation. Run from root with node tools/hero/right.cjs. */
const fs=require('fs'), {PNG}=require('pngjs'),{GIFEncoder,quantize,applyPalette}=require('gifenc')
const dir='art/hero-v2/c/', read=f=>PNG.sync.read(fs.readFileSync(dir+f+'.png'))
const head=read('right'), idle=read('idle-right')
const w=48,h=44, sheet=new PNG({width:w*8,height:h*4}), metadata=[]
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
function pose([lean,dip,n,nl,f,fl,wake,r,s,x,y,a,b],act,i){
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
 blade(x,y,a,b)
 // Wrap collar, obi and tail
 poly(0,u-3,v-3,u+1,v-3,u+3,v+1,k+2,j,k-4,j)
 poly(7,u-2,v-2,u+1,v-2,u+2,v+1,k+1,j-1,k-3,j-1)
 line(1,u,v-2,u+2,v+2);line(2,u+2,v+1,k-1,j-2)
 line(15,k-4,j-1,k+2,j-1);line(16,k-3,j-2,k+1,j-2);dot(k,j-2,17)
 line(15,k,j-1,k-wake,31);line(16,k+1,j,k-wake+1,30)
 // Wide near sleeve drapes below the moving wrist.
 const m=r-4,q=s+2
 poly(0,u-3,v-1,u,v,r+1,s-2,r+1,s,m+1,q+1,m-2,q,m-2,s-2,u-5,v+2)
 poly(4,u-3,v,u,v+1,r,s-1,m+1,q,m-1,q-1,m-1,s-2)
 poly(6,u-3,v,u-1,v+1,r-1,s-2,m,q-1,m-1,s-2)
 poly(8,u-3,v,u-1,v+1,r-2,s-2,m-1,s)
 line(7,m,s+1,r-2,s-1);line(1,r-2,s,r,s-2)
 dot(r,s-1,11);dot(r-1,s,10)
 if(act===2&&i===0){line(11,r+1,s-1,r+2,s-3);dot(r+1,s-3,11)}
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
const rows=[Array(4).fill(null),walk,cast,dash]
for(let row=0;row<4;row++)rows[row].forEach((p,i)=>{
 frame=new PNG({width:w,height:h})
 if(!p)PNG.bitblt(idle,frame,i*w,0,w,h,0,0)
 else pose(p,row,i)
 PNG.bitblt(frame,sheet,0,0,w,h,w*i,h*row)
 const lift=i>=2?1:0
 metadata.push({action:['idle','walk','cast','dash'][row],direction:0,index:i,rect:[w*i,h*row,w,h],pivot:[24,39],grip:p?p.slice(-4,-2):[29,26-lift],tip:p?p.slice(-2):[34,34-lift],ticks:row===0?10:row===1?3:row===2?[1,2,1,2][i]:2,loop:row<2,flip:false})
})
const unique=new Set()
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
 for(const [x,y] of [m.grip,m.tip])if(!solid.has(y*w+x))throw Error('Anchor outside sprite '+m.rect)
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
if(unique.size!==20)throw Error('Duplicate or missing frame')
console.log('East 20 unique, soles, anchors, alpha, connectivity PASS')
fs.writeFileSync(dir+'east.png',PNG.sync.write(sheet))
fs.writeFileSync(dir+'east.json',JSON.stringify({origin:'top-left',standingHeight:35,tickRate:30,frames:metadata},null,2)+'\n')
const gif=GIFEncoder(), scale=5,W=w*scale*2,H=h*scale*2
const ticks=rows.map((_,i)=>metadata.filter(m=>m.rect[1]===i*h).flatMap(m=>Array(m.ticks).fill(m.index)))
function sample(tick){
 return ticks.map((sequence,i)=>sequence[tick%(i<2?sequence.length:30)]??-1)
}
for(let tick=0;tick<120;){
 const indices=sample(tick)
 let stop=tick+1
 while(stop<120 && sample(stop).every((id,i)=>id===indices[i]))stop++
 let buf=new Uint8Array(W*H*4)
 for(let row=0;row<4;row++){
  const id=Math.max(0,indices[row]),R=indices[row]>=0?row:0
  for(let y=0;y<h;y++)for(let x=0;x<w;x++){
   const a=((R*h+y)*sheet.width+id*w+x)*4
   const c=sheet.data[a+3]?sheet.data.subarray(a,a+4):((x-24)**2+25*(y-39)**2<72?[16,27,36,255]:(row==1||row==2?[44,66,78,255]:[36,55,66,255]))
   for(let l=0;l<scale;l++)for(let d=0;d<scale;d++)buf.set(c,4*((y*scale+l+(row>>1)*H/2)*W+x*scale+d+row%2*W/2))
  }
 }
 const palette=quantize(buf,256)
  gif.writeFrame(applyPalette(buf,palette),W,H,{palette,delay:(round(stop*100/30)-round(tick*100/30))*10})
 tick=stop
}
gif.finish()
fs.writeFileSync(dir+'east.gif',gif.bytes())
