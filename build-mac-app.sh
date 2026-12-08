#!/usr/bin/env bash
set -euo pipefail

ROOT_DIR="$(cd "$(dirname "$0")" && pwd)"
DOTNET_BIN="${DOTNET_BIN:-$HOME/.dotnet/dotnet}"
APP_DIR="$ROOT_DIR/dist/BetterGI.app"
CONTENTS="$APP_DIR/Contents"
MACOS_DIR="$CONTENTS/MacOS"
RES_DIR="$CONTENTS/Resources"

echo "[1/3] Compiling libBgiMacNative.dylib (arm64)..."
clang -fobjc-arc -shared -fPIC -O2 -Wno-deprecated-declarations -Wno-unused-parameter \
  -framework Foundation \
  -framework AppKit \
  -framework CoreGraphics \
  -framework ApplicationServices \
  -framework ScreenCaptureKit \
  -framework CoreMedia \
  -framework CoreVideo \
  -o "$ROOT_DIR/MacNative/libBgiMacNative.dylib" \
  "$ROOT_DIR/MacNative/BgiMacNative.m"

echo "[2/3] Building BetterGenshinImpact.Mac (Release, osx-arm64)..."
"$DOTNET_BIN" build "$ROOT_DIR/BetterGenshinImpact.Mac/BetterGenshinImpact.Mac.csproj" \
  -c Release --no-restore --nologo -clp:ErrorsOnly

BUILD_OUT="$ROOT_DIR/BetterGenshinImpact.Mac/bin/Release/net10.0/osx-arm64"

echo "[3/3] Packaging $APP_DIR ..."
SAVED_CFG=""
if [ -f "$MACOS_DIR/User/config.json" ]; then
  SAVED_CFG="$(mktemp)"
  cp "$MACOS_DIR/User/config.json" "$SAVED_CFG"
fi
rm -rf "$APP_DIR"
mkdir -p "$MACOS_DIR" "$RES_DIR"

cp -R "$BUILD_OUT/"* "$MACOS_DIR/"
if [ -n "$SAVED_CFG" ] && [ -f "$SAVED_CFG" ]; then
  mkdir -p "$MACOS_DIR/User"
  cp "$SAVED_CFG" "$MACOS_DIR/User/config.json"
  rm -f "$SAVED_CFG"
fi
cp "$ROOT_DIR/BetterGenshinImpact/Resources/Images/logo.png" "$RES_DIR/logo.png" 2>/dev/null || true
chmod +x "$MACOS_DIR/BetterGI.Mac"

DOTNET_ROOT_PATH="${DOTNET_ROOT:-$HOME/.dotnet}"

cat > "$CONTENTS/Info.plist" <<EOF
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0">
<dict>
  <key>CFBundleName</key>
  <string>BetterGI</string>
  <key>CFBundleDisplayName</key>
  <string>BetterGI (PlayCover)</string>
  <key>CFBundleIdentifier</key>
  <string>com.bettergi.macos.playcover</string>
  <key>CFBundleVersion</key>
  <string>0.67.2</string>
  <key>CFBundleShortVersionString</key>
  <string>0.67.2-mac.1</string>
  <key>CFBundlePackageType</key>
  <string>APPL</string>
  <key>CFBundleExecutable</key>
  <string>BetterGI.Mac</string>
  <key>NSHighResolutionCapable</key>
  <true/>
  <key>LSEnvironment</key>
  <dict>
    <key>DOTNET_ROOT</key>
    <string>${DOTNET_ROOT_PATH}</string>
  </dict>
  <key>NSScreenCaptureUsageDescription</key>
  <string>BetterGI 需要录屏权限，通过 ScreenCaptureKit 捕获 PlayCover 原神游戏画面以进行图像识别。</string>
  <key>NSAppleEventsUsageDescription</key>
  <string>BetterGI 需要辅助功能权限，以向 PlayCover 原神键鼠插件发送按键与鼠标事件。</string>
</dict>
</plist>
EOF

SIGN_ID="${BGI_CODESIGN_ID:-}"
if [ -z "$SIGN_ID" ]; then
  if security find-identity -p codesigning 2>/dev/null | grep -q "BetterGI Local Dev"; then
    SIGN_ID="BetterGI Local Dev"
  else
    APPLE_DEV="$(security find-identity -v -p codesigning 2>/dev/null | grep "Apple Development" | /usr/bin/head -n 1 | sed -E 's/.*"([^"]+)".*/\1/' || true)"
    if [ -n "$APPLE_DEV" ]; then
      SIGN_ID="$APPLE_DEV"
    else
      SIGN_ID="-"
    fi
  fi
fi

echo "[4/4] Code-signing $APP_DIR (identity: $SIGN_ID)..."
codesign --force --deep --sign "$SIGN_ID" --identifier com.bettergi.macos.playcover "$APP_DIR"

echo "Done! App bundle ready at: $APP_DIR"
echo "Launch with: open \"$APP_DIR\""
