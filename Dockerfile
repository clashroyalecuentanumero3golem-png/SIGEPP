FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["Backend/SIGEPP.Api/SIGEPP.Api/SIGEPP.Api.csproj", "Backend/SIGEPP.Api/SIGEPP.Api/"]
RUN dotnet restore "Backend/SIGEPP.Api/SIGEPP.Api/SIGEPP.Api.csproj"
COPY . .
RUN dotnet publish "Backend/SIGEPP.Api/SIGEPP.Api/SIGEPP.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "SIGEPP.Api.dll"]