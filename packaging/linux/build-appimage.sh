#!/bin/sh
# AppImage di HF Sun CW: packaging/linux/build-appimage.sh <cartella del publish linux-x64> <appimagetool> <uscita>
set -e
PUB="$1"; TOOL="$2"; OUT="$3"
HERE="$(dirname "$(readlink -f "$0")")"
APPDIR="$(mktemp -d)/HF-Sun-CW.AppDir"
mkdir -p "$APPDIR/usr/bin" "$APPDIR/usr/share/applications" "$APPDIR/usr/share/icons/hicolor/512x512/apps"
cp -R "$PUB"/. "$APPDIR/usr/bin/"
chmod +x "$APPDIR/usr/bin/HF-Sun-CW"
cp "$HERE/AppRun" "$APPDIR/AppRun"; chmod +x "$APPDIR/AppRun"
cp "$HERE/hf-sun-cw.desktop" "$APPDIR/hf-sun-cw.desktop"
cp "$HERE/hf-sun-cw.desktop" "$APPDIR/usr/share/applications/"
cp "$HERE/../icon.png" "$APPDIR/hf-sun-cw.png"
cp "$HERE/../icon.png" "$APPDIR/usr/share/icons/hicolor/512x512/apps/hf-sun-cw.png"
ln -sf hf-sun-cw.png "$APPDIR/.DirIcon"
ARCH=x86_64 "$TOOL" --appimage-extract-and-run --no-appstream "$APPDIR" "$OUT"
