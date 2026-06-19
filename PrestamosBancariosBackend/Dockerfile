FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["PrestamosBancariosBackend.csproj", "./"]
COPY ["PrestamosBancarios.Domain/PrestamosBancarios.Domain.csproj", "PrestamosBancarios.Domain/"]
COPY ["PrestamosBancarios.Application/PrestamosBancarios.Application.csproj", "PrestamosBancarios.Application/"]
COPY ["PrestamosBancarios.Infrastructure/PrestamosBancarios.Infrastructure.csproj", "PrestamosBancarios.Infrastructure/"]
RUN dotnet restore "PrestamosBancariosBackend.csproj"

COPY . .
RUN dotnet publish "PrestamosBancariosBackend.csproj" \
    --configuration Release \
    --output /app/publish \
    --no-restore \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "PrestamosBancariosBackend.dll"]
