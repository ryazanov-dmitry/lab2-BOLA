# Lab 2: Broken Object Level Authorization (BOLA)

## Overview
In this lab, you will explore **Broken Object Level Authorization (BOLA)**, also known as IDOR (Insecure Direct Object Reference). Your goal is to identify and exploit vulnerabilities in the provided "Enterprise Portal" application.

## Objectives
1.  **Analyze** the application's authorization mechanisms.
2.  **Identify** potential BOLA vulnerabilities in direct and nested object references.
3.  **Exploit** these vulnerabilities to access data belonging to other users.
4.  **Protocol** your findings with proof of concept.

## Prerequisites
- The application is running on `http://localhost:5000` (or configured port).
- You have registered two users: **Attacker** (e.g., `alice`) and **Victim** (e.g., `bob`).
- You have noted the User IDs for both users.

## Challenge 2: The Hidden Transactions
**Target**: Gain access to a specific transaction belonging to the "Victim" while logged in as the "Attacker".

### Instructions
1.  Navigate to "Account Details (v1)" and find the "Transactions" section.
2.  Click on a transaction to see the API endpoint used.
    - URL structure: `/Transaction/{id}`
3.  Assume you know the ID of a transaction belonging to the Victim (find one by logging in as the Victim first).
4.  Attempt to access the Victim's transaction *without* logging in as the Victim.

**Questions to Answer:**
- What is the structure of the vulnerable URL?
- Are there any checks performed by the server?
- Provide a screenshot or log of the successful exploitation.

---
