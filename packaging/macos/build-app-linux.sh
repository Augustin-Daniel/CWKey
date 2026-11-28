#!/bin/sh
# SunKey.app per macOS preparato su Linux: packaging/macos/build-app-linux.sh <publish osx-*> <versione> <rcodesign> <zip di uscita>
# L'icona .icns si fa con Pillow; la firma ad hoc (necessaria su Apple Silicon) con rcodesign.
set -e
PUB="$1"; VER="$2"; SIGN="$3"; OUT="$4"
HERE="$(cd "$(dirname "$0")" && pwd)"
WORK="$(mktemp -d)"
APP="$WORK/SunKey.app"
mkdir -p "$APP/Contents/MacOS" "$APP/Contents/Resources"
cp -R "$PUB"/. "$APP/Contents/MacOS/"
sed "s/@VERSION@/$VER/g" "$HERE/Info.plist" > "$APP/Contents/Info.plist"
python3 -c "from PIL import Image; Image.open('$HERE/../icon.png').save('$APP/Contents/Resources/SunKey.icns')"
chmod +x "$APP/Contents/MacOS/SunKey"
"$SIGN" sign "$APP"
(cd "$WORK" && zip -q -r -y "$OUT" "SunKey.app")
