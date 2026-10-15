#!/bin/bash

lab_name="lab02"
assignments_count="5"

mkdir "${lab_name}/forms"
touch "${lab_name}/forms/"{menu,menu.Designer}".cs"

for ((i = 1; i <= assignments_count; i++)); do
    touch "${lab_name}/forms/${lab_name}-bai0"{$i,$i.Designer}".cs"
done
