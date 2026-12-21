#!/bin/sh
# Renders brand.html to assets/social-*.png with headless Chrome. Run from anywhere: tools/social/brand/render.sh
cd "$(dirname "$0")" || exit 1
CHROME="${CHROME:-/c/Program Files/Google/Chrome/Application/chrome.exe}"
OUT=../../../assets
shot() { # name css-width css-height query
  "$CHROME" --headless=new --disable-gpu --hide-scrollbars --force-device-scale-factor=2 \
    --window-size="$2,$3" --virtual-time-budget=3000 --allow-file-access-from-files \
    --screenshot="$(cygpath -w "$PWD/$OUT/$1" 2>/dev/null || echo "$PWD/$OUT/$1")" \
    "file:///$(cygpath -m "$PWD" 2>/dev/null || echo "$PWD")/brand.html?$4" >/dev/null 2>&1
  echo "$1"
}
shot social-avatar-1024x1024.png 512 512 "a=avatar"
# Facebook keeps photos up to 2048 px wide. Page cover is shown 2.63:1 on desktop, group cover 1.91:1 (cut to about 2.5:1 on desktop).
shot social-cover-facebook-page-2048x780.png 1024 390 "a=cover"
shot social-cover-facebook-group-2048x1070.png 1024 535 "a=cover"
shot social-cover-pinterest-1600x900.png 800 450 "a=cover"
