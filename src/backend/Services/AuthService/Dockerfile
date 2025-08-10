FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy entire backend source (compose will set context to src/backend)
COPY . .

# Restore and publish the AuthService
RUN dotnet restore Services/AuthService/AuthService.csproj \
    && dotnet publish Services/AuthService/AuthService.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
EXPOSE 80
ENV ASPNETCORE_URLS=http://+:80
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "AuthService.dll"]
