# Azure Fundamentals

Documentação sobre utilização da Nuvem Azure

## Primeiros Passos

1. Acesse **Assinaturas** para acompanhar os serviços utilizados e qual o custo.
1. Utilize a caixa de pesquisa principal para criar e gerenciar os recursos para cada aplicação.

## Grupo de Recursos

Inicie criando um Resource Group. Ex: Demos para demonstrações.

É criação de uma "rede", vinculando serviços como storage, server e aplicação, garantindo que tudo está junto, com uma latência menor.

Caso não seja criado, ao criar a aplicação, o Azure irá gerar ou solicitar para apontar um resource group.

## Hospedando aplicação

Crie um recurso para hospedar a aplicação. Pesquise por Serviços de Aplicativos (App Services) e vincule ao grupo de recursos.

1. Defina o nome do aplicativo web. Ex: balta-blog-exemplo
1. Tipo de publicação -> **Code** para aplicação com .NET framework.
   Obs: Se fossem apenas paginas html e js, poderia ser escolhida a opção Aplicativo Web Estático.
1. Selecione a Stack (pilha) -> .NET 7.
1. Sistema Operacional -> Linux (Normalmente menor custo).
1. Região -> Brasil
1. Plano de cobrança -> Escolha o gratuito disponível.

Demais opções de personalização somente nos planos pagos como certificado SSL e dominio custom, espaço em disco e memoria.

Avance e aguarde a criação da hospedagem para o aplicativo web.

## Configurando aplicação

Após criar o serviço de aplicativo, temos disponível a url para acesso. Ex: <https://balta-blog-exemplo.azurewebsites.net/>

No plano gratuito leva alguns minutos para acesso, pois é gerada instancia e feito todo processo de inicialização.

Agora no painel da aplicação, acesse o menu Configuração.

Em General Settings:

Habilite o Http 2.0 -> Versão aprimorada, porém não funciona com navegadores antigos.

Nas versões pagas, é possivel habilitar o **Always On**, evitando que o serviço seja desativado quando fora de uso (pode ter custos maiores por nunca desligar).

## Escalonando a aplicação

Nas opções do painel, temos as opções para escalonar as aplicações:
Obs: Caso hajam varias aplicações no mesmo serviço de aplicativo, todos serão escalonados.

Escalar verticalmente -> Configura os recursos de 1 maquina para rodar a aplicação.

Escalar horizontalmente -> Configura várias máquinas para rodar a aplicação.

A melhor prática é **escalar horizontalmente**, com maquinas com configurações mais simples trabalhando em conjunto, sendo usadas apenas quando necessário. Assim, só temos o custo das maquinas quando usadas.

Escala Manual -> Permite selecionar os recursos manualmente.

Escala Automática -> Configuração recomendada, otimizando os custos conforme utilização baseado em regras pré definidas.

## Publicando a aplicação

Como já temos a hospedagem para aplicação no Azure, vamos trabalhar na aplicação via GitHub e publicar no Azure.

1. Selecione o aplicativo Web no Azure e acesse o Centro de Implantação.

1. Escolha o CI/CD do GitHub, autentique com sua conta e selecione o projeto.

1. Será gerado o arquivo com o workflow configuration.

1. Salve a configuração e acompanhe o workflow (muito demorado) ser executado nos actions do seu projeto no GitHub.

## Dominio personalizado e SSL

Use a opção Custom Domains. Aponte o IP e crie um registro A no DNS do seu site ou um TXT record com @.
Obs: Essa e demais verificações são validadas no Domain Verification.

Use a opção TLS/SSL Para importar ou comprar um certificado digital.

Armazene o certificado no Key vault (Armazenamento secreto) do Azure.

## Azure Secrets

Acesse Azure -> Aplicativo Web -> Configuration -> Application settings

Nessa área é possivel criar segredos para guardar informações sensiveis como senhas, chaves api e conexões com banco de dados.

Utilize as convenções de nome para poder espelhar os segredos com os appsettings locais do projeto.

Ex: Conexão criada com o nome DefaultConnection no Azure. No appsettings ficaria:

```json
"ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=Blog;User ID=sa;Password=password"
  },
```

Nesse exemplo, ao executar o app localmente, são lidas as informações do **appsettings.json** com base na classe que faz o vinculo das propriedades **Secrets**.

Caso seja executado o aplicativo no Azure, serão lidas as informações do **Application settings** do **Azure**.

Para acessar um nó do appsettings no Linux rodando no Azure, deve ser informada a section, seguindo por 2 underlines.

Ex: secrets no appsettins.json local

```json
"Secrets": {
"JwtKey": "JWT LOCAL",
"ApiKey": "API KEY LOCAL"
}
```

