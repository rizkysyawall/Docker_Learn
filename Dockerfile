FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Lab-Dockerv2/Lab-Dockerv2.csproj", "Lab-Dockerv2/"]
RUN dotnet restore "Lab-Dockerv2/Lab-Dockerv2.csproj"
COPY . .
WORKDIR "/src/Lab-Dockerv2"
RUN dotnet build "Lab-Dockerv2.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Lab-Dockerv2.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Lab-Dockerv2.dll"]
