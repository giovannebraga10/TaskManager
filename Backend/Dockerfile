FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY . .
RUN dotnet restore "TaskManager.sln"
RUN dotnet publish "src/1 - Host/TaskManager.Api/TaskManager.Api.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:5108
EXPOSE 5108

ENTRYPOINT ["dotnet", "TaskManager.Api.dll"]
