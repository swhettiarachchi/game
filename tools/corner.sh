#!/bin/bash
# Builds the test corner and takes its pictures, each level in its own Unity run. Usage: bash tools/corner.sh [Fighter] ; SHOTS=2 for High only
cd "$(dirname "$0")/.."; u() { powershell -ExecutionPolicy Bypass -File tools/unity.ps1 -MinFreeGB 0.8 -Action $1 | grep -E "Exit|Stopped|error|Exception"; }
[ -n "$1" ] && u $1; u Corner; for l in ${SHOTS:-0 2}; do SHOT_LEVEL=$l u CornerShots; done
grep -h "^\[Fighter\] \(Sol\|Pla\)\|in all" Logs/unity-corner.log Logs/unity-cornershots.log; ls -la --time-style=+%T Screenshots/realism/corner/*.png | awk '{print $6,$7}'; date +%T
