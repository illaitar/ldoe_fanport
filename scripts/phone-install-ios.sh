#!/bin/bash
# Build Release .app/.ipa from exported Unity iOS Xcode project and install OVER existing app on iPhone.
# Always refreshes the 7-day Personal Team provisioning profile for com.illaitar.ldoe only (never touches plastinka).
# Usage: scripts/phone-install-ios.sh [build_number]
set -euo pipefail

N="${1:-1}"
UDID="${LDOE_IOS_UDID:-00008150-000E15940C38401C}"
TEAM_ID="${LDOE_IOS_TEAM_ID:-736N9CRYS5}"
BID="com.illaitar.ldoe"
XCODE_DIR="${LDOE_IOS_XCODE_OUT:-/tmp/ldoe_ios_xcode}"
DD="${LDOE_IOS_DD:-/tmp/ldoe_ios_dd}"
READY_DIR="${LDOE_IOS_READY:-/tmp/ldoe_ios_ready}"
PROFILES="$HOME/Library/Developer/Xcode/UserData/Provisioning Profiles"

[ -d "$XCODE_DIR/Unity-iPhone.xcodeproj" ] || {
  echo "ERROR: Missing Xcode project at $XCODE_DIR/Unity-iPhone.xcodeproj"
  echo "Run Unity export first: LdoeAddressablesBuilder.BuildiOSXcodeProject"
  exit 1
}

