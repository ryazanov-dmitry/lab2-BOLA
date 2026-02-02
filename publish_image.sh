#!/bin/bash
# Usage: ./publish_image.sh <github_username>

if [ -z "$1" ]; then
    echo "Error: GitHub username required."
    echo "Usage: ./publish_image.sh <github_username>"
    exit 1
fi

GH_USERNAME=$(echo "$1" | tr '[:upper:]' '[:lower:]')
IMAGE_NAME="lab2-bola"
GHCR_IMAGE="ghcr.io/$GH_USERNAME/$IMAGE_NAME:latest"

echo "Tagging image for GHCR..."
docker tag $IMAGE_NAME:latest $GHCR_IMAGE

echo "Pushing to $GHCR_IMAGE..."
# Assume user is already logged in via 'docker login ghcr.io'
docker push $GHCR_IMAGE

echo "Push complete."
