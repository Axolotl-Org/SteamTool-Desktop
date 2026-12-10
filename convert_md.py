#!/usr/bin/env python3
"""Markdown -> HTML converter for OpenSteamTool Injector.

Usage:
    py -3 convert_md.py <input.md> <output.html>
"""

import sys
import os

try:
    import markdown
except ImportError:
    print("ERROR: 'markdown' package not installed. Run: pip install markdown")
    sys.exit(1)

HTML_TEMPLATE = """<!DOCTYPE html>
<html lang="zh-CN">
<head>
<meta charset="utf-8">
<style>
    body {{
        font-family: "Noto Sans", "Noto Sans SC", "Noto Sans CJK SC",
                     "Microsoft YaHei UI", "Segoe UI", sans-serif;
        padding: 12px 16px;
        color: #222;
        margin: 0;
        font-size: 20px;
        line-height: 1.65;
    }}
    h1 {{ font-size: 40px; color: #1b2838; margin: 0 0 14px 0; border-bottom: 2px solid #66c0f4; padding-bottom: 8px; font-weight: 600; }}
    h2 {{ font-size: 30px; color: #1b2838; margin: 18px 0 8px 0; font-weight: 600; }}
    h3 {{ font-size: 25px; color: #2a475e; margin: 14px 0 6px 0; font-weight: 600; }}
    p {{ margin: 6px 0; }}
    a {{ color: #66c0f4; text-decoration: none; }}
    a:hover {{ text-decoration: underline; }}
    ul {{ margin: 6px 0; padding-left: 22px; }}
    ol {{ margin: 6px 0; padding-left: 22px; }}
    li {{ margin: 2px 0; }}
    code {{ font-family: "Noto Sans Mono", Consolas, monospace; font-size: 16px; color: #c7254e; background: #f5f5f5; padding: 1px 5px; border-radius: 3px; }}
    pre {{ background: #f5f5f5; padding: 10px; border-radius: 4px; overflow-x: auto; }}
    pre code {{ background: none; padding: 0; color: #333; }}
    hr {{ border: none; border-top: 1px solid #ccc; margin: 16px 0; }}
    blockquote {{ border-left: 3px solid #66c0f4; margin: 10px 0; padding: 4px 12px; color: #666; font-style: italic; }}
    strong {{ font-weight: 600; }}
    em {{ font-style: italic; }}
</style>
</head>
<body>
{body}
</body>
</html>
"""


def main():
    if len(sys.argv) < 3:
        print(__doc__)
        sys.exit(1)

    input_path = os.path.abspath(sys.argv[1])
    output_path = os.path.abspath(sys.argv[2])

    if not os.path.exists(input_path):
        print(f"ERROR: Input not found: {input_path}")
        sys.exit(1)

    with open(input_path, encoding="utf-8") as f:
        md_content = f.read()

    html_body = markdown.markdown(
        md_content,
        extensions=["extra", "sane_lists", "nl2br"],
    )

    full_html = HTML_TEMPLATE.format(body=html_body)

    os.makedirs(os.path.dirname(output_path) or ".", exist_ok=True)
    with open(output_path, "w", encoding="utf-8") as f:
        f.write(full_html)

    in_size = os.path.getsize(input_path)
    out_size = os.path.getsize(output_path)
    print(f"  {os.path.basename(input_path)} ({in_size}B) -> {os.path.basename(output_path)} ({out_size}B)")


if __name__ == "__main__":
    main()
