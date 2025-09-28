# Use the official .NET SDK image to build the app
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build-env

# Set the working directory
WORKDIR /app

# Copy solution file
COPY GildedRose.sln ./

# Copy project files
COPY GildedRose/GildedRose.csproj ./GildedRose/
COPY GildedRose.Tests/GildedRose.Tests.csproj ./GildedRose.Tests/

# Restore dependencies
RUN dotnet restore

# Copy the rest of the source code
COPY . ./

# Build the solution
RUN dotnet build -c Release --no-restore

# Test stage - run tests and generate coverage
FROM build-env AS test
WORKDIR /app
RUN dotnet test GildedRose.Tests/GildedRose.Tests.csproj \
    -c Release \
    --no-build \
    --verbosity normal \
    --logger "console;verbosity=detailed" \
    --collect:"XPlat Code Coverage"

# Publish stage - create the runtime image
FROM build-env AS publish
WORKDIR /app
RUN dotnet publish GildedRose/GildedRose.csproj \
    -c Release \
    -o /app/publish \
    --no-restore \
    --no-build

# Runtime stage - create the final lightweight image
FROM mcr.microsoft.com/dotnet/runtime:9.0 AS runtime
WORKDIR /app

# Copy the published application
COPY --from=publish /app/publish .

# Create a non-root user for security
RUN groupadd -r appuser && useradd -r -g appuser appuser
RUN chown -R appuser:appuser /app
USER appuser

# Set the entry point
ENTRYPOINT ["dotnet", "GildedRose.dll"]