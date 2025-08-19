# Multi-stage build for .NET 8 WebAPI

# ---- Build stage ----
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project files for restore (leverages Docker layer caching)
COPY Project.WebAPI/Project.WebAPI.csproj Project.WebAPI/
COPY Project.Data/Project.Data.csproj Project.Data/
COPY Project.Model/Project.Model.csproj Project.Model/
COPY Project.Service/Project.Service.csproj Project.Service/
COPY Project.Common/Project.Common.csproj Project.Common/
COPY Project.Business/Project.Business.csproj Project.Business/
COPY Project.Realtime/Project.Realtime.csproj Project.Realtime/

RUN dotnet restore Project.WebAPI/Project.WebAPI.csproj

# Copy the rest of the source and publish
COPY . .
WORKDIR /src/Project.WebAPI
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

# ---- Runtime stage ----
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Install native dependencies for OCR and PDF processing
RUN apt-get update \
    && apt-get install -y --no-install-recommends \
       ghostscript \
       tesseract-ocr \
       tesseract-ocr-vie \
    && rm -rf /var/lib/apt/lists/*

# Copy published output
COPY --from=build /app/publish .

# Expose and configure Kestrel port
ENV ASPNETCORE_URLS=http://+:5045
EXPOSE 5045

ENTRYPOINT ["dotnet", "Project.WebAPI.dll"]


