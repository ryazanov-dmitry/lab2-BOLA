#!/bin/bash
# Recreate Database in Docker
# Stops containers, REMOVES volumes (wiping data), and restarts.

echo "Stopping containers and removing volumes..."
docker-compose down -v

echo "Starting database..."
docker-compose up -d

echo "Waiting for database to be ready..."
# Simple sleep or healthcheck wait could go here
sleep 5

echo "Database recreated and ready."
