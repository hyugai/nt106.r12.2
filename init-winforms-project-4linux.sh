#!/bin/bash

lab_name="lab03"

copy_template() {
    cp -r template "$1"

    find . \
        -type d -regextype egrep -regex './template/(bin|obj)$' \
        -exec rm -r {} +
}

# change any files prefixed with "template"
rename_files() {
    # -d '' (use null char \0 as delimeter)
    # -t (remove trailing char)
    mapfile -d '' -t files < <(
        # -print0 (matches separated by null char \0)
        find "$1" \
            -maxdepth 2 \
            -type f -name 'template*' \
            -print0

    )

    for item in "${files[@]}"; do
        new_name=$(
            echo "$item" |
                # -v new="$1" (pass variable new to positional param $1)
                awk -v new="$1" \
                    '{ sub("template", new); print }'
        )

        mv "$item" "$new_name"
    done
}

copy_template $lab_name
rename_files $lab_name
