
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY FoodOrderSystem.csproj ./
RUN dotnet restore FoodOrderSystem.csproj

COPY . .

RUN dotnet publish FoodOrderSystem.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0

WORKDIR /app

COPY --from=build /app/publish .

ENV PORT=8080
ENV ASPNETCORE_URLS=http://0.0.0.0:8080

EXPOSE 8080

ENTRYPOINT ["dotnet", "FoodOrderSystem.dll"]
