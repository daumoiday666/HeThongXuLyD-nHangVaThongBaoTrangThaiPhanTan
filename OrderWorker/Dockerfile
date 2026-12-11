# =====================================================================
# Dockerfile cho OrderWorker - Background Worker
# Build context = thu muc OrderWorker
# =====================================================================

# Stage 1: Build bang .NET SDK 10.0
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

# Copy .csproj truoc de tan dung cache Docker layer cua restore
COPY OrderWorker.csproj .
RUN dotnet restore

# Copy toan bo source code
COPY . .

# Publish theo che do Release, output ra /app/publish
RUN dotnet publish -c Release -o /app/publish

# Stage 2: Runtime bang .NET Runtime 10.0 (Worker khong can ASP.NET runtime)
FROM mcr.microsoft.com/dotnet/runtime:10.0 AS runtime
WORKDIR /app

# EXPOSE port (yeu cau chung cho ca 3 Dockerfile; OrderWorker la Background Worker,
# thuc te khong listen HTTP nen EXPOSE khong anh huong)
EXPOSE 8080

# Copy ket qua publish tu build stage sang runtime stage
COPY --from=build /app/publish .

# ENTRYPOINT chay DLL cua project
ENTRYPOINT ["dotnet", "OrderWorker.dll"]
