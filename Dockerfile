FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Wardrobe.Core/Wardrobe.Core.csproj Wardrobe.Core/
COPY Wardrobe.Application/Wardrobe.Application.csproj Wardrobe.Application/
COPY Wardrobe.Infrastructure/Wardrobe.Infrastructure.csproj Wardrobe.Infrastructure/
COPY Wardrobe.API/Wardrobe.API.csproj Wardrobe.API/

RUN dotnet restore Wardrobe.API/Wardrobe.API.csproj

COPY . .
RUN dotnet publish Wardrobe.API/Wardrobe.API.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "Wardrobe.API.dll"]
