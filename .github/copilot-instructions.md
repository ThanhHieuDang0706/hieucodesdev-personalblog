<!-- Use this file to provide workspace-specific custom instructions to Copilot. For more details, visit https://code.visualstudio.com/docs/copilot/copilot-customization#_use-a-githubcopilotinstructionsmd-file -->

# Personal Blog Web App - Microservices Architecture

## Project Overview
This is a personal blog web app built with microservices architecture using:
- **Frontend**: React.js with Material-UI (MUI), Vite, Zustand for state management
- **Backend**: .NET 8 Web API with microservices (Auth, Blog, Comment, Media services)
- **Database**: SQL Server Database with Entity Framework Core
- **Authentication**: JWT-based with role-based access control
- **Deployment**: Docker containers, Azure deployment ready

## Architecture
- **Auth Service**: User authentication, authorization, profile management
- **Blog Service**: Blog posts, categories, tags, CRUD operations
- **Comment Service**: Comments system with threading support
- **Media Service**: File uploads, image handling, Azure Blob Storage integration

## Development Checklist
- [x] Verify that the copilot-instructions.md file in the .github directory is created.
- [x] Clarify Project Requirements - Personal blog web app with microservices architecture
- [x] Scaffold the Project - Created .NET solution with 4 microservices and React frontend
- [x] Customize the Project - Added Material-UI, Zustand, configured project structure
- [ ] Install Required Extensions
- [x] Compile the Project - All services build successfully
- [x] Create and Run Task - Created build task for backend solution
- [ ] Launch the Project
- [x] Ensure Documentation is Complete - README.md created with full documentation

## Development Guidelines
- Use microservices pattern with clear separation of concerns
- Implement proper error handling and validation
- Follow REST API conventions
- Use async/await patterns for better performance
- Implement proper logging and monitoring
- Use Entity Framework Core migrations for database changes
- Follow React best practices with functional components and hooks
- Use Docker and Docker Compose for containerization and orchestration