```csharp
public class Secrets
{
    public string? JwtKey { get; set; } = "MinhaChaveJwtAqui";
    public string? ApiKey { get; set; } = String.Empty;
}
```

Recuperando a informação do JwtTokenSecret dentro de Secrets.
No Azure com um novo application setting: **Secrets\_\_JwtTokenSecret**

## Contas de armazenamento

Para armazenar imagens, documentos e PDFs, a solução de storage é ideal. Para videos, é melhor escolher outras plataformas VOD como Vimeo e YouTube, devido ao alto custo de rede do Azure para download e upload.

Crie uma conta de armazenamento com vinculando ao grupo de recursos da aplicação. Escolha a opção local com o minimo de recursos.

Para gerenciar o storage baixe o [Storage Explorer](https://azure.microsoft.com/en-us/products/storage/storage-explorer), selecionando seu sistema operacional.

Use Storage Explorer -> Contas de Armazenamento -> Blob Containers. O Blog Container é como se fosse uma pasta para organizar as imagens e documentos.

Níveis de acesso:

- Private -> Sem acesso anonimo. Somente com chave de acesso.
- Blob -> Acesso anonimo para leitura somente para os arquivos.
- Container -> Acesso anonimo para arquivos e pastas.

Crie um Blob e atribua a permissão container. Faça o upload de uma imagem para testes.

## Acessando o storage com uma chave de acesso

Acesse a conta de armazenamento -> Chaves de acesso. Copie a connection string para o appsettings como AzureStorageConnectionString.

Adicione o pacote para trabalhar com Blobs

```csharp
dotnet add package Azure.Storage.Blobs --version 12.12.0
```

No Program.cs, adicione os namespaces:

```csharp
using System.Text.RegularExpressions;
using Azure.Storage.Blobs;
```

## Criando banco de dados

Procure no Azure por Bancos de dados SQL

Crie o servidor, informando autenticação sql com um usuario e senha fortes.

Escolha opção DTU na forma de cobrança. Aqui ja é totalizado custo de armazenamento e processamento.

## Configurando a conexão

Após a criação do banco, é necessário configurar a segurança de acesso.

Pesquise por Server e acesse Menu -> Segurança -> Rede.

Selecione Acesso publico -> Redes Selecionadas -> Regras de firewall.

Adicione o seu IP (se possivel trabalhar com IP fixo).

## Azure no terminal

Baixe o [Azure CLI](https://learn.microsoft.com/pt-br/cli/azure/).

### Login

Faça o login no Azure com o comando az login

Para conferir suas contas, utilize **az account list -o table** Obs: o sufixo -o table é opcional.

Para exibir a conta ativa no momento **az account show**.

Se necessário alterar, utilize **az account set --subscription XXXX-XXXX-XXX** (x é o ID da conta).

### Grupo de recursos

**az group list -o table** | Exibe todos os grupos na conta.

**az group delete --name NomeDoGrupo** | Exclui o grupo de recursos e todos os sub recursos em cascata!!!!

**az group create --name NomeDoMeuNovoGrupo --location brazilsouth**| Cria um novo grupo de recursos.

### Armazenamento

**az storage account list -o table** | Exibe todos os grupos de storages

**az storage account create --name blogstorage2812 --resource-group blog -l brazilsouth --sku Standard_LRS** | Cria um novo storage apontando para um resource group

**az storage account delete --name NomeDoStorageAccount** | Exclui o storage

**az storage account show-connection-string --name baltablogexemplostorage** | Exibe a conexão com o storage

### Plano de serviço de aplicativos

**az appservice plan list** | Exibe todos os planos de serviço. Os WebApps são cobrados a partir dele.

**az appservice plan create --name meuplano --resource-group meugrupo --sku F1 --is-linux --location brazilsouth** | Cria um novo serviço de aplicativo com SKU gratuito para ser executado em maquina linux. Obs: Altere o location para _eastus_ caso a região do brasil não esteja disponível.

**az appservice plan delete --name** | Exclui o plano de serviço.

### Criando o aplicativo web

**az webapp list**| Exibe todos os WebApps de todos os grupos de recursos

**az webapp list-runtimes** | Exibe os runtimes suportados pela maquina que irá rodar o webapp.

**az webapp create --name nome-exclusivo-do-web-app --plan nomeDoPlanoDeServico --resource-group nomeDoGrupoDeRecursos --runtime "DOTNETCORE:7.0"** | Cria o aplicativo web com as atribuições de plano e grupo, além da plataforma de runtime.

**az webapp browse -n nomeDoWebApp --resource-group nomeDoResourceGroup** | abre o aplicativo no navegador
