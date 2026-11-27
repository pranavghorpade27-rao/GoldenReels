#!/usr/bin/env python3
"""Serve the Unity WebGL build with gzip headers required by Unity's loader."""

from __future__ import annotations

import argparse
from functools import partial
from http.server import SimpleHTTPRequestHandler, ThreadingHTTPServer
from pathlib import Path


class UnityWebGLHandler(SimpleHTTPRequestHandler):
    def send_head(self):
        # Conditional requests can replay stale cached headers from a previously
        # misconfigured server. Always send a fresh 200 with the correct headers.
        for header in ("If-Modified-Since", "If-None-Match"):
            if header in self.headers:
                del self.headers[header]
        return super().send_head()

    def guess_type(self, path: str) -> str:
        lowered = path.lower()
        if lowered.endswith(".js.gz"):
            return "application/javascript"
        if lowered.endswith(".wasm.gz"):
            return "application/wasm"
        if lowered.endswith(".data.gz"):
            return "application/octet-stream"
        if lowered.endswith(".json.gz"):
            return "application/json"
        return super().guess_type(path)

    def end_headers(self) -> None:
        path = self.path.split("?", 1)[0].lower()
        if path.endswith(".gz"):
            self.send_header("Content-Encoding", "gzip")
        self.send_header("Cache-Control", "no-store")
        super().end_headers()


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument(
        "--directory",
        default=str(Path(__file__).resolve().parents[1] / "Builds" / "WebGL"),
        help="WebGL build folder (default: Builds/WebGL next to this script's parent)",
    )
    parser.add_argument("--port", type=int, default=8080)
    parser.add_argument("--bind", default="127.0.0.1")
    args = parser.parse_args()

    handler = partial(UnityWebGLHandler, directory=args.directory)
    with ThreadingHTTPServer((args.bind, args.port), handler) as server:
        print(f"Serving {args.directory} at http://{args.bind}:{args.port}/", flush=True)
        try:
            server.serve_forever()
        except KeyboardInterrupt:
            pass


if __name__ == "__main__":
    main()
