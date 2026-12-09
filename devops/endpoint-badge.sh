#!/bin/sh
# Usage: endpoint-badge.sh <endpoints.txt> <badge.svg>
# Reads the report written by the integration tests and draws a badge:
# all endpoints, endpoints a sandbox call succeeded for, endpoints covered but refused by the sandbox.
set -eu

report="$1"
out="$2"

total=$(grep -c -E '^(OK|REFUSED|NOT-RUN|MISSING|STALE) ' "$report" || true)
ok=$(grep -c -E '^OK ' "$report" || true)
limited=$(grep -c -E '^(REFUSED|NOT-RUN) ' "$report" || true)

label="endpoints $total"
value="$ok passing | $limited sandbox-limited"

# Green from 80 % passing or sandbox-limited, yellow from 50 %, red below.
share=0
[ "$total" -gt 0 ] && share=$(( (ok + limited) * 100 / total ))
if [ "$share" -ge 80 ]; then color="#4c1"; elif [ "$share" -ge 50 ]; then color="#dfb317"; else color="#e05d44"; fi

lw=$(( ${#label} * 7 + 10 ))
vw=$(( ${#value} * 7 + 10 ))
w=$(( lw + vw ))

cat > "$out" <<SVG
<svg xmlns="http://www.w3.org/2000/svg" width="$w" height="20" role="img" aria-label="$label: $value">
  <linearGradient id="s" x2="0" y2="100%"><stop offset="0" stop-color="#bbb" stop-opacity=".1"/><stop offset="1" stop-opacity=".1"/></linearGradient>
  <clipPath id="r"><rect width="$w" height="20" rx="3" fill="#fff"/></clipPath>
  <g clip-path="url(#r)">
    <rect width="$lw" height="20" fill="#555"/>
    <rect x="$lw" width="$vw" height="20" fill="$color"/>
    <rect width="$w" height="20" fill="url(#s)"/>
  </g>
  <g fill="#fff" text-anchor="middle" font-family="Verdana,Geneva,DejaVu Sans,sans-serif" font-size="11">
    <text x="$(( lw / 2 ))" y="14">$label</text>
    <text x="$(( lw + vw / 2 ))" y="14">$value</text>
  </g>
</svg>
SVG
