#!/bin/bash
# The whole picture tour in short parts, one Unity run at a time, because memory on this PC is small.
# Usage: bash tools/full-tour.sh ["things" "feel" "1" "0" "2" ...]  numbers are graphics levels; STEP=3 metres
cd "$(dirname "$0")/.."; mkdir -p Screenshots/tour; out=Screenshots/tour/result.txt; PART=${PART:-120}
one() { for try in 1 2; do r=$(powershell -ExecutionPolicy Bypass -File tools/unity.ps1 -MinFreeGB 0.8 -Action Tour | grep -E "Exit|Stopped|error|Exception|Less"); echo "$(date +%T) $TOUR_SCENE $TOUR $TOUR_LEVEL skip=$TOUR_SKIP who=$TOUR_WHO try$try: $r" | tee -a $out; l=$(grep -h "^\[Tour\] \(walk\|things\|people\)" Logs/unity-tour.log | cut -c1-9000); [ -n "$l" ] && { echo "$l" >> $out; return 0; }; sleep 5; done; return 1; }
walk() { export TOUR=walk TOUR_SCENE=$1 TOUR_LEVEL=$2 TOUR_STEP=${STEP:-3}; local all=1; TOUR_SKIP=0
  while [ $TOUR_SKIP -lt $all ]; do export TOUR_SKIP TOUR_TAKE=$PART TOUR_SHEET=$((TOUR_SKIP/10)); one || return; all=$(echo "$l" | sed 's/.* of \([0-9]*\) places.*/\1/'); TOUR_SKIP=$((TOUR_SKIP+PART)); done; }
for what in "${@:-1}"; do case $what in
  things) export TOUR=things TOUR_SCENE=LastSignal TOUR_LEVEL=1 TOUR_SKIP=0; n=0; for w in Ally Enemy map; do export TOUR_WHO=$w TOUR_SHEET=$n; one; n=$((n+20)); done;;
  feel) walk FeelRoom 1;; *) walk LastSignal $what;; esac; done
echo "$(date +%T) done" | tee -a $out
