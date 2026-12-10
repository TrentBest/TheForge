#!/usr/bin/env python3
"""Validate the static Forge Workshop review candidate without deploying it."""
from __future__ import annotations

import hashlib
import sys
from html.parser import HTMLParser
from pathlib import Path
from urllib.parse import unquote, urlsplit

ROOT = Path(__file__).resolve().parents[1]
PAGE = ROOT / "site" / "index.html"

class PageAudit(HTMLParser):
    def __init__(self) -> None:
        super().__init__(convert_charrefs=True)
        self.ids: list[str] = []
        self.references: list[tuple[str, str]] = []
        self.live_regions = 0
        self.has_title = False
        self.has_language = False
        self.has_viewport = False
        self.has_reduced_motion = False
        self.has_bigint = False
        self.in_title = False

    def handle_starttag(self, tag: str, attrs: list[tuple[str, str | None]]) -> None:
        values = dict(attrs)
        if "id" in values:
            self.ids.append(values["id"] or "")
        if tag == "a" and values.get("href"):
            self.references.append(("href", values["href"] or ""))
        if tag in {"script", "img", "link"}:
            attr = "src" if tag in {"script", "img"} else "href"
            if values.get(attr):
                self.references.append((attr, values[attr] or ""))
        if values.get("aria-live"):
            self.live_regions += 1
        if tag == "html" and values.get("lang"):
            self.has_language = True
        if tag == "meta" and values.get("name") == "viewport":
            self.has_viewport = True
        if tag == "title":
            self.in_title = True

    def handle_endtag(self, tag: str) -> None:
        if tag == "title":
            self.in_title = False

def fail(message: str) -> None:
    print(f"FAIL: {message}", file=sys.stderr)
    raise SystemExit(1)

if not PAGE.is_file():
    fail("site/index.html is missing")

raw = PAGE.read_bytes()
text = raw.decode("utf-8")
audit = PageAudit()
audit.feed(text)
audit.close()

duplicates = sorted({value for value in audit.ids if audit.ids.count(value) > 1})
if duplicates:
    fail(f"duplicate HTML ids: {', '.join(duplicates)}")

if not audit.has_language or not audit.has_viewport:
    fail("document must declare a language and responsive viewport")
if audit.live_regions < 1:
    fail("interactive validation feedback must expose an aria-live region")

required = [
    "Review candidate",
    "Capability Inspection",
    "Authoring Bench",
    "Artifact Vault",
    "Assembly Observatory",
    "BigInt",
    "not deployed",
    "StoryBuilder",
    "FSM_COS",
    "FSM_Execution",
    "does not persist",
]
for marker in required:
    if marker.lower() not in text.lower():
        fail(f"required truth/accessibility marker is missing: {marker}")

for kind, reference in audit.references:
    parsed = urlsplit(reference)
    if parsed.scheme or parsed.netloc or not parsed.path:
        continue
    target = (PAGE.parent / unquote(parsed.path)).resolve()
    if not target.is_relative_to(ROOT.resolve()):
        fail(f"local reference escapes repository: {reference}")
    if not target.exists():
        fail(f"broken local {kind}: {reference}")
    if parsed.fragment and target == PAGE:
        if unquote(parsed.fragment) not in audit.ids:
            fail(f"broken in-page anchor: {reference}")

digest = hashlib.sha256(raw).hexdigest()
print(f"PASS: {PAGE.relative_to(ROOT)}")
print(f"SHA-256: {digest}")
print(f"HTML ids: {len(audit.ids)}; references checked: {len(audit.references)}")
print("Truth labels, responsive metadata, and accessible live feedback verified.")
