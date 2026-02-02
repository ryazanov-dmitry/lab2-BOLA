#!/bin/bash
echo "Building Docker image 'lab2-bola'..."
docker build -t lab2-bola:latest -f src/WebApi/Dockerfile src
echo "Build complete."
