#!/usr/bin/env bash
set -euo pipefail

VERSION=1.0.0.0
REPO=lachlansch/jellyfin-music-tracker
ZIP=musictracker_$VERSION.zip
GUID=$(grep -oP 'Guid.Parse\("\K[^"]+' Jellyfin.Plugin.Template/Plugin.cs)

dotnet publish Jellyfin.Plugin.Template -c Release -p:Version=$VERSION -p:AssemblyVersion=$VERSION -p:FileVersion=$VERSION
rm -f "$ZIP"
zip -j "$ZIP" Jellyfin.Plugin.Template/bin/Release/net10.0/publish/Jellyfin.Plugin.Template.dll
CHECKSUM=$(md5sum "$ZIP" | cut -d' ' -f1)

cat > manifest.json <<EOF
[
  {
    "guid": "$GUID",
    "name": "Music Tracker",
    "overview": "Logs music playback",
    "description": "Logs when songs start and stop.",
    "owner": "lachlansch",
    "category": "General",
    "versions": [
      {
        "version": "$VERSION",
        "changelog": "First release",
        "targetAbi": "12.4.0.0",
        "sourceUrl": "https://github.com/$REPO/releases/download/v$VERSION/$ZIP",
        "checksum": "$CHECKSUM",
        "timestamp": "$(date -u +%Y-%m-%dT%H:%M:%SZ)"
      }
    ]
  }
]
EOF

grep -qxF '*.zip' .gitignore || printf '\n*.zip\n' >> .gitignore
git add .
git commit -m "Release $VERSION"
git push
gh release create "v$VERSION" "$ZIP" --repo "$REPO" --title "$VERSION" --notes "First release"
