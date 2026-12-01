#!/bin/sh
# CWKey.app universale (Apple Silicon e Intel) preparata su Linux:
#   packaging/macos/build-app-linux.sh <publish osx-arm64> <publish osx-x64> <versione> <rcodesign> <zip di uscita>
# Contents/MacOS/CWKey è un piccolo avvio che sceglie arm64/CWKey o x64/CWKey secondo il Mac.
# L'icona .icns si fa con Pillow; la firma ad hoc (necessaria su Apple Silicon) con rcodesign.
set -e
ARM="$1"; X64="$2"; VER="$3"; SIGN="$4"; OUT="$5"
HERE="$(cd "$(dirname "$0")" && pwd)"
WORK="$(mktemp -d)"
APP="$WORK/CWKey.app"
mkdir -p "$APP/Contents/MacOS/arm64" "$APP/Contents/MacOS/x64" "$APP/Contents/Resources"
cp -R "$ARM"/. "$APP/Contents/MacOS/arm64/"
cp -R "$X64"/. "$APP/Contents/MacOS/x64/"
# in Contents/MacOS ci va solo codice (eseguibili e dylib): altri file perdono la firma nello zip e macOS dice che l'app è danneggiata
for d in arm64 x64; do
  for f in "$APP/Contents/MacOS/$d/"*.txt "$APP/Contents/MacOS/$d/"*.md "$APP/Contents/MacOS/$d/"*.pdb; do
    [ -e "$f" ] || continue
    case "$f" in *.pdb) rm -f "$f" ;; *) mv -f "$f" "$APP/Contents/Resources/" ;; esac
  done
done
cat > "$APP/Contents/MacOS/CWKey" <<'SH'
#!/bin/sh
# avvio di CWKey: versione Apple Silicon o Intel secondo il processore del Mac
DIR="$(cd "$(dirname "$0")" && pwd)"
if [ "$(sysctl -n hw.optional.arm64 2>/dev/null)" = "1" ]; then exec "$DIR/arm64/CWKey" "$@"; fi
exec "$DIR/x64/CWKey" "$@"
SH
sed "s/@VERSION@/$VER/g" "$HERE/Info.plist" > "$APP/Contents/Info.plist"
printf 'APPL????' > "$APP/Contents/PkgInfo"
python3 -c "from PIL import Image; Image.open('$HERE/../icon.png').save('$APP/Contents/Resources/CWKey.icns')"
find "$APP/Contents/MacOS" -type f -exec chmod 755 {} +
# firma ad hoc di ogni eseguibile e libreria Mach-O (l'avvio è uno script e non ha firma)
find "$APP/Contents/MacOS" -type f \( -name CWKey -o -name '*.dylib' \) ! -path "$APP/Contents/MacOS/CWKey" | while read -r f; do "$SIGN" sign "$f"; done
cp "$HERE/LEGGIMI.txt" "$WORK/LEGGIMI - README.txt"
(cd "$WORK" && zip -q -r -y "$OUT" "CWKey.app" "LEGGIMI - README.txt")
