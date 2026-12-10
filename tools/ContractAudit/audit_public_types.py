#!/usr/bin/env python3
"""Fail CI when the root-level public Profiles type inventory drifts from its docs."""
from __future__ import annotations

import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
TYPE_DECLARATION = re.compile(
    r"^public\\s+(?:(?:sealed|abstract|static|readonly|partial)\\s+)*"
    r"(?:class|interface|enum|struct|record(?:\\s+(?:class|struct))?)"
    r"\\s+([A-Za-z_]\\w*)",
    re.MULTILINE,
)


def fail(message: str) -> None:
    print(f"FAIL: {message}", file=sys.stderr)
    raise SystemExit(1)


def main() -> int:
    sources = sorted(ROOT.glob("*.cs"))
    declarations: dict[str, str] = {}
    for source in sources:
        content = source.read_text(encoding="utf-8")
        for name in TYPE_DECLARATION.findall(content):
            if name in declarations:
                fail(f"duplicate top-level public type {name}: {declarations[name]} and {source.name}")
            declarations[name] = source.name

    if not declarations:
        fail("no root-level public C# declarations were discovered")

    api = (ROOT / "docs/API.md").read_text(encoding="utf-8")
    uml = (ROOT / "docs/UML/README.md").read_text(encoding="utf-8")
    index = (ROOT / "docs/Types/README.md").read_text(encoding="utf-8")
    type_dir = ROOT / "docs/Types"
    documented_pages = {
        path.stem for path in type_dir.glob("*.md") if path.name != "README.md"
    }
    source_names = set(declarations.values())

    missing_pages = sorted(set(declarations) - documented_pages)
    orphan_pages = sorted(documented_pages - set(declarations))
    if missing_pages:
        fail(f"public types without focused pages: {', '.join(missing_pages)}")
    if orphan_pages:
        fail(f"type pages without a root-level public declaration: {', '.join(orphan_pages)}")

    for name, source_name in sorted(declarations.items()):
        page = type_dir / f"{name}.md"
        page_text = page.read_text(encoding="utf-8")
        if f"../../{source_name}" not in page_text:
            fail(f"docs/Types/{name}.md does not link to its source file {source_name}")
        if f"({name}.md)" not in index or source_name not in index:
            fail(f"docs/Types/README.md is missing the {name} source/page entry")
        if f"`{name}`" not in api:
            fail(f"docs/API.md is missing public type {name}")
        if f"`{name}`" not in uml or source_name not in uml:
            fail(f"docs/UML/README.md is missing public type {name} or source {source_name}")

    # Every source file containing public declarations must be represented in the UML inventory.
    for source_name in sorted(source_names):
        if source_name not in uml:
            fail(f"docs/UML/README.md is missing source file {source_name}")

    print(
        "PASS: public Profiles type inventory matches focused type pages, "
        f"the type index, API map, and UML inventory ({len(declarations)} types "
        f"across {len(source_names)} source files)."
    )
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
