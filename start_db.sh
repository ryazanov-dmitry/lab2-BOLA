#!/bin/bash
# Start Database in Docker
# Starts existing containers or creates them without removing volumes.

echo "Starting database..."
docker-compose up -d

echo "Database started."
