#!/bin/sh
# Third-party asset packs are kept out of git (see .gitignore). This lists the files of those packs that the UI Skin or
# the Game Database use, directly or through what they reference (prefabs, sprites, animator controllers, clips,
# materials, shaders and their #includes, fonts, scripts), plus each file's .meta and the .meta of every folder above it.
#
#   sh .claude/tools/pack-assets.sh          prints the list
#   sh .claude/tools/pack-assets.sh --add    force-adds the list to git (the packs are ignored, so a plain add skips them)
#   sh .claude/tools/pack-assets.sh --check  also lists pack files referenced by anything else in git (scenes, prefabs...)
#
# Needs gawk (Git for Windows has it). Run from anywhere inside the repo.

cd "$(git rev-parse --show-toplevel)" || exit 1

PACKS='Assets/90 Animated emojis 2D
Assets/Layer Lab'
ROOTS='Assets/DeckParty/Data/UISkin.asset
Assets/DeckParty/Resources/DeckPartyDatabase.asset'

work=$(mktemp -d) || exit 1
trap 'rm -rf "$work"' EXIT

# guid -> asset path, for everything under Assets.
find Assets -name '*.meta' -type f -print0 |
    xargs -0 gawk 'FNR <= 3 && /^guid: / { print $2 "\t" substr(FILENAME, 1, length(FILENAME) - 5); nextfile }' > "$work/guids.tsv"
printf '%s\n' "$PACKS" > "$work/packs.txt"
printf '%s\n' "$ROOTS" > "$work/roots.txt"

gawk -F '\t' -v packsFile="$work/packs.txt" -v rootsFile="$work/roots.txt" '
function inPack(p,   i) { for (i = 1; i <= packCount; i++) if (index(p, packs[i] "/") == 1) return 1; return 0 }
function ext(p,   n, parts) { n = split(p, parts, "."); return n > 1 ? tolower(parts[n]) : "" }
function enqueue(p) { if (p == "" || (p in seen)) return; seen[p] = 1; queue[++tail] = p }
function dirOf(p,   i) { i = match(p, /\/[^\/]*$/); return i ? substr(p, 1, i - 1) : "" }
function normalise(p,   n, parts, out, i, k) {
    n = split(p, parts, "/"); k = 0
    for (i = 1; i <= n; i++) {
        if (parts[i] == "" || parts[i] == ".") continue
        if (parts[i] == "..") { if (k > 0) k--; continue }
        out[++k] = parts[i]
    }
    p = ""; for (i = 1; i <= k; i++) p = p (i > 1 ? "/" : "") out[i]
    return p
}
# Every guid a text file mentions.
function scanGuids(f,   line, m) {
    while ((getline line < f) > 0)
        while (match(line, /guid: ([0-9a-f]{32})/, m)) {
            if (m[1] in path) enqueue(path[m[1]])
            line = substr(line, RSTART + RLENGTH)
        }
    close(f)
}
# #include "x" in shader code, relative to the file (Unity also resolves "Assets/..." paths).
function scanIncludes(f,   line, m, target) {
    while ((getline line < f) > 0)
        if (match(line, /#include(_with_pragmas)?[ \t]+"([^"]+)"/, m)) {
            target = (index(m[2], "Assets/") == 1) ? m[2] : normalise(dirOf(f) "/" m[2])
            if ((getline probe < target) >= 0) { close(target); enqueue(target) }
        }
    close(f)
}
BEGIN {
    while ((getline p < packsFile) > 0) if (p != "") packs[++packCount] = p
    close(packsFile)
    text["asset"]; text["prefab"]; text["mat"]; text["controller"]; text["anim"]; text["overridecontroller"]
    text["mask"]; text["spriteatlas"]; text["spriteatlasv2"]; text["playable"]; text["signal"]; text["guiskin"]
    text["fontsettings"]; text["rendertexture"]; text["physicsmaterial2d"]; text["preset"]; text["mixer"]
    code["shader"]; code["cginc"]; code["hlsl"]; code["compute"]; code["glslinc"]
}
FNR == NR { path[$1] = $2; next }
END {
    while ((getline r < rootsFile) > 0) if (r != "") enqueue(r)
    close(rootsFile)
    for (head = 1; head <= tail; head++) {
        f = queue[head]; e = ext(f)
        if (e in text) scanGuids(f)
        else if (e in code) scanIncludes(f)
        # Importer settings can point at other assets too (model materials, font fallbacks...): only inside the packs.
        if (inPack(f)) scanGuids(f ".meta")
    }
    for (i = 1; i <= tail; i++) {
        f = queue[i]
        if (!inPack(f)) continue
        print f; print f ".meta"
        for (d = dirOf(f); d != "" && d != "Assets"; d = dirOf(d)) folders[d ".meta"] = 1
    }
    for (d in folders) print d
}' "$work/guids.tsv" /dev/null | sort -u > "$work/list.txt"

case "$1" in
    --add)
        tr '\n' '\0' < "$work/list.txt" | xargs -0 git add -f --
        echo "Force-added $(wc -l < "$work/list.txt") pack files (assets used by the UI Skin / Game Database, their .meta and folder .meta files)."
        ;;
    --check)
        cat "$work/list.txt"
        # Pack files that other tracked files (scenes, prefabs, assets outside the packs) use but the list doesn't cover:
        # those would be missing on a fresh clone.
        gawk -F '\t' -v packsFile="$work/packs.txt" '
            BEGIN { while ((getline p < packsFile) > 0) if (p != "") packs[++n] = p }
            { for (i = 1; i <= n; i++) if (index($2, packs[i] "/") == 1) { print; next } }' "$work/guids.tsv" > "$work/packguids.tsv"
        git ls-files -z -- 'Assets/*.unity' 'Assets/*.prefab' 'Assets/*.asset' 'Assets/*.mat' 'Assets/*.controller' 'Assets/*.anim' |
            xargs -0 gawk -v guidsFile="$work/packguids.tsv" -v listFile="$work/list.txt" -v packsFile="$work/packs.txt" '
                BEGIN {
                    while ((getline l < guidsFile) > 0) { split(l, a, "\t"); name[a[1]] = a[2] }
                    while ((getline l < listFile) > 0) listed[l] = 1
                    while ((getline l < packsFile) > 0) if (l != "") packs[++n] = l
                }
                FNR == 1 { skip = 0; for (i = 1; i <= n; i++) if (index(FILENAME, packs[i] "/") == 1) skip = 1 }
                skip { nextfile }
                { line = $0
                  while (match(line, /guid: ([0-9a-f]{32})/, m)) {
                      if ((m[1] in name) && !(name[m[1]] in listed)) missing[name[m[1]] "  (used by " FILENAME ")"] = 1
                      line = substr(line, RSTART + RLENGTH) } }
                END { for (k in missing) print "NOT IN THE LIST: " k }'
        ;;
    *)
        cat "$work/list.txt"
        ;;
esac
