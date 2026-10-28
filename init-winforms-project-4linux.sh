#!/bin/bash

lab_name="lab02"

#cp template "$lab_name"
#
#dotnet restore "${lab_name}/${lab_name}.csproj"
for f in template/*/*; do
    echo "$f"
done
