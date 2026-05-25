# Usando o GitHub Packages

Projeto para estudos e aprendizado.

## Primeiros passos

1. Crie um projeto privado no GitHub.
1. No terminal, selecione um diretorio e faça um **git clone url-do-repo**.
1. Entre na pasta do projeto e crie uma lib com **dotnet new classlib**.
1. Crie um .gitignore para enviar somente arquivos necessários ao GitHub **dotnet new gitignore**.
1. Adicione os novos arquivos e alterações no git com **git add --all**.
1. Salve as alterações com **git commit -m "Versão 1"** .
1. Envie para o GitHub **git push -u origin main**.

## Criando workflow

1. Crie um novo arquivo informando o diretorio com **.github/workflows/main.yml**.
   Nesse arquivo, serão passadas ações para gerar um build e fazer o deploy.

1. Adicione as informações essenciais ao **\*.csproj**

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net7.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>

    <PackageId>FirstPrivatePkgExample</PackageId>
    <Version>1.0.0</Version>
    <Authors>Thiago</Authors>
    <Company>student</Company>
    <PackageDescription>Pacote para aprendizado e exemplo</PackageDescription>
    <Description>Another conversor decimal to int (just test project)</Description>
    <RepositoryUrl>https://github.com/thiagokj/first-private-package</RepositoryUrl>
  </PropertyGroup>
</Project>
```

1. Realize testes locais de construção e empacotamento.

```Csharp
dotnet build --configuration Release
dotnet pack --configuration Release
```

## Publicando o pacote no GitHub Packages

1. Verifique os pacotes locais que você possui com **dotnet nuget list source**.
   https://nuget.pkg.github.com/
