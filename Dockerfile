FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src
COPY ["GTWorldAPI.csproj", "./"]
RUN dotnet restore "GTWorldAPI.csproj"
COPY . .
WORKDIR "/src/"
RUN dotnet build "GTWorldAPI.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "GTWorldAPI.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "GTWorldAPI.dll"]
