#!/bin/bash
# Usage: ./run_image.sh [github_username]
# If username provided, runs from GHCR. Otherwise runs local image.

IMAGE_NAME="lab2-bola"

if [ -z "$1" ]; then
    echo "Running local image '$IMAGE_NAME'..."
    docker run --rm -p 5000:80 \
        -e ASPNETCORE_HTTP_PORTS=80 \
        -e ASPNETCORE_ENVIRONMENT=Development \
        $IMAGE_NAME:latest
else
    GH_USERNAME=$(echo "$1" | tr '[:upper:]' '[:lower:]')
    GHCR_IMAGE="ghcr.io/$GH_USERNAME/$IMAGE_NAME:latest"
    echo "Pulling and running '$GHCR_IMAGE'..."
    docker pull $GHCR_IMAGE
    docker run --rm -p 5000:80 \
        -e ASPNETCORE_HTTP_PORTS=80 \
        -e ASPNETCORE_ENVIRONMENT=Development \
        $GHCR_IMAGE
fi
