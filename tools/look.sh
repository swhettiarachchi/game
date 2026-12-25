# Builds the mission and takes the fixed pictures. Stops when a step fails, so old pictures are never mistaken for new ones.
cd "$(dirname "$0")/.."
for a in ${ACTIONS:-Map Shots}; do
  powershell -ExecutionPolicy Bypass -File tools/unity.ps1 -MinFreeGB 0.8 -Action $a | tail -1
  log=Logs/unity-$(echo $a | tr A-Z a-z).log
  if grep -qE "error CS|Shader error|Exception:" $log || { [ $a = Map ] && ! grep -q "feel room done" $log; }; then echo "$a FAILED"; grep -E "error CS|Shader error|Exception:|Stopped" $log | sort -u | head -5; exit 1; fi
done
grep -hE "done:|memory after" Logs/unity-map.log | sort -u | cut -c1-140
powershell -ExecutionPolicy Bypass -File tools/contact-sheet.ps1 -Folder Screenshots/look
