# Pacote com dependência privada

Esse projeto é para aprendizado e testes dos recursos do GitHub.

Abaixo schema yml com adição e autenticação de pacote privado do NuGet do GitHub:

```yml
name: Build and deploy package

on:
  push:
    branches:
      - main

jobs:
  build-and-deploy:
    runs-on: ubuntu-latest

    steps:
      - uses: actions/checkout@main

      - name: Set up .NET Core
        uses: actions/setup-dotnet@v2
        with:
          dotnet-version: "7.0.x"

      # Adiciona a fonte dos pacotes dependentes. A senha deve ser armazenada conforme indicado.
      - name: Add GitHub Packages Source
        run: dotnet nuget add source https://nuget.pkg.github.com/thiagokj/index.json -n github -u thiagokj -p ${{ secrets.GH_TOKEN }} --store-password-in-clear-text

      - name: Build with dotnet
        run: dotnet build --configuration Release

      - name: Run test
        run: dotnet test

      - name: Create the package
        run: dotnet pack --configuration Release

      - name: Publish
        run: >-
          dotnet nuget push "bin/Release/*.nupkg"
          -k ${{ secrets.GH_TOKEN }} -s https://nuget.pkg.github.com/thiagokj/index.json
```
