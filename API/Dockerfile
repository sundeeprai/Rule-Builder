# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy solution and build props
COPY RuleBuilder.sln ./
COPY Directory.Build.props ./

# Copy project files
COPY RuleBuilder.API/RuleBuilder.API.csproj ./RuleBuilder.API/
COPY RuleBuilder.Data/RuleBuilder.Data.csproj ./RuleBuilder.Data/
COPY RuleBuilder.Entities/RuleBuilder.Entities.csproj ./RuleBuilder.Entities/
COPY RuleBuilder.RuleEngine/RuleBuilder.RuleEngine.csproj ./RuleBuilder.RuleEngine/
COPY RuleBuilder.Services/RuleBuilder.Services.csproj ./RuleBuilder.Services/
COPY RuleBuilder.RuleEngine.Tests/RuleBuilder.RuleEngine.Tests.csproj ./RuleBuilder.RuleEngine.Tests/

# Restore dependencies
RUN dotnet restore

# Copy the rest of the code
COPY . .

# Build the application
WORKDIR /src/RuleBuilder.API
RUN dotnet build -c Release -o /app/build

# Publish the application
FROM build AS publish
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS final
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Install EF Core tools for migrations
RUN dotnet tool install --global dotnet-ef
ENV PATH="${PATH}:/root/.dotnet/tools"

# Copy published app
COPY --from=publish /app/publish .

# Copy build artifacts needed for migrations
COPY --from=build /src /src

# Copy entrypoint script
COPY entrypoint.sh /app/entrypoint.sh
RUN chmod +x /app/entrypoint.sh

# Set environment variables
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["/app/entrypoint.sh"]
