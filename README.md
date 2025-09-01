# Task Management System Backend

This project is a simple backend service built with ASP.NET Core, designed to manage a collection of tasks. The service exposes a RESTful API with endpoints for creating, retrieving, updating, and deleting tasks.

## Objective

The goal of this project was to build a clean, maintainable, and scalable backend service. The architecture follows a Domain-Driven Design (DDD) approach with a clear separation of concerns using multiple class libraries:
* **`TaskManagementSystem.Api`**: The presentation layer, handling HTTP requests and responses.
* **`TaskManagementSystem.Application`**: The application layer, defining the core use cases and repository interfaces.
* **`TaskManagementSystem.Domain`**: The domain layer, containing the core business entities.
* **`TaskManagementSystem.Infrastructure`**: The infrastructure layer, responsible for data persistence and external services.

## Setup Instructions

### Prerequisites
* .NET SDK (version 8 or newer)
* SQLite
* Visual Studio (or VS Code with C# Dev Kit)

### Steps
1.  **Copy the Repository**:
    ```bash
    cd TaskManagementSystem
    ```
2.  **Open VS 2022 Solution**

2.  **Hit F5**

2.  **Run Database Migrations**:
    * Open the Package Manager Console in Visual Studio.
    * Set the **Default project** to `TaskManagementSystem.Api`.
    * Run the following commands to create the database schema:
    ```shell
    Add-Migration InitialCreate -Project TaskManagementSystem.Infrastructure
    Update-Database -Project TaskManagementSystem.Infrastructure
    ```

## API Endpoints

* Swagger Documention: https://localhost:7083/swagger/index.html
 
| Endpoint                      | Method | Description                                                  |
|-------------------------------|--------|--------------------------------------------------------------|
| `/api/tasks`                  | `GET`  | Get all tasks. Supports filtering by `isCompleted` and `dueDate`. |
| `/api/tasks`                  | `POST` | Create a new task.                                           |
| `/api/tasks/{id}`             | `GET`  | Get a single task by its ID.                                 |
| `/api/tasks/{id}`             | `PUT`  | Update an existing task. Supports partial updates.           |
| `/api/tasks/{id}`             | `DELETE` | Delete a task.                                               |

