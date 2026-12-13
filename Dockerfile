FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/Cinema.Api/Cinema.Api.csproj src/Cinema.Api/
RUN dotnet restore src/Cinema.Api/Cinema.Api.csproj

COPY src/Cinema.Api/ src/Cinema.Api/
RUN dotnet publish src/Cinema.Api/Cinema.Api.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "Cinema.Api.dll"]