#!/bin/bash
# For a phone build that runs out of memory. First start -Action Apk once: Unity writes the build plan (.dag) and is stopped.
# Then this compiles the C++ part without Unity open (about 15 minutes) and saves its record. Then start -Action Apk again.
# Only the library is asked for. The goal "Player" hangs after linking, because its next steps wait for Unity.
cd "$(dirname "$0")/../unity"
bee=/e/Unity/6000.3.31f1/Editor/Data/Tools/BuildPipeline/bee_backend.exe
dag=$(ls -t Library/Bee/Player*.dag | head -1)
so=$(grep -o 'Library/Bee/artifacts/Android/[a-z0-9]*/libil2cpp.so' "$dag.json" | head -1)
"$bee" -j "${JOBS:-3}" --dagfile="$dag" "$so" | tail -2
