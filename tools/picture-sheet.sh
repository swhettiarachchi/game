# Joins pictures into one sheet: bash tools/picture-sheet.sh <out.png> <columns> <height of a picture> <picture...>
out=$(cygpath -m "$(realpath -m "$1")"); cols=$2; h=$3; shift 3; page="$out.html"
{ echo "<body style='margin:0;background:#1b1f27;color:#fff;font:600 15px sans-serif'><div style='display:grid;grid-template-columns:repeat($cols,max-content);gap:6px'>"
for p in "$@"; do echo "<div><img height=$h src='file:///$(cygpath -m "$(realpath "$p")")'><br>$(basename "${p%.*}" | tr _ ' ')</div>"; done; echo "</div>"; } > "$page"
"/c/Program Files (x86)/Microsoft/Edge/Application/msedge.exe" --headless=new --disable-gpu --allow-file-access-from-files --hide-scrollbars --window-size=${WIDTH:-1640},${HEIGHT:-1500} --screenshot="$out" "file:///$page" 2>/dev/null; rm "$page"
