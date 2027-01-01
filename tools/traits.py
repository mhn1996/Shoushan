"""Run from a terminal with Python 3. Reads only DeepSeek-task.txt."""
import getpass, http.client, json, os, re, sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
MODEL = 'deepseek-flash-v4.1'

def check(rows, rules):
    if not isinstance(rows, list) or len(rows) != 6:
        raise ValueError
    remaining = set(rules)
    for row in rows:
        if not isinstance(row, dict) or set(row) != {'name', 'id', 'description'}:
            raise ValueError
        remaining.remove(row['id'])
        if not re.fullmatch('[一-鿿]{2,4}',row['name']) or len(row['description']) > 32:
            raise ValueError
        numbers = lambda x: sorted(re.findall(r'\d+%?', x))
        if numbers(row['description']) != numbers(rules[row['id']]):
            raise ValueError

def run(key):
    prompt = (ROOT/'DeepSeek-task.txt').read_text(encoding='utf-8').strip()
    rules = dict(line.split(' ',1) for line in prompt.splitlines()[1:])
    if not re.fullmatch(r'pk_[A-Za-z0-9_.-]+',key):
        raise ValueError
    conn = http.client.HTTPSConnection('pacificai.princemahjong.com', timeout=80)
    body = dict(model=MODEL, messages=[dict(role='user',content=prompt)],
                max_tokens=800, stream=False, thinking={'type':'disabled'})
    try:
        conn.request('POST','/v1/chat/completions',json.dumps(body).encode(),
                     {'Content-Type':'application/json','Authorization':'Bearer '+key})
        resp = conn.getresponse()
        print('HTTP',resp.status,flush=True)
        if resp.status != 200:
            return 1
        result=json.loads(resp.read(100000))
    finally:
        conn.close()
    raw=result['choices'][0]['message']['content'].strip()
    if key in raw:
        raise ValueError
    rows=json.loads(re.sub(r'^\x60{3}(?:json)?|\x60{3}$','',raw.strip()))
    check(rows,rules)
    (ROOT/'docs/玩法/traits-draft.json').write_text(json.dumps(rows,ensure_ascii=False,indent=2),encoding='utf-8')
    print('OK: docs/玩法/traits-draft.json',result.get('usage',{}).get('total_tokens',''))
    return 0

if __name__=='__main__':
    try:
        sys.exit(run((os.environ.get('PACIFIC_AI_KEY') or getpass.getpass('Pacific AI key: ')).strip()))
    except Exception as exc:
        sys.exit(type(exc).__name__+' - request or validation failed. No automatic retry.')
