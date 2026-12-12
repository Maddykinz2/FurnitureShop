FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["FurnitureShop.csproj", "./"]
RUN dotnet restore "FurnitureShop.csproj"

COPY . .
RUN dotnet build "FurnitureShop.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "FurnitureShop.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

COPY --from=publish /app/publish .
RUN mkdir -p /app/App_Data
ENTRYPOINT ["dotnet", "FurnitureShop.dll"]
