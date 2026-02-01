# Lab 1: API Security Analysis

## Introduction

Welcome to Lab 1 of the Data Security course! In this lab, you will act as a security analyst tasked with identifying and exploiting vulnerabilities in a seemingly simple web API. This API simulates a real-world scenario where developers, in an attempt to secure sensitive information, may have inadvertently introduced new weaknesses. Your goal is to uncover these flaws and demonstrate unauthorized access to protected resources.

The target API is a .NET Core application designed to manage user accounts and logs, featuring different authentication mechanisms for its various endpoints.

## Learning Objectives

Upon completion of this lab, you should be able to:
*   Understand common mistakes in handling sensitive information within source code.
*   Identify and exploit improper logging of sensitive data.
*   Apply various tools to interact with and analyze web APIs.
*   Demonstrate unauthorized access to API endpoints by leveraging discovered vulnerabilities.

## API Exploration

This API is documented using Swagger. Once you have the container running, you can explore all the available endpoints, see their expected parameters, and even test them directly in your browser.

Navigate to the following URL to access the Swagger UI:
[http://localhost:5022/swagger/index.html](http://localhost:5022/swagger/index.html)


## Setup Instructions

To get started with the lab, you'll need Docker installed on your system.

### 1. Install Docker

If you don't have Docker installed, follow the official instructions for your operating system:
*   [**Docker Desktop for Windows**](https://docs.docker.com/desktop/install/windows-install/)
*   [**Docker Desktop for Mac**](https://docs.docker.com/desktop/install/mac-install/)
*   [**Docker Engine for Linux**](https://docs.docker.com/engine/install/)

Verify your Docker installation by running:
```bash
docker --version
```

### 2. Pull and Run the API Docker Image

The API is provided as a Docker image. Pull the image and run it, mapping the container ports to your local machine:

```
docker pull ghcr.io/ryazanov-dmitry/lab1-enterprise-api:latest
docker run -d -p 5022:8080 --rm --name lab1-api ghcr.io/ryazanov-dmitry/lab1-enterprise-api:latest
```


You can verify that the container is running by executing:
```bash
docker ps
```
You should see `lab1-api` in the list of running containers.

The API and Swagger UI will be accessible at:
*   `http://localhost:5022/swagger/index.html`

### 3. Choose Your API Testing Tool

You can use any tool capable of making HTTP requests. Recommended options include:

*   **Bruno**: A powerful, open-source API client that supports collections (like Postman). This repository includes a Bruno collection in the `bruno/` directory that you can import.
    *   [Download Bruno](https://www.usebruno.com/downloads)
*   any other tool

## Your Task

Your primary task is to identify two distinct security flaws within this API and use them to ultimately gain unauthorized access to the `/account` endpoint.

Good luck!
