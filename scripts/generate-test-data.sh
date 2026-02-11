#!/usr/bin/env bash
# Generate test data: valid progression + invalid per-field + invalid massive.
# Run from repo root: ./scripts/generate-test-data.sh
set -e
cd "$(dirname "$0")/.."
DOTNET="dotnet run --project tools/DataGenerator --"
ROOT="test-data"

echo "=== Valid datasets ==="
$DOTNET valid 1 1 "$ROOT/1-1"
$DOTNET valid 100 1000 "$ROOT/100-1000"
$DOTNET valid 1000 10000 "$ROOT/1000-10000"
$DOTNET valid 10000 100000 "$ROOT/10000-100000"
# Large (slow): valid 100000 1000000, valid 1000000 10000000

echo "=== Invalid accounts (single field/violation) ==="
$DOTNET invalid-accounts AccNumber empty "$ROOT/invalid/accounts_AccNumber_empty"
$DOTNET invalid-accounts AccNumber whitespace "$ROOT/invalid/accounts_AccNumber_whitespace"
$DOTNET invalid-accounts AccNumber tooshort "$ROOT/invalid/accounts_AccNumber_tooshort"
$DOTNET invalid-accounts ExposureTypeCovered notint "$ROOT/invalid/accounts_ExposureTypeCovered_notint"
$DOTNET invalid-accounts ExposureTypeCovered zero "$ROOT/invalid/accounts_ExposureTypeCovered_zero"
$DOTNET invalid-accounts PolInceptDate invaliddate "$ROOT/invalid/accounts_PolInceptDate_invaliddate"

echo "=== Invalid locations (single field/violation) ==="
$DOTNET invalid-locations AccNumber empty "$ROOT/invalid/locations_AccNumber_empty"
$DOTNET invalid-locations LocNumber zero "$ROOT/invalid/locations_LocNumber_zero"
$DOTNET invalid-locations LocNumber negative "$ROOT/invalid/locations_LocNumber_negative"
$DOTNET invalid-locations Latitude latoverflow "$ROOT/invalid/locations_Latitude_latoverflow"
$DOTNET invalid-locations Longitude lonoverflow "$ROOT/invalid/locations_Longitude_lonoverflow"

echo "=== Invalid massive ==="
mkdir -p "$ROOT/invalid-massive"
$DOTNET invalid-massive 100 1000 5 "$ROOT/invalid-massive/100-1000-5pct"

echo "Done."
