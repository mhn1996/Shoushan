"""One independent naming request. Never save or log the credential."""
import http.client
import json
import os
import re
from traits import MODEL, ROOT

TASK = ("为东方修仙游戏的六间修炼洞府各取一个三字地名，依次使用松、泉、竹、云、霜、月的意象。"
        "仅返回包含六个互不相同的中文字符串的 JSON 数组，无注释。")
OUTPUT = ROOT / "docs" / "玩法" / "洞府名候选.json"

def request(key):
    if not re.fullmatch(r"pk_[A-Za-z0-9_.-]+", key):
        raise ValueError
    payload = dict(model=MODEL, messages=[dict(role="user",content=TASK)],
                   max_tokens=180, stream=False, thinking={"type":"disabled"})
    conn = http.client.HTTPSConnection("pacificai.princemahjong.com", timeout=35)
    try:
        conn.request("POST", "/v1/chat/completions", json.dumps(payload).encode(),
                     {"Content-Type":"application/json","Authorization":"Bearer "+key})
        response = conn.getresponse()
        if response.status != 200:
            return f"HTTP {response.status}，未保存。"
        raw = json.loads(response.read(100000))["choices"][0]["message"]["content"]
    finally:
        conn.close()
    names = json.loads(re.sub(r"^```(?:json)?|```$", "", raw.strip()))
    if not (isinstance(names,list) and len(names)==6 and len(set(names))==6 and
            all(re.fullmatch("[一-鿿]{3}", item) for item in names)):
        raise ValueError
    OUTPUT.write_text(json.dumps(names, ensure_ascii=False, indent=2),encoding="utf-8")
    return "已保存到 docs / 玩法 / 洞府名候选.json"

def main():
    key = os.environ.get("PACIFIC_AI_KEY","").strip()
    if key:
        try:
            print(request(key))
        except Exception:
            print("请求或格式验证失败，未保存。")
        return
    from tkinter import Tk, simpledialog, messagebox
    root=Tk()
    root.withdraw()
    key=simpledialog.askstring("守山 · 单次调用 DeepSeek", 
        "在这里粘贴 Pacific AI 密钥。仅本次使用，不保存。\n确认后向 Pacific AI 提交一次洞府命名请求，可能计费。\n取消则不发送。",show="*",parent=root)
    if key:
        try:
            result=request(key.strip())
        except Exception:
            result="请求或格式验证失败，未保存。"
        key=None
        messagebox.showinfo("守山", result,parent=root)
    root.destroy()

if __name__=="__main__":
    main()
