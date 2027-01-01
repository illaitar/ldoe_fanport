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

# Compress 35 MB refs.dec -> 3.5 MB refs.dec.gz inside exported iOS bundle (decompressed once on first launch in ~25ms)
REFS_DEC="$XCODE_DIR/Data/Raw/refs/ba639bf1d655ab47edd76b26087c113e.refs.dec"
if [ -f "$REFS_DEC" ]; then
  gzip -6 -c "$REFS_DEC" > "${REFS_DEC}.gz.tmp"
  mv "${REFS_DEC}.gz.tmp" "${REFS_DEC}.gz"
  rm -f "$REFS_DEC"
  echo "[ios-install] Compressed refs.dec -> refs.dec.gz ($(du -h "${REFS_DEC}.gz" | awk '{print $1}'), saved ~31 MB)"
fi

# Optional Apple HW HEIC -> Metal GPU ASTC texture packing (shrinks iOS bundle 130+ MB!)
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
else
  EXTRA_XCODE_FLAGS+=(
    "DEAD_CODE_STRIPPING=YES"
    "COMPILER_INDEX_STORE_ENABLE=NO"
  )
fi
JOBS=$(sysctl -n hw.ncpu 2>/dev/null || echo 8)

# Guard against Unity append-mode Xcode export duplicating buildPhases (e.g. GameAssembly Run Script)
PBXPROJ="$XCODE_DIR/Unity-iPhone.xcodeproj/project.pbxproj"
if [ -f "$PBXPROJ" ]; then
  python3 - "$PBXPROJ" <<'PY'
import re, sys
p = sys.argv[1]
txt = open(p, encoding="utf-8").read()
def dedup_phases(m):
    seen = set()
    out = []
    for line in m.group(2).splitlines(True):
        key = line.strip()
        if key and key in seen:
            continue
        if key:
            seen.add(key)
        out.append(line)
    return m.group(1) + "".join(out) + m.group(3)
new_txt = re.sub(r"(buildPhases\s*=\s*\(\n)([\s\S]*?)(\n\s*\);)", dedup_phases, txt)
if new_txt != txt:
    open(p, "w", encoding="utf-8").write(new_txt)
    print("[ios-install] Deduplicated duplicate buildPhases in project.pbxproj")
PY
fi

# Optional ccache acceleration for Unity IL2CPP C++ compilation (5-15x faster incremental Xcode builds)
if [ "${LDOE_NO_CCACHE:-0}" != "1" ] && command -v ccache >/dev/null 2>&1; then
  REAL_TC="$(xcode-select -p)/Toolchains/XcodeDefault.xctoolchain"
  CCACHE_TC="/tmp/ldoe_ccache_toolchain"
  if [ -x "$REAL_TC/usr/bin/clang++" ]; then
    mkdir -p "$CCACHE_TC/usr/bin"
    for sub in include lib libexec share; do
      [ -e "$REAL_TC/usr/$sub" ] && [ ! -e "$CCACHE_TC/usr/$sub" ] && ln -s "$REAL_TC/usr/$sub" "$CCACHE_TC/usr/$sub"
    done
    for tool in "$REAL_TC/usr/bin/"*; do
      tname="$(basename "$tool")"
      if [ "$tname" = "clang" ] || [ "$tname" = "clang++" ]; then
        continue
      fi
      [ ! -e "$CCACHE_TC/usr/bin/$tname" ] && ln -s "$tool" "$CCACHE_TC/usr/bin/$tname"
    done
    cat << EOF > "$CCACHE_TC/usr/bin/clang"
#!/bin/sh
export CCACHE_MAXSIZE="\${CCACHE_MAXSIZE:-15G}"
export CCACHE_NOHASHDIR=1
export CCACHE_BASEDIR="$XCODE_DIR"
export CCACHE_SLOPPINESS="\${CCACHE_SLOPPINESS:-pch_defines,time_macros,clang_index_store,include_file_mtime}"
exec "$(command -v ccache)" "$REAL_TC/usr/bin/clang" "\$@"
EOF
    cat << EOF > "$CCACHE_TC/usr/bin/clang++"
#!/bin/sh
export CCACHE_MAXSIZE="\${CCACHE_MAXSIZE:-15G}"
export CCACHE_NOHASHDIR=1
export CCACHE_BASEDIR="$XCODE_DIR"
export CCACHE_SLOPPINESS="\${CCACHE_SLOPPINESS:-pch_defines,time_macros,clang_index_store,include_file_mtime}"
exec "$(command -v ccache)" "$REAL_TC/usr/bin/clang++" "\$@"
EOF
    chmod +x "$CCACHE_TC/usr/bin/clang" "$CCACHE_TC/usr/bin/clang++"
    # Point ONLY Unity's IL2CPP Bee Run-Script phase to the ccache toolchain wrapper (leaves Xcode ObjC/Metal/ld untouched).
    python3 - "$XCODE_DIR/Unity-iPhone.xcodeproj/project.pbxproj" "$CCACHE_TC" << 'PYEOF'
import sys, pathlib
p = pathlib.Path(sys.argv[1])
tc = sys.argv[2]
txt = p.read_text(encoding="utf-8")
marker = '--tool-chain-path=\\"$UNITY_TOOLCHAIN_DIR\\"'
target = f'--tool-chain-path=\\"{tc}\\"'
if marker in txt:
    p.write_text(txt.replace(marker, target), encoding="utf-8")
    print(f"[ios-install] Patched IL2CPP Bee phase to use ccache toolchain wrapper ({tc})")
elif target in txt:
    print(f"[ios-install] IL2CPP Bee phase already uses ccache toolchain wrapper ({tc})")
PYEOF
    EXTRA_XCODE_FLAGS+=(
      "CC=$CCACHE_TC/usr/bin/clang"
      "CXX=$CCACHE_TC/usr/bin/clang++"
    )
    echo "[ios-install] ccache enabled ($(ccache --version | head -n 1))"
  fi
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

# Strip ~127 MB of non-global IL2CPP symbols from UnityFramework in Release builds and cleanly re-sign
UFW="$APP/Frameworks/UnityFramework.framework/UnityFramework"
if [ "${LDOE_DEV_BUILD:-0}" != "1" ] && [ -f "$UFW" ]; then
  SIGN_ID=$(codesign -dvv "$APP" 2>&1 | sed -n 's/^Authority=//p' | head -n 1 || true)
  if [ -n "$SIGN_ID" ]; then
    BEFORE_UFW=$(du -sh "$UFW" | awk '{print $1}')
    strip -S -x "$UFW"
    AFTER_UFW=$(du -sh "$UFW" | awk '{print $1}')
    codesign --force --sign "$SIGN_ID" --timestamp=none "$APP/Frameworks/UnityFramework.framework"
    codesign --force --sign "$SIGN_ID" --timestamp=none --preserve-metadata=entitlements "$APP"
    echo "[ios-install] Stripped UnityFramework: $BEFORE_UFW -> $AFTER_UFW (re-signed with $SIGN_ID)"
  fi
fi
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
