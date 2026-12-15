#!/bin/bash
set -e
cd -- "$(dirname -- "$0")"
dotnet build --no-incremental
dotnet run --no-build
