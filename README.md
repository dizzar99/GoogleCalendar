# Event Automation App

## Overview
This repository contains an app designed to streamline the process of creating Google Calendar events. The app extracts event details from tickets or voice messages and automatically schedules events on the specified date using Google Calendar.

The app is composed of three core services:
1. **Authorization Service**  
2. **Extractor Service**  
3. **Client Service**

---

## Architecture

### 1. Authorization Service
The Authorization Service handles communication with the Google API to manage access and refresh tokens. It is responsible for:
- Creating tokens
- Updating tokens
- Storing tokens securely

---

### 2. Extractor Service
The Extractor Service is responsible for extracting event details from user-provided inputs. It performs the following tasks:
- Sends requests to **Azure Inference** to retrieve event data from tickets.
- Communicates with a secondary service to extract text from voice messages, enabling users to create events using voice input.

---

### 3. Client Service
The Client Service serves as the core business logic layer. It handles:
- Integration and coordination between the Authorization and Extractor services.
- Providing handlers for a **Telegram bot** that facilitates communication with users.

---

## Key Features
- **Automated Event Creation:** Extract event details and schedule Google Calendar events seamlessly.
- **Voice Input Support:** Create events using voice messages with advanced text extraction capabilities.
- **Telegram Bot Integration:** Simplified user interaction via Telegram.
