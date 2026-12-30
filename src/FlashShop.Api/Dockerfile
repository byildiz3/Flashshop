FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["src/FlashShop.Api/FlashShop.Api.csproj","src/FlashShop.Api/"]
COPY ["src/FlashShop.Application/FlashShop.Application.csproj","src/FlashShop.Application/"]
COPY ["src/FlashShop.Infrastructure/FlashShop.Infrastructure.csproj","src/FlashShop.Infrastructure/"]
COPY ["src/FlashShop.Domain/FlashShop.Domain.csproj","src/FlashShop.Domain/"]
COPY ["src/FlashShop.Contracts/FlashShop.Contracts.csproj","src/FlashShop.Contracts/"]
RUN dotnet restore "src/FlashShop.Api/FlashShop.Api.csproj"

COPY src/ src/
RUN dotnet publish "src/FlashShop.Api/FlashShop.Api.csproj" \ 
	--configuration Release \
	--output /app/publish \
	--no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

USER $APP_UID

EXPOSE 8080

ENTRYPOINT ["dotnet","FlashShop.Api.dll"]

