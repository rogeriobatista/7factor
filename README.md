# Gilded Rose Kata - C# .NET Implementation

A C# .NET implementation of the famous Gilded Rose refactoring kata. This project demonstrates clean code practices, unit testing, and modern containerization with Docker.

## 🏗️ Project Structure

```
├── GildedRose/              # Main application library
│   ├── GildedRose.cs       # Core business logic
│   ├── Item.cs             # Item model
│   └── GildedRose.csproj   # Project file
├── GildedRose.Tests/        # Unit tests
│   ├── GildedRoseTests.cs  # Test suite
│   └── GildedRose.Tests.csproj
├── Dockerfile              # Multi-stage Docker build
├── docker-compose.yml      # Container orchestration
└── README.md              # This file
```

## 🚀 Getting Started

### Prerequisites

- [Docker](https://www.docker.com/get-started) (required)
- [Docker Compose](https://docs.docker.com/compose/install/) (usually included with Docker)

**OR**

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) (for local development)

## 🐳 Docker Commands

### Quick Start
```bash
# Run tests and then the application
docker-compose up

# Run in background
docker-compose up -d
```

### Individual Services

#### 🧪 **Running Tests**
```bash
# Run tests with live code updates (no rebuild needed)
docker-compose up test

# Run tests for CI/production (isolated build)
docker-compose up test-ci

# Continuous testing (watches for file changes + live updates)
docker-compose up test-watch

# Force rebuild if needed
docker-compose up test --build
```
*Test results will be saved to `./test-results/` directory*

**💡 Pro tip**: Use `test` for development (instant code updates) and `test-ci` for final validation!

#### 🏃 **Running the Application**
```bash
# Run production application
docker-compose up app

# Run in background
docker-compose up -d app

# View logs
docker-compose logs app
```

#### 🔧 **Development Mode**
```bash
# Run with hot reload (file watching)
docker-compose up dev

# Development with test watching
docker-compose up dev test-watch
```

### Utility Commands

#### 🛠️ **Build and Maintenance**
```bash
# Rebuild all images
docker-compose build

# Rebuild specific service
docker-compose build app

# Pull latest base images
docker-compose pull

# Clean up containers
docker-compose down

# Clean up containers and volumes
docker-compose down -v

# Clean up everything including images
docker-compose down --rmi all
```

#### 📊 **Viewing Logs**
```bash
# View logs from all services
docker-compose logs

# View logs from specific service
docker-compose logs app
docker-compose logs test

# Follow logs in real-time
docker-compose logs -f app
```

#### 🔍 **Debugging**
```bash
# Run interactive shell in build environment
docker-compose run --rm dev bash

# Check running containers
docker-compose ps

# Execute command in running container
docker-compose exec app bash
```

## 🏠 Local Development (Without Docker)

If you prefer to run locally with .NET SDK:

```bash
# Restore dependencies
dotnet restore

# Build the solution
dotnet build

# Run tests
dotnet test GildedRose.Tests/

# Run tests with coverage
dotnet test GildedRose.Tests/ --collect:"XPlat Code Coverage"

# Watch tests (auto-run on file changes)
dotnet watch test GildedRose.Tests/
```

## 📁 Output Directories

When running with Docker, the following directories will be created:

- `./test-results/` - Test results, coverage reports, and logs
- `./bin/` and `./obj/` - Build artifacts (excluded by .gitignore)

## 🔧 Configuration

### Environment Variables

You can customize the behavior using environment variables:

```bash
# Set environment for the application
export ASPNETCORE_ENVIRONMENT=Development
docker-compose up app

# Enable verbose logging
export DOTNET_ENVIRONMENT=Development
docker-compose up dev
```

### Docker Compose Override

Create a `docker-compose.override.yml` for local customizations:

```yaml
version: '3.8'
services:
  app:
    ports:
      - "9000:8080"  # Custom port mapping
    environment:
      - CUSTOM_SETTING=value
```

## 🧪 Testing

The project uses **xUnit** for testing with the following features:

- Unit tests for all business logic
- Code coverage collection
- Continuous testing support
- Test result exports (TRX format)

### Test Commands Quick Reference

| Command | Description |
|---------|-------------|
| `docker-compose up test` | Run tests with live code updates |
| `docker-compose up test-ci` | Run tests (isolated build) |
| `docker-compose up test-watch` | Continuous testing with live updates |
| `dotnet test` | Run tests locally |
| `dotnet watch test` | Local continuous testing |

## 🐛 Troubleshooting

### Common Issues

**Port conflicts:**
```bash
# Check what's using the port
lsof -i :8080

# Use different port
docker-compose up app -p 9000:8080
```

**Build cache issues:**
```bash
# Clear Docker build cache
docker system prune -a

# Rebuild without cache
docker-compose build --no-cache
```

**Permission issues (Linux/Mac):**
```bash
# Fix ownership of generated files
sudo chown -R $USER:$USER ./test-results/
```

**Container won't stop:**
```bash
# Force stop all containers
docker-compose kill

# Remove orphaned containers
docker-compose down --remove-orphans
```

## 📚 Additional Resources

- [Original Gilded Rose Kata](https://github.com/emilybache/GildedRose-Refactoring-Kata)
- [Docker Documentation](https://docs.docker.com/)
- [.NET Documentation](https://docs.microsoft.com/en-us/dotnet/)
- [xUnit Documentation](https://xunit.net/)

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Run tests: `docker-compose up test`
5. Submit a pull request

## 📝 License

This project is part of a coding kata and is intended for educational purposes.

---

## 📋 Command Cheat Sheet

| Task | Docker Command | Local Command |
|------|----------------|---------------|
| Run tests (dev) | `docker-compose up test` | `dotnet test` |
| Run tests (CI) | `docker-compose up test-ci` | `dotnet test` |
| Watch tests | `docker-compose up test-watch` | `dotnet watch test` |
| Run app | `docker-compose up app` | `dotnet run --project GildedRose/` |
| Development | `docker-compose up dev` | `dotnet watch run --project GildedRose/` |
| Test + App | `docker-compose up` | `dotnet test && dotnet run --project GildedRose/` |
| Build only | `docker-compose build` | `dotnet build` |
| Clean | `docker-compose down --rmi all` | `dotnet clean` |

**Happy coding! 🎉**