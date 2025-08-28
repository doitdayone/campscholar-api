FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY campscholar-apis.sln ./
COPY APIs/APIs.csproj APIs/
COPY Core/Core.csproj Core/
COPY Domain/Domain.csproj Domain/
COPY Infrastructure/Infrastructure.csproj Infrastructure/
COPY UnitTest/UnitTest.csproj UnitTest/

RUN dotnet restore

COPY . .
WORKDIR /src/APIs
RUN dotnet build -c Release -o /app/build
RUN dotnet publish -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish ./
ENV ASPNETCORE_URLS=http://+:80
EXPOSE 80
EXPOSE 443
ENTRYPOINT ["dotnet", "APIs.dll"]
