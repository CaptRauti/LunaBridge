#!/usr/bin/env bash
# USB-Scan fuer die Luna-USB-Frage (LunaBridge).
#   ./usb-scan.sh snapshot   -> Baseline der aktuellen Geraetelandschaft
#   ./usb-scan.sh diff       -> Baseline vs. jetzt (das neu angesteckte Geraet)
# Basiert auf pnputil (schnell), nicht auf Get-PnpDevice (haengt hier).
set -u
HERE="$(cd "$(dirname "$0")" && pwd)"
BASE="${BASE:-$HERE/usb-baseline.tsv}"

scan() {
  MSYS_NO_PATHCONV=1 pnputil /enum-devices /connected 2>/dev/null \
  | iconv -f CP850 -t UTF-8//TRANSLIT 2>/dev/null \
  | awk '
      /^Instanz-ID:/          { id=substr($0,index($0,":")+1);   gsub(/^[ \t]+|[ \t\r]+$/,"",id);   next }
      /^Ger.tebeschreibung:/  { de=substr($0,index($0,":")+1);   gsub(/^[ \t]+|[ \t\r]+$/,"",de);   next }
      /^Klassenname:/         { cl=substr($0,index($0,":")+1);   gsub(/^[ \t]+|[ \t\r]+$/,"",cl);   next }
      /^Status:/              { st=substr($0,index($0,":")+1);   gsub(/^[ \t]+|[ \t\r]+$/,"",st);
                                if (id!="") printf "%s\t%s\t%s\t%s\n", cl, de, st, id; id="" }
    ' | LC_ALL=C sort
}

case "${1:-snapshot}" in
  snapshot)
    scan > "$BASE"
    echo "Baseline: $(wc -l < "$BASE") Geraete -> $BASE"
    echo
    echo "Insta360-Vendor (2E1A) aktuell angesteckt:"
    grep -F 'VID_2E1A' "$BASE" | sed 's/^/  /' || echo "  (keins)"
    echo
    echo "Kameras / Audio-Endpunkte aktuell:"
    awk -F'\t' '$1=="Camera"||$1=="Image"||$1=="AudioEndpoint"||$1=="MEDIA"' "$BASE" | sed 's/^/  /'
    ;;
  diff)
    [ -f "$BASE" ] || { echo "Keine Baseline: erst './usb-scan.sh snapshot' laufen lassen."; exit 1; }
    NOW="$(scan)"
    echo "=== NEU seit Baseline ==="
    LC_ALL=C comm -13 <(cut -f4 "$BASE" | LC_ALL=C sort) <(printf '%s\n' "$NOW" | cut -f4 | LC_ALL=C sort) > /tmp/_new.ids
    printf '%s\n' "$NOW" | awk -F'\t' 'NR==FNR{n[$1];next} ($4 in n)' /tmp/_new.ids - | sed 's/^/  /'
    echo
    echo "=== WEG seit Baseline ==="
    LC_ALL=C comm -23 <(cut -f4 "$BASE" | LC_ALL=C sort) <(printf '%s\n' "$NOW" | cut -f4 | LC_ALL=C sort) > /tmp/_gone.ids
    awk -F'\t' 'NR==FNR{g[$1];next} ($4 in g)' /tmp/_gone.ids "$BASE" | sed 's/^/  /'
    echo
    echo "=== Interface-Untergeraete der neuen USB-Geraete (-> UVC/UAC/CDC/vendor) ==="
    while read -r vidpid; do
      [ -n "$vidpid" ] || continue
      echo "  --- $vidpid"
      printf '%s\n' "$NOW" | grep -F "$vidpid" | sed 's/^/    /'
    done < <(awk -F'\t' 'NR==FNR{n[$1];next} ($4 in n && $4 ~ /^USB\\\\VID_/)' /tmp/_new.ids - <<< "$NOW" \
             | awk -F'\t' '{ split($4,a,"\\\\"); print a[2] }' | sort -u)
    ;;
  *) echo "Usage: $0 [snapshot|diff]"; exit 2 ;;
esac
