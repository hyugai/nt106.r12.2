#!/bin/bash

lab_name="lab02"

dotnet new winforms -n "${lab_name}"

sed -i '7i\<EnableWindowsTargeting>true</EnableWindowsTargeting>' "${lab_name}/${lab_name}.csproj"

dotnet restore "${lab_name}/${lab_name}.csproj"

dotnet build "${lab_name}/${lab_name}.csproj"
