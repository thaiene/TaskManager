
# TaskManager

Gerenciador de tarefas desenvolvido como projeto de portfólio, explorando conceitos modernos de **arquitetura de software** e **aplicações full stack**.

## 🚀 Tecnologias Utilizadas

### Back-End
- .NET 9 / C#
- Entity Framework Core
- ASP.NET Core Web API
- Sqlite
- Arquitetura em camadas (Domain, Application, Infrastructure, Api)
- Padrões: Repository, Unit of Work, DTOs, Validators

### Front-End
- Angular
- TypeScript
- RxJS
- Bootstrap / Material UI

### Outros
- Testes unitários com xUnit

---

## 📂 Estrutura do Projeto

TaskManager/
 ├── TaskManager.Api             # API em .NET
 ├── TaskManager.Application     # Casos de uso, DTOs, serviços e validações
 ├── TaskManager.Domain          # Entidades e regras de negócio
 ├── TaskManager.Infrastructure  # Persistência e repositórios
 ├── TaskManager.Tests           # Testes unitários
 └── Taskmanager.ui              # Front-end Angular

---

## ⚙️ Como Rodar o Projeto

### Pré-requisitos
- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org) (versão 18+ recomendada)
- [Angular CLI](https://angular.io/cli)

### Passo a passo

1. Clone o repositório:
   git clone https://github.com/thaiene/TaskManager.git

2. Configure o **back-end**:
   cd TaskManager/TaskManager.Api
   dotnet restore
   dotnet ef database update
   dotnet run

   API disponível em: https://localhost:5001

3. Configure o **front-end**:
   cd TaskManager/Taskmanager.ui
   npm install
   ng serve

   Front disponível em: http://localhost:4200

---

## 🧪 Testes

Para rodar os testes do back-end:
cd TaskManager/TaskManager.Tests
dotnet test

---

## 📌 Objetivo

Este projeto foi desenvolvido com foco em **boas práticas de arquitetura, organização de código e integração entre front e back**.  
É também parte do meu portfólio para demonstrar minhas habilidades como **Full Stack Developer**.

---

## 👩‍💻 Autora

**Thaiene Marques**  
- [LinkedIn](https://www.linkedin.com/in/thaiene-marques-b471a41a4/)  

============================================================

# TaskManager (English)

Task management system developed as a portfolio project, applying modern **software architecture** concepts and **full stack development** practices.

## 🚀 Technologies Used

### Back-End
- .NET 9 / C#
- Entity Framework Core
- ASP.NET Core Web API
- Sqlite
- Layered architecture (Domain, Application, Infrastructure, Api)
- Patterns: Repository, Unit of Work, DTOs, Validators

### Front-End
- Angular
- TypeScript
- RxJS
- Bootstrap / Material UI

### Others
- Unit testing with xUnit
- Git & GitHub Actions (CI/CD, if configured)

---

## 📂 Project Structure

TaskManager/
 ├── TaskManager.Api             # .NET API
 ├── TaskManager.Application     # Use cases, DTOs, services, validators
 ├── TaskManager.Domain          # Entities and business rules
 ├── TaskManager.Infrastructure  # Persistence and repositories
 ├── TaskManager.Tests           # Unit tests
 └── Taskmanager.ui              # Angular front-end

---

## ⚙️ Getting Started

### Requirements
- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org) (18+ recommended)
- [Angular CLI](https://angular.io/cli)
- SQL Server (local instance or container)

### Steps

1. Clone the repository:
   git clone https://github.com/thaiene/TaskManager.git

2. Setup the **back-end**:
   cd TaskManager/TaskManager.Api
   dotnet restore
   dotnet ef database update
   dotnet run

   API available at: https://localhost:5001

3. Setup the **front-end**:
   cd TaskManager/Taskmanager.ui
   npm install
   ng serve

   Front available at: http://localhost:4200

---

## 🧪 Tests

Run the back-end tests:
cd TaskManager/TaskManager.Tests
dotnet test

---

## 📌 Purpose

This project was created to practice and demonstrate **clean architecture, full stack integration, and code organization**.  
It’s part of my portfolio to showcase my skills as a **Full Stack Developer**.

---

## 👩‍💻 Author

**Thaiene Marques**  
- [LinkedIn](https://www.linkedin.com/in/thaiene-marques-b471a41a4/)  
