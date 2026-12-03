FROM node:26-alpine AS web
WORKDIR /repo
COPY package.json package-lock.json ./
COPY src/web/package.json src/web/
RUN npm ci --workspace web
COPY src/web src/web
RUN npm run build --workspace web

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS api
WORKDIR /repo
COPY global.json Directory.Build.props Directory.Packages.props ./
COPY src/SignatureStudio.Core/SignatureStudio.Core.csproj src/SignatureStudio.Core/
COPY src/SignatureStudio.Blazor/SignatureStudio.Blazor.csproj src/SignatureStudio.Blazor/
COPY src/SignatureStudio.Api/SignatureStudio.Api.csproj src/SignatureStudio.Api/
RUN dotnet restore src/SignatureStudio.Api
COPY src/SignatureStudio.Core src/SignatureStudio.Core
COPY src/SignatureStudio.Blazor src/SignatureStudio.Blazor
COPY src/SignatureStudio.Api src/SignatureStudio.Api
COPY --from=web /repo/src/web/dist src/SignatureStudio.Api/wwwroot
RUN dotnet publish src/SignatureStudio.Api --configuration Release --no-restore --output /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=api /app .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "SignatureStudio.Api.dll"]
