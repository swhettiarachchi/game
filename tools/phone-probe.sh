#!/bin/bash
# Measures frame times on the connected phone without touching the screen. Needs a development build with PhoneProbe.
# Usage: bash tools/phone-probe.sh parts|places portrait|landscape [apk to install first]
A="$LOCALAPPDATA/Android/Sdk/platform-tools/adb.exe"
APP=com.silentradar.game
[ -n "$3" ] && "$A" install -r "$3" | tail -1
"$A" shell dumpsys battery | grep temperature
"$A" shell svc power stayon usb
"$A" shell am force-stop $APP
"$A" logcat -c
"$A" shell am start -n $APP/com.unity3d.player.UnityPlayerGameActivity -e probe "$1" -e turn "$2" | tail -1
for _ in $(seq 1 100); do
  sleep 1
  "$A" logcat -d -s Unity:V | grep -q "\[Probe\] done" && break
  "$A" shell pidof $APP > /dev/null || { echo "the game stopped"; "$A" logcat -d -s Unity:E AndroidRuntime:E | tail -20; break; }
done
"$A" logcat -d -s Unity:V | grep -o "\[Probe\].*"
"$A" logcat -d -s Unity:E | grep -v "^---" | head -10
"$A" shell svc power stayon false
"$A" shell dumpsys battery | grep temperature
