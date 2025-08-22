# Multi-stage build cho .NET
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app
COPY *.csproj ./
RUN dotnet restore
COPY . .

# Copy file cấu hình Docker
COPY appsettings.docker.json .

RUN dotnet publish -c Release -o out

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/out .
COPY --from=build /app/appsettings.docker.json .

# Tạo thư mục logs
RUN mkdir -p Logs

EXPOSE 5000
CMD ["dotnet", "Project.WebAPI.dll"]




