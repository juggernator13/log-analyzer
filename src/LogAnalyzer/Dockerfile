FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY src/LogAnalyzer/LogAnalyzer.csproj src/LogAnalyzer/
RUN dotnet restore src/LogAnalyzer/LogAnalyzer.csproj
COPY src/ src/
RUN dotnet publish src/LogAnalyzer/LogAnalyzer.csproj -c Release -o /app/publish --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/runtime:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
USER $APP_UID
ENTRYPOINT ["dotnet", "LogAnalyzer.dll"]