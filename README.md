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