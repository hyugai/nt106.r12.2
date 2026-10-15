#!/bin/bash

proj_name="Lab02"

dotnet new winforms -n "${proj_name}"

sed -i '7i\<EnableWindowsTargeting>true</EnableWindowsTargeting>' "${proj_name}/${proj_name}.csproj"

dotnet restore "${proj_name}/${proj_name}.csproj"

dotnet build "${proj_name}/${proj_name}.csproj"
