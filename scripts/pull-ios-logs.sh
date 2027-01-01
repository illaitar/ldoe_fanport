#!/bin/bash
# Pull persistent runtime logs (Documents/Logs/) from iPhone Shorrey into logs/ios/<timestamp>/
# Usage: scripts/pull-ios-logs.sh [output_dir]
set -euo pipefail

UDID="${LDOE_IOS_UDID:-00008150-000E15940C38401C}"
BID="com.illaitar.ldoe"
STAMP="$(date +%Y%m%d_%H%M%S)"
REPO_ROOT="$(cd "$(dirname "$0")/.." && pwd)"
OUT_DIR="${1:-$REPO_ROOT/logs/ios/$STAMP}"

mkdir -p "$OUT_DIR"

echo "[ios-logs] Pulling Documents/Logs from $UDID ($BID) -> $OUT_DIR"
xcrun devicectl device copy from \
  --device "$UDID" \
  --domain-type appDataContainer \
  --domain-identifier "$BID" \
  --source Documents/Logs \
  --destination "$OUT_DIR"

LATEST="$OUT_DIR/Logs/ldoe_latest.log"
[ -f "$LATEST" ] || LATEST="$OUT_DIR/ldoe_latest.log"

if [ -f "$LATEST" ]; then
  echo "=== Log Summary: $LATEST ($(wc -l < "$LATEST" | tr -d ' ') lines, $(du -h "$LATEST" | awk '{print $1}')) ==="
  head -n 10 "$LATEST"
  echo "--- Counts ---"
  echo "EXC: $(grep -c ' \[EXC\] ' "$LATEST" || true) | ERR: $(grep -c ' \[ERR\] ' "$LATEST" || true) | WRN: $(grep -c ' \[WRN\] ' "$LATEST" || true)"
  echo "--- Recent Errors/Exceptions (last 40 lines) ---"
  grep -n -E ' \[(EXC|ERR|ASR)\] ' "$LATEST" | tail -n 40 || true
else
  echo "[ios-logs] Files copied:"
  ls -laR "$OUT_DIR"
fi
