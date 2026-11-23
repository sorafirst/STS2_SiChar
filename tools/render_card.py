# -*- coding: utf-8 -*-
"""Render a card face PNG through webui/index.html using headless Edge.

Usage:
  python tools/render_card.py --out <png path> --query "<url-encoded query string>"
  python tools/render_card.py --out <png> --name 灌壤 --type attack --rarity common \
      --cost 1 --cls SiSoilPour --target AnyEnemy --pic data/art/si_soil_pour.png \
      --desc "造成{Damage:diff()}点伤害。" --vars "Damage:8/11"

Why a local HTTP server: canvas would be tainted from file:// and toDataURL/screenshot
of the composited card fails. The page must be served over http.
"""
import argparse, functools, http.server, os, socketserver, subprocess, sys, threading, time, urllib.parse

EDGE_CANDIDATES = [
    r"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe",
    r"C:\Program Files\Microsoft\Edge\Application\msedge.exe",
]

def find_edge():
    for c in EDGE_CANDIDATES:
        if os.path.exists(c):
            return c
    raise SystemExit("Edge not found")

def serve(root, port=8777):
    class Quiet(http.server.SimpleHTTPRequestHandler):
        def log_message(self, *a):
            pass
    handler = functools.partial(Quiet, directory=root)
    srv = socketserver.TCPServer(("127.0.0.1", port), handler)
    threading.Thread(target=srv.serve_forever, daemon=True).start()
    time.sleep(0.6)
    return srv

def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--out", required=True)
    ap.add_argument("--query", default=None, help="raw query string; overrides the fields below")
    ap.add_argument("--name"); ap.add_argument("--type", default="attack")
    ap.add_argument("--rarity", default="common"); ap.add_argument("--cost", default="1")
    ap.add_argument("--cls"); ap.add_argument("--target", default="AnyEnemy")
    ap.add_argument("--pic"); ap.add_argument("--desc", default=""); ap.add_argument("--vars", default="")
    ap.add_argument("--scale", default="3"); ap.add_argument("--size", default="1008,1374")
    ap.add_argument("--char", default="si")
    a = ap.parse_args()

    if a.query:
        query = a.query
    else:
        q = {"bare": "1", "scale": a.scale, "char": a.char, "type": a.type, "rarity": a.rarity,
             "cost": a.cost, "name": a.name, "cls": a.cls, "target": a.target, "pic": a.pic,
             "desc": a.desc, "vars": a.vars}
        query = urllib.parse.urlencode(q)

    root = os.path.abspath("webui")
    srv = serve(root)
    try:
        out = os.path.abspath(a.out)
        os.makedirs(os.path.dirname(out), exist_ok=True)
        if os.path.exists(out):
            os.remove(out)
        prof = os.path.abspath(os.path.join("tmp", "_edgeprof_render"))
        url = "http://127.0.0.1:8777/index.html?" + query
        cmd = [find_edge(), "--headless=new", "--disable-gpu", "--hide-scrollbars",
               "--user-data-dir=" + prof, "--window-size=" + a.size,
               "--virtual-time-budget=9000", "--screenshot=" + out, url]
        r = subprocess.run(cmd, capture_output=True, timeout=120)
    finally:
        srv.shutdown()
    ok = os.path.exists(out)
    print("ok=%s bytes=%s out=%s" % (ok, os.path.getsize(out) if ok else 0, out))
    if not ok:
        print(r.stderr.decode("utf-8", "replace")[-600:])
        sys.exit(1)

if __name__ == "__main__":
    main()
