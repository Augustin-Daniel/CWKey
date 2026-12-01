#!/bin/sh
# CWKey.app universale (Apple Silicon e Intel) preparata su Linux:
#   packaging/macos/build-app-linux.sh <publish osx-arm64> <publish osx-x64> <versione> <rcodesign> <zip di uscita> [lipo]
# In Contents/MacOS: CWKey (piccolo avvio), CWKey-arm64 e CWKey-x64 (i due eseguibili single-file) e le dylib
# universali (quelle già universali si copiano, le altre si uniscono con lipo). Gli eseguibili stanno direttamente
# in Contents/MacOS, come vuole macOS per riconoscere il bundle dell'app.
# L'icona .icns si fa con Pillow; la firma ad hoc (necessaria su Apple Silicon) con rcodesign.
set -e
ARM="$1"; X64="$2"; VER="$3"; SIGN="$4"; OUT="$5"; LIPO="${6:-llvm-lipo}"
HERE="$(cd "$(dirname "$0")" && pwd)"
WORK="$(mktemp -d)"
APP="$WORK/CWKey.app"
M="$APP/Contents/MacOS"
mkdir -p "$M" "$APP/Contents/Resources"
cp "$ARM/CWKey" "$M/CWKey-arm64"
cp "$X64/CWKey" "$M/CWKey-x64"
for f in "$ARM"/*.dylib; do
  b="$(basename "$f")"
  if [ ! -e "$X64/$b" ] || cmp -s "$f" "$X64/$b"; then cp "$f" "$M/$b"
  else "$LIPO" -create "$f" "$X64/$b" -output "$M/$b"; fi
  "$LIPO" -archs "$M/$b"
done
for f in "$ARM"/*.txt "$ARM"/*.md; do [ -e "$f" ] && cp "$f" "$APP/Contents/Resources/"; done
cat > "$M/CWKey" <<'SH'
#!/bin/sh
# avvio di CWKey: versione Apple Silicon o Intel secondo il processore del Mac
DIR="$(cd "$(dirname "$0")" && pwd)"
if [ "$(sysctl -n hw.optional.arm64 2>/dev/null)" = "1" ]; then exec "$DIR/CWKey-arm64" "$@"; fi
exec "$DIR/CWKey-x64" "$@"
SH
sed "s/@VERSION@/$VER/g" "$HERE/Info.plist" > "$APP/Contents/Info.plist"
printf 'APPL????' > "$APP/Contents/PkgInfo"
python3 -c "from PIL import Image; Image.open('$HERE/../icon.png').save('$APP/Contents/Resources/CWKey.icns')"
find "$M" -type f -exec chmod 755 {} +
# firma ad hoc di ogni eseguibile e libreria Mach-O (l'avvio è uno script e non ha firma)
for f in "$M"/CWKey-arm64 "$M"/CWKey-x64 "$M"/*.dylib; do "$SIGN" sign "$f"; done
cp "$HERE/LEGGIMI.txt" "$WORK/LEGGIMI - README.txt"
(cd "$WORK" && zip -q -r -y "$OUT" "CWKey.app" "LEGGIMI - README.txt")
