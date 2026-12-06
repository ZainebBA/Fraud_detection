
# Étape 1 : compilation
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copier le dépôt entier pour inclure les dépendances partagées
COPY . .

# Compiler et publier Account
RUN dotnet publish src/Account/Account.csproj \
    -c Release \
    -o /app

# Étape 2 : exécution
FROM mcr.microsoft.com/dotnet/aspnet:10.0

WORKDIR /app

COPY --from=build /app .

ENTRYPOINT ["dotnet", "Account.dll"]
