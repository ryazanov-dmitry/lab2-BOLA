@echo off
echo Logging in to GitHub Container Registry...
docker login ghcr.io -u ryazanov-dmitry

echo.
echo Tagging image for GHCR...
docker tag lab1-enterprise-api ghcr.io/ryazanov-dmitry/lab1-enterprise-api:latest

echo.
echo Pushing image to GHCR...
docker push ghcr.io/ryazanov-dmitry/lab1-enterprise-api:latest

echo.
echo Script finished.
