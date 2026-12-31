#!/usr/bin/env python3
import argparse
import functools
import http.server
import mimetypes
import socketserver

mimetypes.add_type("application/wasm", ".wasm")
mimetypes.add_type("text/javascript", ".js")
mimetypes.add_type("text/javascript", ".mjs")
mimetypes.add_type("application/json", ".json")
mimetypes.add_type("font/ttf", ".ttf")
mimetypes.add_type("audio/ogg", ".ogg")

class CrossOriginHandler(http.server.SimpleHTTPRequestHandler):
    def end_headers(self):
        self.send_header("Cross-Origin-Opener-Policy", "same-origin")
        self.send_header("Cross-Origin-Embedder-Policy", "require-corp")
        self.send_header("Cache-Control", "no-store")
        super().end_headers()

    def log_message(self, format, *args):
        pass

def main():
    p = argparse.ArgumentParser()
    p.add_argument("--dir", default="dist/wwwroot")
    p.add_argument("--port", type=int, default=8080)
    args = p.parse_args()

    handler = functools.partial(CrossOriginHandler, directory=args.dir)
    socketserver.TCPServer.allow_reuse_address = True
    with socketserver.TCPServer(("127.0.0.1", args.port), handler) as httpd:
        print(f"[serve] Serving {args.dir} on http://127.0.0.1:{args.port}/", flush=True)
        httpd.serve_forever()

if __name__ == "__main__":
    main()
