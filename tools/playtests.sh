#!/bin/bash
# Play Mode tests in small runs, so memory is given back in between: bash tools/playtests.sh RotationTests 4
# Class, then how many tests per run. A stopped run never shows an old result; it is tried once more.
cd "$(dirname "$0")/.."
export SR_LIGHT_TESTS=1 # half size textures: this PC unpacks the phone format
q=unity/ProjectSettings/QualitySettings.asset; cp $q Logs/quality.keep; trap 'for t in 1 2 3 4 5 6; do cat Logs/quality.keep > $q 2>/dev/null && break; sleep 2; done; cmp -s Logs/quality.keep $q || echo "WARNING: QualitySettings not restored"' EXIT # Unity saves the half size; it must never reach a build
c=$1; size=${2:-20}; total=0; good=0; missing=0
# Every method below [UnityTest] or [Test]
names=($(node -e "const fs=require('fs'),d='unity/Assets/_Game/Tests/PlayMode/',s=fs.readdirSync(d).filter(f=>f==='$c.cs'||f.startsWith('$c.')&&f.endsWith('.cs')).map(f=>fs.readFileSync(d+f,'utf8')).join(' ');for(const m of s.matchAll(/\[(?:UnityTest|Test)\b[\s\S]*?public\s+(?:IEnumerator|void)\s+(\w+)/g))console.log('Game.Tests.$c.'+m[1])"))
[ -n "$ONLY" ] && names=($ONLY) # ONLY="Game.Tests.X.A Game.Tests.X.B" repeats single tests
[ ${#names[@]} -eq 0 ] && { echo "FAILED: no tests found for $c"; exit 1; }
for ((i=0; i<${#names[@]}; i+=size)); do
  part=("${names[@]:i:size}"); filter=$(IFS=';'; echo "${part[*]}")
  for try in 1 2; do
    rm -f Logs/playtests.xml
    powershell -ExecutionPolicy Bypass -File tools/unity.ps1 -MinFreeGB 0.8 -Action PlayTest -Filter "$filter" | grep "Stopped"
    [ -f Logs/playtests.xml ] && break; sleep 8
  done
  if [ ! -f Logs/playtests.xml ]; then echo "  NO RESULT: $filter"; missing=$((missing+${#part[@]})); continue; fi
  x="Logs/pt-$c-$i.xml"; cp Logs/playtests.xml "$x"
  total=$((total+$(grep -o 'total="[0-9]*"' "$x" | head -1 | tr -dc 0-9))); good=$((good+$(grep -o 'passed="[0-9]*"' "$x" | head -1 | tr -dc 0-9)))
  node -e "const s=require('fs').readFileSync('$x','utf8');for(const m of s.matchAll(/<test-case[^>]*? name=\"([^\"]*)\"[^>]*result=\"Failed\"[\s\S]*?<message><!\[CDATA\[([\s\S]*?)\]\]>/g))console.log('  FAILED',m[1],'=>',m[2].slice(0,300))"
done
echo "$c: ${#names[@]} methods, $total run, $good passed, $missing without result"
