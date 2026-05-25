# Curso \*\*2812 - Fundamentos do Azure, Git, Github e DevOps

Aprenda a versionar e publicar pacotes e aplicações no Azure de forma totalmente automatizada utilizando o GitHub como plataforma.

## Criar migrations com EF

dotnet ef migrations add v1 | Cria as migrations.

dotnet ef database update | Se conecta ao banco conforme connection string e aplica as migrations.

## Criar Servidor SQL

Pesquise no Azure por Servidores SQL e crie um servidor para utilizar com os recursos.

## Criar Base de dados SQL

Pesquise por Base de dados SQL

Crie o banco com os recursos gratuitos ou menor custo (opção DTU).

## Comandos do Azure

👉 [Blog](https://balta.io/blog/azure-github-actions)

## Outros comandos

#### Criar as Credenciais de publicação no Azure

```shell
az ad sp create-for-rbac --name "2812demo" --role contributor --scopes /subscriptions/<<SUBSCRIPTION>>/resourceGroups/blog --sdk-auth
```

#### Lista os servidores SQL

```shell
az sql server list --resource-group blog -o table
```

#### Lista os IPs permitidos no SQL Server

```shell
az sql server firewall-rule list --server blogbalta2012sqlserver --resource-group blog -o table
```

#### Adiciona um IP no SQL Server

```shell
az sql server firewall-rule create --resource-group blog --server blogbalta2012sqlserver --name ghactions --start-ip-address 1.2.3.4 --end-ip-address 5.6.7.8
```
