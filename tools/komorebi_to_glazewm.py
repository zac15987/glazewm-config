# SPDX-License-Identifier: GPL-3.0-only
# Copyright (C) 2026 zac15987
"""Convert komorebi community application rules into GlazeWM window_rules.

Source: https://github.com/LGUG2Z/komorebi-application-specific-configuration (MIT)

Usage:
    python tools/komorebi_to_glazewm.py <applications.json> <glazewm config.yaml>

Only the `ignore` and `floating` sections are converted:
    komorebi ignore   -> GlazeWM 'ignore'
    komorebi floating -> GlazeWM 'set-floating'

The generated block is written between the BEGIN/END markers in config.yaml
(inserted right before `binding_modes:` the first time), so re-running the
script refreshes the list without touching hand-written rules.
"""
import json
import sys

BEGIN = "  # >>> komorebi-community-rules (generated, do not edit by hand)\n"
END = "  # <<< komorebi-community-rules\n"

META = set(r"\.+*?()|[]{}^$")


def esc(s: str) -> str:
    return "".join("\\" + c if c in META else c for c in s)


def q(s: str) -> str:
    return "'" + s.replace("'", "''") + "'"


# (app name, section) pairs to skip because they misfire on this machine.
# Fork: rule ignores windows whose title doesn't start with "Fork -", but the
# main window title here is just "Fork", so the main window would be ignored.
EXCLUDE = {("Fork", "ignore")}

# Individual rules to skip: (app name, section, substring of a condition id).
EXCLUDE_RULES = {
    # Ignoring CmdPal by process from window creation makes it lose focus when
    # opened via its Win+Alt+Space hotkey. GlazeWM's default title-based rule
    # ("Command Palette") still applies and doesn't have this problem.
    ("PowerToys", "ignore", "Microsoft.CmdPal.UI"),
}


def excluded_rule(name, section, rule):
    conds = rule if isinstance(rule, list) else [rule]
    return any(
        n == name and s == section and any(sub in c.get("id", "") for c in conds)
        for n, s, sub in EXCLUDE_RULES
    )

PROP = {"Exe": "window_process", "Class": "window_class", "Title": "window_title"}


def matcher(cond):
    kind, ident = cond["kind"], cond["id"]
    strat = cond.get("matching_strategy") or "Legacy"
    if kind == "Path":
        return None
    if kind == "Exe":
        # GlazeWM process names have no ".exe"; komorebi Exe matching is exact.
        ident = ident[:-4] if ident.lower().endswith(".exe") else ident
        if strat in ("Equals", "Legacy"):
            return PROP[kind], "regex", f"(?i)^{esc(ident)}$"
    e = esc(ident)
    table = {
        "Equals": ("equals", ident),
        "Contains": ("regex", e),
        "StartsWith": ("regex", f"^{e}"),
        "EndsWith": ("regex", f"{e}$"),
        # komorebi Legacy for Class/Title = starts_with OR ends_with
        "Legacy": ("regex", f"^{e}|{e}$"),
        "Regex": ("regex", ident),
        "DoesNotEqual": ("not_equals", ident),
        "DoesNotContain": ("not_regex", e),
        "DoesNotStartWith": ("not_regex", f"^{e}"),
        "DoesNotEndWith": ("not_regex", f"{e}$"),
    }
    if strat not in table:
        return None
    op, val = table[strat]
    return PROP[kind], op, val


def convert_rule(rule):
    """Return a GlazeWM match line, or None if it cannot be expressed."""
    conds = rule if isinstance(rule, list) else [rule]
    parts = {}
    for c in conds:
        m = matcher(c)
        if m is None:
            return None
        prop, op, val = m
        if prop in parts:  # GlazeWM allows one matcher per property per entry
            return None
        parts[prop] = f"{{ {op}: {q(val)} }}"
    items = list(parts.items())
    first = f"      - {items[0][0]}: {items[0][1]}"
    rest = [f"        {k}: {v}" for k, v in items[1:]]
    return "\n".join([first, *rest])


def build(apps):
    out = {"ignore": [], "floating": []}
    skipped = []
    for name, cfg in sorted(apps.items(), key=lambda kv: kv[0].lower()):
        if name.startswith("$"):
            continue
        for section in ("ignore", "floating"):
            if (name, section) in EXCLUDE:
                skipped.append(f"{name} ({section}, excluded)")
                continue
            for rule in cfg.get(section, []):
                if excluded_rule(name, section, rule):
                    skipped.append(f"{name} ({section}, excluded rule)")
                    continue
                line = convert_rule(rule)
                if line is None:
                    skipped.append(f"{name} ({section})")
                else:
                    out[section].append(f"      # {name}\n{line}")
    block = [BEGIN]
    for section, cmd in (("ignore", "ignore"), ("floating", "set-floating")):
        if out[section]:
            block.append(f"  - commands: ['{cmd}']\n    match:\n")
            block.append("\n".join(out[section]) + "\n")
    block.append(END)
    return "".join(block), out, skipped


def main():
    src, cfg_path = sys.argv[1], sys.argv[2]
    apps = json.load(open(src, encoding="utf-8"))
    block, out, skipped = build(apps)

    text = open(cfg_path, encoding="utf-8").read()
    if BEGIN in text:
        head, rest = text.split(BEGIN, 1)
        _, tail = rest.split(END, 1)
        text = head + block + tail
    else:
        anchor = "\nbinding_modes:"
        assert text.count(anchor) == 1, "binding_modes: not found exactly once"
        text = text.replace(anchor, "\n" + block + anchor, 1)
    open(cfg_path, "w", encoding="utf-8").write(text)

    print(f"ignore rules:   {len(out['ignore'])}")
    print(f"floating rules: {len(out['floating'])}")
    print(f"skipped:        {len(skipped)}")
    for s in skipped:
        print("  -", s)


if __name__ == "__main__":
    main()
