# Personal Blog Web App

A modern personal blog web application built with microservices architecture.

## 🏗️ Architecture

### Frontend
- **React.js** with TypeScript
- **Material-UI (MUI)** for UI components
- **Vite** for fast development and building
- **Zustand** for state management
- **React Router** for navigation
- **Axios** for API communication

### Backend
- **.NET 8** Web APIs
- **Microservices Architecture**:
  - **Auth Service**: Authentication, authorization, user management
  - **Blog Service**: Blog posts, categories, tags
  - **Comment Service**: Comments system with threading
  - **Media Service**: File uploads and media management
- **Entity Framework Core** with SQL Server
- **JWT Authentication** with role-based access control
- **Swagger/OpenAPI** documentation

### Infrastructure
- **Docker** containers for each service
- **SQL Server** database
- **Azure Blob Storage** for media files (configurable)
- **Azure** deployment ready

## 🚀 Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 18+](https://nodejs.org/)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) or [SQL Server Developer Edition](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)
- [Docker](https://www.docker.com/get-started) (optional)

### Development Setup

#### Backend Services
```bash
cd src/backend
dotnet restore
dotnet build
```

#### Frontend
```bash
cd src/frontend/blog-frontend
npm install
npm run dev
```

### Running Individual Services

#### Auth Service
```bash
cd src/backend/Services/AuthService
dotnet run
```
API will be available at: `https://localhost:7001`

#### Blog Service
```bash
cd src/backend/Services/BlogService
dotnet run
```
API will be available at: `https://localhost:7002`

#### Comment Service
```bash
cd src/backend/Services/CommentService
dotnet run
```
API will be available at: `https://localhost:7003`

#### Media Service
```bash
cd src/backend/Services/MediaService
dotnet run
```
API will be available at: `https://localhost:7004`

#### Frontend
```bash
cd src/frontend/blog-frontend
npm run dev
```
App will be available at: `http://localhost:5173`

## 📂 Project Structure

```
├── src/
│   ├── backend/
│   │   ├── PersonalBlogApp.sln
│   │   ├── Services/
│   │   │   ├── AuthService/          # Authentication & user management
│   │   │   ├── BlogService/          # Blog posts & content management
│   │   │   ├── CommentService/       # Comments system
│   │   │   └── MediaService/         # File uploads & media
│   │   └── Shared/
│   │       ├── Shared.Models/        # Common data models
│   │       └── Shared.Infrastructure/ # Common infrastructure code
│   └── frontend/
│       └── blog-frontend/            # React application
├── tests/                            # Test projects
├── docs/                            # Documentation
├── deployment/                      # Docker & deployment configs
└── .github/                        # GitHub workflows & templates
```

## 🛠️ Development Guidelines

### Backend
- Follow RESTful API conventions
- Use async/await patterns
- Implement proper error handling and validation
- Use Entity Framework migrations for database changes
- Add comprehensive logging
- Write unit and integration tests

### Frontend
- Use functional components with hooks
- Implement proper error boundaries
- Follow accessibility guidelines
- Use TypeScript for type safety
- Implement responsive design
- Add proper loading states and error handling

## 🔧 Configuration

### Database Connection
Update connection strings in each service's `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=PersonalBlogDb;Username=your_username;Password=your_password"
  }
}
```

### JWT Configuration
Configure JWT settings in Auth Service `appsettings.json`:

```json
{
  "JwtSettings": {
    "SecretKey": "your-secret-key-here",
    "Issuer": "PersonalBlogApp",
    "Audience": "PersonalBlogApp",
    "ExpiryInHours": 24
  }
}
```

## 📋 Features

### Phase 1 - Core Features
- [x] Project setup and structure
- [ ] User authentication and authorization
- [ ] Blog post CRUD operations
- [ ] Basic frontend with Material-UI
- [ ] API documentation with Swagger

### Phase 2 - Enhanced Features
- [ ] Comments system
- [ ] Media uploads
- [ ] Search functionality
- [ ] Categories and tags
- [ ] User profiles

### Phase 3 - Advanced Features
- [ ] Social sharing
- [ ] Email notifications
- [ ] Analytics dashboard
- [ ] SEO optimization
- [ ] Performance monitoring

## 🚢 Deployment

### Docker
```bash
# Build and run with Docker Compose
docker-compose up --build
```

### Azure
Deployment scripts and configurations are available in the `deployment/` directory.

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 📞 Support

For questions or support, please open an issue in the GitHub repository.
