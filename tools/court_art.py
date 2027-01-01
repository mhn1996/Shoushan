"""Offline material generation. Send only the selected prompt to Pacific AI."""
import http.client, json, os, sys, time, re, base64
from pathlib import Path
from urllib.parse import urlsplit

prompts = {
 "Pine": "Single isolated spreading old Chinese mountain pine tree, ancient twisting curvy dark trunk with sweeping windblown branches, broad asymmetrical horizontal layered foliage clusters spreading out to both sides, deep dark blue green pine shadow pockets, jade and muted olive green rimlit leaves with glints of light from upper right, 3/4 elevated view looking down at 35 degrees. Professional finely detailed hand drawn Japanese fantasy RPG pixel art tree sprite with rich hue variation and crisp silhouette, tree centered fully visible, margin on all sides, solid pure vivid magenta #ff00ff chroma key background, no grass no ground no shadow no writing no UI no scenery. Square canvas.",
 "Clouds": "Wide panoramic background art for an original Chinese pixel art fantasy RPG. Elevated view floating far above a vast valley filled with bright rolling white morning mist. Scattered dramatic tall thin steep distant karst pinnacles, dark indigo and muted cool teal, with miniature pine silhouettes, slender glimmering waterfalls on the distant cliffs. Upper half layered peaks fading into luminous peach sunrise haze. Lower half soft blue white sea of clouds. Beautifully detailed yet soft atmospheric painterly pixel art, cinematic. No foreground objects, no figures, no UI, no words, no buildings, no frame.",
 "Slate": "Seamless tileable square texture, straight overhead orthographic flat scan of an ancient Chinese mountain temple courtyard stone pavement, edge to edge. 8 to 10 large rectangular flagstones across in uneven staggered rows, all aligned horizontally and vertically, big weathered blue grey slate slabs with thin dark grout, chipped edges catching subtle cool highlights, sparse muted green moss in joints, painterly small pixel art clusters, highly crafted detailed HD pixel JRPG texture, midtones, quiet restrained contrast. No perspective, no objects or decorations or plants or shadows, no writing, no borders.",
 "Ginkgo": "Single isolated beautiful large spreading golden ginkgo tree, ancient twisted dark branching trunk, broad irregular asymmetrical umbrella crown of luminous golden yellow fan shaped leaves in lush layered clusters, deep burnt orange shadow pockets, delicate edges, glints of light from upper right, 3/4 elevated view looking down at 35 degrees. Professional finely detailed hand drawn Japanese fantasy RPG pixel art tree sprite with rich hue variation and crisp silhouette, tree centered fully visible, margin on all sides, solid pure vivid magenta #ff00ff chroma key background, no grass no ground no shadow no writing no UI no scenery. Square canvas."
}
host="pacificai.princemahjong.com"
def call(path,payload=None):
    conn=http.client.HTTPSConnection(host,timeout=150)
    try:
        conn.request("GET" if payload is None else "POST",path,json.dumps(payload).encode() if payload else None,
            {"Authorization":"Bearer "+os.environ["PACIFIC_AI_KEY"],"Content-Type":"application/json"})
        r=conn.getresponse()
        if r.status not in (200,202):sys.exit("HTTP "+str(r.status))
        data=r.read()
        if data.startswith((b"\x89PNG",b"\xff\xd8")):return data
        return json.loads(data)
    finally:conn.close()

def render(name):
    folder=Path(__file__).resolve().parents[1]/"Shoushan/Assets/Court"
    if any((folder/(name+ext)).exists() for ext in (".jpg",".png")):sys.exit("exists")
    result=call("/v1/images/generations?wait=60",dict(model="qwen",prompt=prompts[name],aspect="16:9" if name=="Clouds" else "1:1",steps=20))
    for _ in range(75):
        if isinstance(result,bytes):break
        row=(result.get("data") or [{}])[0] if isinstance(result.get("data"),list) else result
        if row.get("b64_json"):
            result=base64.b64decode(row["b64_json"]);break
        url=row.get("url") or result.get("image_url")
        if url:
            u=urlsplit(url)
            if u.netloc not in ("",host) or not u.path.startswith("/v1/jobs/"):sys.exit("unexpected asset origin")
            result=call(u.path);continue
        jid=result.get("job_id") or result.get("id")
        if not re.fullmatch("[a-zA-Z0-9_-]+",str(jid or "")) or result.get("status") in ("failed","cancelled"):
            print(list(result));sys.exit(1)
        print(name,jid,result.get("status"),flush=True)
        time.sleep(4)
        result=call("/v1/jobs/"+jid)
    if not isinstance(result,bytes):sys.exit("not ready")
    ext=".png" if result.startswith(b"\x89PNG") else ".jpg"
    (folder/(name+ext)).write_bytes(result)
    print(name,len(result))
if __name__=="__main__": render(sys.argv[1])
