FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY PdfProcessing.sln ./
COPY src/PdfProcessing.Domain/PdfProcessing.Domain.csproj src/PdfProcessing.Domain/
COPY src/PdfProcessing.Application/PdfProcessing.Application.csproj src/PdfProcessing.Application/
COPY src/PdfProcessing.Infrastructure/PdfProcessing.Infrastructure.csproj src/PdfProcessing.Infrastructure/
COPY src/PdfProcessing.Contracts/PdfProcessing.Contracts.csproj src/PdfProcessing.Contracts/
COPY src/PdfProcessing.BackgroundWorker/PdfProcessing.BackgroundWorker.csproj src/PdfProcessing.BackgroundWorker/

RUN dotnet restore src/PdfProcessing.BackgroundWorker/PdfProcessing.BackgroundWorker.csproj

COPY src/ src/

RUN dotnet publish src/PdfProcessing.BackgroundWorker/PdfProcessing.BackgroundWorker.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/runtime:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "PdfProcessing.BackgroundWorker.dll"]
