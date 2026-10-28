#!/bin/bash

lab_name="lab02"

#cp template "$lab_name"
#
#dotnet restore "${lab_name}/${lab_name}.csproj"

find template \
    -maxdepth 2 \
    -type f -name 'template*' \
    -exec sh -c 'for f; do echo $f; done' \
    _ {} +
