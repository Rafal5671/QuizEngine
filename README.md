# QuizEngine
> Full-stack quiz web application built with **ASP.NET Core Blazor** and **MudBlazor UI**.  
> Supports quiz creation, solving system, JWT authentication, REST API, PostgreSQL database, quiz timer, leaderboards, and PDF certificate generation.

---

## Build Status
![Platform](https://img.shields.io/badge/platform-Web%20App-blue)
![Framework](https://img.shields.io/badge/framework-ASP.NET%20Core-512bd4)
![Frontend](https://img.shields.io/badge/frontend-Blazor-5c2d91)
![UI](https://img.shields.io/badge/UI-MudBlazor-6c63ff)
![Backend](https://img.shields.io/badge/backend-REST%20API-lightgrey)
![Database](https://img.shields.io/badge/database-PostgreSQL-336791)
![Authentication](https://img.shields.io/badge/authentication-JWT-green)
![Language](https://img.shields.io/badge/language-C%23-blue)

---

## Description

**QuizEngine** is a full-stack web application for creating and solving quizzes online.  
It provides a modern UI built with MudBlazor and a secure backend powered by ASP.NET Core Web API.

The system allows users to create quizzes, solve them with a timer, track scores, and receive a PDF certificate after completion. Each quiz also has its own leaderboard.

The application uses PostgreSQL as the database and JWT for authentication.

---

## Features

* User registration & JWT login
* Create, edit and delete quizzes
* Single-choice and multiple-choice questions
* Quiz timer system
* Solve quizzes with automatic scoring
* 24-hour quiz retry limit
* Leaderboard for each quiz
* PDF certificate generation after completion
* REST API for frontend-backend communication

---

## Tech Stack

* **Frontend:** ASP.NET Core Blazor
* **UI:** MudBlazor
* **Backend:** ASP.NET Core Web API
* **Database:** PostgreSQL + Entity Framework Core
* **Authentication:** JWT Bearer Tokens
* **PDF Generation:** QuestPDF

---

## Project Structure
```
 src
  ├── QuizEngine.Web/ # Blazor UI (MudBlazor frontend)
  ├── QuizEngine.Api/ # ASP.NET Core REST API
  ├── QuizEngine.Application/ # Application layer (business logic, services, DTOs)
  ├── QuizEngine.Domain/ # Domain layer (entities)
  └── QuizEngine.Infrastructure/ # Data access, PostgreSQL
```

---
## Example Screenshots 
<img width="1870" height="992" alt="Screenshot 2026-04-20 at 18-40-37 Quizy – QuizEngine" src="https://github.com/user-attachments/assets/9fe2d30c-5954-48a4-bd24-92aecac24e1b" />
<img width="1870" height="992" alt="Screenshot 2026-04-20 at 18-40-53 Utwórz quiz – QuizEngine" src="https://github.com/user-attachments/assets/5223199b-f70d-4692-8a47-d2bc39e0a3d8" />
<img width="1870" height="992" alt="Screenshot 2026-04-20 at 18-41-27 Zwierzęta świata – QuizEngine" src="https://github.com/user-attachments/assets/4d67f9a6-7f68-40e3-ba14-c3deb4dab869" />
<img width="1870" height="992" alt="Screenshot 2026-04-20 at 18-41-51 Zwierzęta świata – QuizEngine" src="https://github.com/user-attachments/assets/f59d716e-c385-4a97-8a0c-79d036f8d021" />
<img width="1870" height="992" alt="Screenshot 2026-04-20 at 18-44-40 Ranking – QuizEngine" src="https://github.com/user-attachments/assets/b762652d-cdc0-47da-a84c-3c72b9f92204" />
<img width="1870" height="992" alt="Screenshot 2026-04-20 at 18-45-17 certyfikat-1 pdf" src="https://github.com/user-attachments/assets/b675a7aa-5fab-43ee-94ed-aa3b3904ba57" />
