#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")"
mkdir -p build
work=$(mktemp -d "$PWD/build/run.XXXXXX")
app="$work/PasteEx TXT.app"
bin="$app/Contents/MacOS/PasteExTxt"
mkdir -p "$app/Contents/MacOS" "$app/Contents/Resources" "$work/Paper.iconset"
for arch in arm64 x86_64; do
  xcrun swiftc -swift-version 5 -O -target "$arch-apple-macosx13.0" main.swift -o "$work/$arch"
done
lipo -create "$work/arm64" "$work/x86_64" -output "$bin"
lipo -verify_arch arm64 x86_64 "$bin"
for n in 16 32 128 256 512; do
  sips -z "$n" "$n" ../Attachment/Paper.png --out "$work/Paper.iconset/icon_${n}x${n}.png" >/dev/null
  sips -z "$((n*2))" "$((n*2))" ../Attachment/Paper.png --out "$work/Paper.iconset/icon_${n}x${n}@2x.png" >/dev/null
done
iconutil -c icns "$work/Paper.iconset" -o "$app/Contents/Resources/Paper.icns"
cp Info.plist "$app/Contents/"
plutil -lint "$app/Contents/Info.plist"
codesign --force --sign - "$app"
codesign --verify --strict "$app"
"$bin" --test
ditto -c -k --keepParent "$app" build/PasteExTXT-macOS.zip
echo "Output: $PWD/build/PasteExTXT-macOS.zip"
