#!/bin/bash

repoName="$1"
hash=$(git rev-parse --short HEAD)

fullTag="${repoName}/uncledean:${hash}" 

docker build -t fullTag -f ./Dockerfile ../UncleDean/. >&2

printf "%s" "$fullTag"