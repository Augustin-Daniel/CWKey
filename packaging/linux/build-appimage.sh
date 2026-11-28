#!/bin/sh
# AppImage di SunKey: packaging/linux/build-appimage.sh <cartella del publish linux-x64> <appimagetool> <uscita>
set -e
PUB="$1"; TOOL="$2"; OUT="$3"
HERE="$(dirname "$(readlink -f "$0")")"
APPDIR="$(mktemp -d)/SunKey.AppDir"
mkdir -p "$APPDIR/usr/bin" "$APPDIR/usr/share/applications" "$APPDIR/usr/share/icons/hicolor/512x512/apps"
cp -R "$PUB"/. "$APPDIR/usr/bin/"
chmod +x "$APPDIR/usr/bin/SunKey"
cp "$HERE/AppRun" "$APPDIR/AppRun"; chmod +x "$APPDIR/AppRun"
cp "$HERE/sunkey.desktop" "$APPDIR/sunkey.desktop"
cp "$HERE/sunkey.desktop" "$APPDIR/usr/share/applications/"
cp "$HERE/../icon.png" "$APPDIR/sunkey.png"
cp "$HERE/../icon.png" "$APPDIR/usr/share/icons/hicolor/512x512/apps/sunkey.png"
ln -sf sunkey.png "$APPDIR/.DirIcon"
ARCH=x86_64 "$TOOL" --appimage-extract-and-run --no-appstream "$APPDIR" "$OUT"
