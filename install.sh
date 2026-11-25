#!/bin/sh
# Builds the ruleset and copies it into osu!lazer's user ruleset folder.
set -e
cd "$(dirname "$0")/Doosu/osu.Game.Rulesets.Doosu"
dotnet build -c Release -v quiet -nologo
DATA="${OSU_DATA:-$HOME/.local/share/osu}"
DEST="$DATA/rulesets"
mkdir -p "$DEST" "$DATA/doosu"
# osu! renames a ruleset that crashed to .broken and then says it is disabled.
rm -f "$DEST/osu.Game.Rulesets.Doosu.dll.broken"
# Never write over the file in place: a running osu! has it mapped into memory. Copy next to it, then swap it in with a
# rename: the running game keeps the old file, the next start gets the new one.
cp bin/Release/net10.0/osu.Game.Rulesets.Doosu.dll "$DEST/.doosu-new"
mv -f "$DEST/.doosu-new" "$DEST/osu.Game.Rulesets.Doosu.dll"
echo "Installed to $DEST - restart osu!lazer."
if ! ls "$DATA/doosu" | grep -qi '\.wad$'; then
    echo "No Doom game data yet: in osu!, open Settings > doosu! and press Download Freedoom (or put your own IWAD in $DATA/doosu)."
fi
