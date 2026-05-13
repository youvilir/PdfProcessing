FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY PdfProcessing.sln ./
COPY src/PdfProcessing.Domain/PdfProcessing.Domain.csproj src/PdfProcessing.Domain/
COPY src/PdfProcessing.Application/PdfProcessing.Application.csproj src/PdfProcessing.Application/
COPY src/PdfProcessing.Infrastructure/PdfProcessing.Infrastructure.csproj src/PdfProcessing.Infrastructure/
COPY src/PdfProcessing.Contracts/PdfProcessing.Contracts.csproj src/PdfProcessing.Contracts/
COPY src/PdfProcessing.ApiGateway/PdfProcessing.ApiGateway.csproj src/PdfProcessing.ApiGateway/

RUN dotnet restore src/PdfProcessing.ApiGateway/PdfProcessing.ApiGateway.csproj

COPY src/ src/

RUN dotnet publish src/PdfProcessing.ApiGateway/PdfProcessing.ApiGateway.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "PdfProcessing.ApiGateway.dll"]
