# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj files first for better layer caching
COPY RMS.Core/RMS.Core.csproj RMS.Core/
COPY RMS.DAL/RMS.DAL.csproj RMS.DAL/
COPY RMS.BLL/RMS.BLL.csproj RMS.BLL/
COPY RMS.Web/RMS.Web.csproj RMS.Web/

RUN dotnet restore RMS.Web/RMS.Web.csproj

# Copy the rest of the source and publish
COPY RMS.Core/ RMS.Core/
COPY RMS.DAL/ RMS.DAL/
COPY RMS.BLL/ RMS.BLL/
COPY RMS.Web/ RMS.Web/

WORKDIR /src/RMS.Web
RUN dotnet publish RMS.Web.csproj -c Release -o /app/publish --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .
RUN mkdir -p /app/wwwroot/uploads/cvs /app/wwwroot/uploads/evidences /app/wwwroot/uploads/logos

ENTRYPOINT ["dotnet", "RMS.Web.dll"]
