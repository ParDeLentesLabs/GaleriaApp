FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 5000

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Galeria.App.csproj", "./"]
RUN dotnet restore "Galeria.App.csproj"
COPY . .
WORKDIR "/src/."
RUN dotnet build "Galeria.App.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Galeria.App.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Configurar para escuchar en puerto 5000
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:5000

ENTRYPOINT ["dotnet", "Galeria.App.dll"]
