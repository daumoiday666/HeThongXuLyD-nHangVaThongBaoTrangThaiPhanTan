# =====================================================================
# Dockerfile cho NotificationService - ASP.NET Core (SignalR)
# Build context = thư mục NotificationService
# =====================================================================

# Stage 1: Build bằng .NET SDK 10.0
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

# Copy .csproj trước để tận dụng cache Docker layer của restore
COPY NotificationService.csproj .
RUN dotnet restore

# Copy toàn bộ source code
COPY . .

# Publish theo chế độ Release, output ra /app/publish
RUN dotnet publish -c Release -o /app/publish

# Stage 2: Runtime bằng ASP.NET Core 10.0 (có ASP.NET runtime, cần thiết cho SignalR)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# EXPOSE port (NotificationService là Web App, sẽ listen trên 8080)
EXPOSE 8080

# Copy kết quả publish từ build stage sang runtime stage
COPY --from=build /app/publish .

# ENTRYPOINT chạy DLL của project
ENTRYPOINT ["dotnet", "NotificationService.dll"]