#!/bin/bash

##################### Download C++ WebUI Linux #####################

URL="https://github.com/webui-dev/webui/releases/download/nightly/webui-linux-gcc-x64.zip"
TARGET="WebUISharp/native/linux-x64"

mkdir -p "$TARGET"
curl -sL "$URL" -o webui-linux-x64.zip
unzip -q webui-linux-x64.zip
mv webui-linux-gcc-x64/* "$TARGET/"
rm -rf webui-linux-gcc-x64 webui-linux-x64.zip
echo "✅ Successfully"

##################### Download C++ WebUI Windows #####################

URL="https://github.com/webui-dev/webui/releases/download/nightly/webui-windows-msvc-x64.zip"
TARGET="WebUISharp/native/win-x64"

mkdir -p "$TARGET"
curl -sL "$URL" -o webui-win-x64.zip
unzip -q webui-win-x64.zip
mv webui-windows-msvc-x64/* "$TARGET/"
rm -rf webui-windows-msvc-x64 webui-win-x64.zip
echo "✅ Successfully"

##################### Download libcaesium native binary #####################

URL="https://github.com/VinhTin-AQUA/libcaesium/releases/download/libcaesium_native_bin_v1.0.0/libcaesium.zip"
OUTPUT_FILE="libcaesium.zip"
DEST_DIR="."

curl -L -o "$DEST_DIR/$OUTPUT_FILE" "$URL"
unzip libcaesium.zip

cp native-binaries/linux-x86_64/libcaesium.so CaesiumSharp/native/linux-x64/ 
cp native-binaries/windows-x86_64/caesium.dll CaesiumSharp/native/win-x64/ 
cp native-binaries/linux-aarch64/libcaesium.so CaesiumSharp/native/android-arm64/ 
echo "Done!"






