# 1. Move cached provisioning profiles for com.illaitar.ldoe ONLY so Xcode mints a fresh 7-day profile.
RUNP="/tmp/ldoe_ios_old_profiles/run-$N-$(date +%Y%m%d-%H%M%S)"
mkdir -p "$RUNP"
moved=0
for f in "$PROFILES"/*.mobileprovision; do
  [ -e "$f" ] || continue
  if security cms -D -i "$f" 2>/dev/null | grep -q "${TEAM_ID}\.${BID}<"; then
    mv "$f" "$RUNP/"
    moved=$((moved + 1))
  fi
done
echo "[ios-install] Cached LDOE profiles moved aside: $moved"
restore_profiles() {
  for f in "$RUNP"/*.mobileprovision; do
    [ -e "$f" ] && mv "$f" "$PROFILES/"
  done
  return 0
}

# 2. Strip paid capabilities unsupported by Personal Team (e.g. Game Center) & patch Info.plist.
for ent in "$XCODE_DIR"/*.entitlements; do
  [ -e "$ent" ] || continue
  /usr/libexec/PlistBuddy -c "Delete :com.apple.developer.game-center" "$ent" 2>/dev/null || true
  /usr/libexec/PlistBuddy -c "Delete :aps-environment" "$ent" 2>/dev/null || true
  echo "[ios-install] Cleaned Personal Team entitlements in $(basename "$ent")"
done

PLIST="$XCODE_DIR/Info.plist"
set_plist() {
  local key="$1" type="$2" val="$3"
  /usr/libexec/PlistBuddy -c "Set :$key $val" "$PLIST" 2>/dev/null \
    || /usr/libexec/PlistBuddy -c "Add :$key $type $val" "$PLIST"
}
set_plist "CADisableMinimumFrameDurationOnPhone" bool true
set_plist "UIFileSharingEnabled" bool true
set_plist "LSSupportsOpeningDocumentsInPlace" bool true
set_plist "UIRequiresFullScreen" bool true
set_plist "CFBundleDisplayName" string "Last Day on Earth"
set_plist "CFBundleVersion" string "$N"
echo "[ios-install] Patched Info.plist (120Hz ProMotion + Documents sharing + build $N)"

# Optional Apple HW HEIC -> Metal GPU ASTC texture packing (shrinks iOS bundle 400-500 MB!)
if [ "${LDOE_PACK_HEIC:-0}" = "1" ] && [ -d "$XCODE_DIR/Data/Raw/aa/iOS" ]; then
  REPO_ROOT="$(cd "$(dirname "$0")/.." && pwd)"
  if [ -x "$REPO_ROOT/artifacts/tools_venv/bin/python" ] && [ -x "$REPO_ROOT/artifacts/metal_tex/ldoetex_packer" ]; then
    echo "[ios-install] Packing safe 3D textures into Apple HW HEIC ldoetex.pack (q=${LDOE_HEIC_QUALITY:-0.72})..."
    "$REPO_ROOT/artifacts/tools_venv/bin/python" "$REPO_ROOT/tools/metal_tex_codec/pack_ldoetex.py" \
      "$XCODE_DIR/Data/Raw/aa/iOS" \
      "$XCODE_DIR/Data/Raw/ldoetex.pack" \
      --quality "${LDOE_HEIC_QUALITY:-0.72}" \
      --compression "${LDOE_HEIC_COMP:-lz4}"
  else
    echo "[ios-install] WARN: LDOE_PACK_HEIC=1 requested but tools_venv or ldoetex_packer missing; skipping"
  fi
fi

# 3. Build device .app via xcodebuild with automatic signing (fast Debug/dwarf for LDOE_DEV_BUILD=1).
mkdir -p "$READY_DIR"
BUILD_LOG="$READY_DIR/xcodebuild-$N.log"
XCODE_CFG="Release"
EXTRA_XCODE_FLAGS=()
if [ "${LDOE_DEV_BUILD:-0}" = "1" ]; then
  XCODE_CFG="ReleaseForRunning"
  EXTRA_XCODE_FLAGS+=(
    "DEBUG_INFORMATION_FORMAT=dwarf"
    "GCC_OPTIMIZATION_LEVEL=1"
    "ENABLE_BITCODE=NO"
    "COMPILER_INDEX_STORE_ENABLE=NO"
  )
fi
JOBS=$(sysctl -n hw.ncpu 2>/dev/null || echo 8)

# Optional ccache acceleration for Unity IL2CPP C++ compilation (3-8x faster incremental Xcode builds)
if [ "${LDOE_NO_CCACHE:-0}" != "1" ] && command -v ccache >/dev/null 2>&1; then
  CCACHE_BIN="/tmp/ldoe_ccache_bin"
  mkdir -p "$CCACHE_BIN"
  cat << 'EOF' > "$CCACHE_BIN/clang-ccache"
#!/bin/sh
export CCACHE_MAXSIZE="${CCACHE_MAXSIZE:-10G}"
export CCACHE_SLOPPINESS="${CCACHE_SLOPPINESS:-pch_defines,time_macros,clang_index_store,include_file_mtime}"
exec ccache /usr/bin/clang "$@"
EOF
  cat << 'EOF' > "$CCACHE_BIN/clang++-ccache"
#!/bin/sh
export CCACHE_MAXSIZE="${CCACHE_MAXSIZE:-10G}"
export CCACHE_SLOPPINESS="${CCACHE_SLOPPINESS:-pch_defines,time_macros,clang_index_store,include_file_mtime}"
exec ccache /usr/bin/clang++ "$@"
EOF
  chmod +x "$CCACHE_BIN/clang-ccache" "$CCACHE_BIN/clang++-ccache"
  EXTRA_XCODE_FLAGS+=(
    "CC=$CCACHE_BIN/clang-ccache"
    "CXX=$CCACHE_BIN/clang++-ccache"
  )
  echo "[ios-install] ccache enabled ($(ccache --version | head -n 1))"
fi

build_app() {
  xcodebuild \
    -project "$XCODE_DIR/Unity-iPhone.xcodeproj" \
    -scheme "Unity-iPhone" \
    -configuration "$XCODE_CFG" \
    -destination "generic/platform=iOS" \
    -derivedDataPath "$DD" \
    -jobs "$JOBS" \
    DEVELOPMENT_TEAM="$TEAM_ID" \
    CODE_SIGN_STYLE=Automatic \
    "${EXTRA_XCODE_FLAGS[@]}" \
    "$@" \
    build > "$BUILD_LOG" 2>&1
}

echo "[ios-install] Building $XCODE_CFG iOS app via xcodebuild (-jobs $JOBS)..."
if ! build_app -allowProvisioningUpdates; then
  if grep -q "No Accounts" "$BUILD_LOG"; then
    restore_profiles
    echo "[ios-install] WARNING: No Apple ID signed in to Xcode — retrying with previous profile"
    build_app || { restore_profiles; tail -n 60 "$BUILD_LOG"; exit 1; }
  else
    restore_profiles
    tail -n 60 "$BUILD_LOG"
    exit 1
  fi
fi

APP=$(find "$DD/Build/Products/${XCODE_CFG}-iphoneos" "$DD/Build/Products/Release-iphoneos" -maxdepth 1 -name "*.app" -print -quit 2>/dev/null || true)
[ -n "$APP" ] && [ -d "$APP" ] || { echo "ERROR: Built .app not found in $DD/Build/Products/"; exit 1; }
echo "[ios-install] Built app: $APP ($(du -sh "$APP" | awk '{print $1}'))"

codesign --verify --deep --strict "$APP"
echo "[ios-install] codesign verify PASSED"

# 4. Verify fresh provisioning profile expiration (>= 6 days ahead).
PROV="$APP/embedded.mobileprovision"
if [ -f "$PROV" ]; then
  exp=$(security cms -D -i "$PROV" | plutil -extract ExpirationDate raw -o - -)
  ts=$(TZ=UTC date -j -f "%Y-%m-%dT%H:%M:%SZ" "$exp" +%s)
  need=$(( $(date +%s) + 6 * 86400 ))
  echo "[ios-install] Provisioning profile valid until: $exp"
  [ "$ts" -ge "$need" ] || { echo "ERROR: Provisioning profile expires too soon ($exp)"; exit 1; }
fi

# 5. Wait for paired iPhone, install OVER existing app (preserving saves), and launch.
echo "[ios-install] Checking device $UDID..."
for i in $(seq 1 15); do
  if xcrun devicectl list devices 2>/dev/null | grep "$UDID" | grep -q "available (paired)"; then
    break
  fi
  echo "[ios-install] Waiting for iPhone $UDID..."
  sleep 2
done

INSTALL_LOG="$READY_DIR/install-$N.log"
echo "[ios-install] Installing onto iPhone $UDID..."
xcrun devicectl device install app --device "$UDID" "$APP" > "$INSTALL_LOG" 2>&1 \
  || { cat "$INSTALL_LOG"; exit 1; }
cat "$INSTALL_LOG"

echo "[ios-install] Launching $BID on iPhone..."
for i in 1 2 3 4; do
  if xcrun devicectl device process launch --device "$UDID" "$BID" 2>&1 | tee "$READY_DIR/launch-$N.log" | grep -q "Launched"; then
    echo "[ios-install] Launched successfully!"
    break
  fi
  sleep 5
done
