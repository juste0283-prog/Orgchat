# Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY backend/OrgChat.Core/OrgChat.Core.csproj backend/OrgChat.Core/
COPY backend/OrgChat.Infrastructure/OrgChat.Infrastructure.csproj backend/OrgChat.Infrastructure/
COPY backend/OrgChat.Server/OrgChat.Server.csproj backend/OrgChat.Server/
RUN dotnet restore backend/OrgChat.Server/OrgChat.Server.csproj

COPY backend/ backend/
RUN dotnet publish backend/OrgChat.Server/OrgChat.Server.csproj -c Release -o /app/publish /p:UseAppHost=false

# Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:5000
EXPOSE 5000
VOLUME ["/app/uploads"]
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "OrgChat.Server.dll"]
