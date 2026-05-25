# balta-projects-archive

Este repositório é um arquivo histórico dos projetos desenvolvidos durante minha jornada de aprendizado na [balta.io](https://balta.io). Cada projeto aqui era um repositório separado no GitHub e foi preservado exatamente como estava, refletindo o estado do meu conhecimento na época. Nenhum deles recebe atualizações ou manutenção.

O código cobre o período de dezembro de 2022 até fevereiro de 2024, passando por C#, ASP.NET Core, Entity Framework, Dapper, Blazor e React. Lendo em ordem cronológica dá para acompanhar a progressão: das primeiras APIs e SQL puro até modelagem de domínio rico, identity customizado e deploy como PWA.

---

## Blazor

Projetos usando [Blazor](https://dotnet.microsoft.com/apps/aspnet/web-apps/blazor), o framework da Microsoft para criar interfaces web interativas com C# no lugar de JavaScript. Vai de exemplos básicos até uma masterclass completa de PWA.

| Projeto | Descrição | Última atualização |
|---|---|---|
| [2024-02-15-masterclass-blazor-wasm-pwa](blazor/2024-02-15-masterclass-blazor-wasm-pwa) | Masterclass: Blazor **WebAssembly** (WASM, C# compilado rodando diretamente no browser) publicado como **PWA** (Progressive Web App, instalável em mobile e desktop) | 2024-02-15 |
| [BlazorChallengeIBGE](blazor/BlazorChallengeIBGE) | Challenge consumindo a API pública do IBGE para explorar dados geográficos do Brasil com Blazor | 2023-12-21 |
| [BlazorShop3002-NET8](blazor/BlazorShop3002-NET8) | Loja virtual construída com Blazor no .NET 8 | 2023-12-06 |
| [BlazorCustomIdentity](blazor/BlazorCustomIdentity) | Implementação customizada do **Identity** (sistema de autenticação e gerenciamento de usuários do ASP.NET Core) em Blazor | 2023-12-06 |
| [blazor-shop-exemplos](blazor/blazor-shop-exemplos) | Exemplos e componentes de loja em Blazor | 2023-10-04 |

---

## Série Todo

Uma série progressiva de **APIs REST** (APIs HTTP que seguem o estilo Representational State Transfer) de lista de tarefas, onde cada iteração adiciona novos padrões e recursos do .NET 8 sobre a anterior.

| Projeto | Descrição | Última atualização |
|---|---|---|
| [TodoNet8v4](todo-series/TodoNet8v4) | Todo API — iteração 4: versão final com .NET 8 | 2023-11-28 |
| [TodoNet8v3](todo-series/TodoNet8v3) | Todo API — iteração 3 | 2023-11-28 |
| [TodoNet8v2](todo-series/TodoNet8v2) | Todo API — iteração 2 | 2023-11-24 |
| [TodoNet8v1](todo-series/TodoNet8v1) | Todo API — iteração 1: ponto de partida | 2023-11-24 |
| [todo-csharp-lista-de-tarefas](todo-series/todo-csharp-lista-de-tarefas) | App de lista de tarefas em C# (curso balta.io) | 2023-08-08 |
| [FirstTodoAspNetAPI](todo-series/FirstTodoAspNetAPI) | Primeira API REST de tarefas com ASP.NET Core | 2023-02-20 |

---

## Blog ASP.NET

Série em múltiplas partes construindo uma API de Blog com ASP.NET Core, evoluindo de validações básicas até autenticação, segurança, performance e deploy na nuvem com Azure.

| Projeto | Descrição | Última atualização |
|---|---|---|
| [BaltaBlogAzure2812](blog-aspnet/BaltaBlogAzure2812) | Blog publicado e rodando no **Azure** (plataforma de nuvem da Microsoft) | 2023-03-06 |
| [blog-balta-to-azure](blog-aspnet/blog-balta-to-azure) | Pipeline de deploy levando a API do Blog para o Azure | 2023-03-04 |
| [BlogAspNet_Env_pt5](blog-aspnet/BlogAspNet_Env_pt5) | Blog API pt.5: gerenciamento de ambiente e configuração | 2023-02-25 |
| [BlogAspNet_Perf_pt4](blog-aspnet/BlogAspNet_Perf_pt4) | Blog API pt.4: otimizações de performance | 2023-02-25 |
| [BlogAspNet_Safe_pt3](blog-aspnet/BlogAspNet_Safe_pt3) | Blog API pt.3: segurança e proteção de endpoints | 2023-02-25 |
| [BlogAspNet_Auth_Auto_pt2](blog-aspnet/BlogAspNet_Auth_Auto_pt2) | Blog API pt.2: autenticação e autorização | 2023-02-22 |
| [BlogAspNet_Validations_pt1](blog-aspnet/BlogAspNet_Validations_pt1) | Blog API pt.1: validação de dados | 2023-02-21 |
| [BaltaBlog_Dapper](blog-aspnet/BaltaBlog_Dapper) | Camada de acesso a dados do Blog com **Dapper** (micro-ORM leve para .NET que executa SQL diretamente) | 2023-02-15 |

---

## Fundamentos

Estudos de base cobrindo os conceitos centrais de C# e .NET: POO, SQL, acesso a dados, injeção de dependência, modelagem de domínio e DevOps.

| Projeto | Descrição | Última atualização |
|---|---|---|
| [razor-pages-exemplos](fundamentos/razor-pages-exemplos) | Exemplos com **Razor Pages** (framework web do ASP.NET Core baseado em páginas, mais simples que MVC) | 2023-08-16 |
| [api-com-aspnetcore-e-dapper](fundamentos/api-com-aspnetcore-e-dapper) | API REST construída com ASP.NET Core e Dapper | 2023-03-29 |
| [refatorando-para-testes-unitarios](fundamentos/refatorando-para-testes-unitarios) | Refatorando código de produção para um design testável com testes unitários | 2023-03-23 |
| [refatorando-com-di-ioc-e-dip](fundamentos/refatorando-com-di-ioc-e-dip) | Refatoração aplicando **DI** (Injeção de Dependência), **IoC** (Inversão de Controle) e **DIP** (Princípio da Inversão de Dependência) | 2023-03-19 |
| [injecao-de-dependencia-conceitual-csharp](fundamentos/injecao-de-dependencia-conceitual-csharp) | Conceitos de injeção de dependência explicados com código C# | 2023-03-19 |
| [modelando-dominios-ricos](fundamentos/modelando-dominios-ricos) | Modelagem de domínio rico com **DDD-Lite** (padrões de Domain-Driven Design aplicados sem a sobrecarga completa do DDD) | 2023-03-15 |
| [utm-builder-csharp-curso-balta](fundamentos/utm-builder-csharp-curso-balta) | Gerador de links UTM construído em C# como projeto do curso balta.io | 2023-03-15 |
| [devops-fundamentals](fundamentos/devops-fundamentals) | Fundamentos de DevOps: pipelines de CI/CD, containerização e estratégias de deploy | 2023-03-01 |
| [Conceitos_POO](fundamentos/Conceitos_POO) | Conceitos e padrões de **POO** (Programação Orientada a Objetos) em C# | 2023-02-23 |
| [FirstAspNetAPI](fundamentos/FirstAspNetAPI) | Primeira API REST construída com ASP.NET Core | 2023-02-20 |
| [Balta_EF_FluentMapping](fundamentos/Balta_EF_FluentMapping) | Configurações de mapeamento com a **Fluent API** do Entity Framework | 2023-02-19 |
| [Balta_EntityFramework](fundamentos/Balta_EntityFramework) | Fundamentos do Entity Framework Core e modelagem de dados | 2023-02-17 |
| [SqlServer_Fundamentals](fundamentos/SqlServer_Fundamentals) | Fundamentos de SQL Server: queries, joins, índices e stored procedures | 2023-02-17 |
| [Balta_POO](fundamentos/Balta_POO) | Programação orientada a objetos com C# (curso balta.io) | 2023-02-16 |
| [BaltaDataAccess_Dapper](fundamentos/BaltaDataAccess_Dapper) | Padrões de camada de acesso a dados com Dapper | 2023-02-16 |

---

## Packages

Experimentos publicando pacotes **NuGet** reutilizáveis (o registro de pacotes do ecossistema .NET, equivalente ao npm do JavaScript ou pip do Python).

| Projeto | Descrição | Última atualização |
|---|---|---|
| [balta-money-extensions](packages/balta-money-extensions) | Extensions de tipo monetário para C# | 2023-02-28 |
| [first-private-package](packages/first-private-package) | Primeiro experimento publicando um pacote NuGet | 2023-02-28 |
| [second-private-package](packages/second-private-package) | Segundo experimento publicando um pacote NuGet | 2023-02-28 |

---

## Frontend

| Projeto | Descrição | Última atualização |
|---|---|---|
| [2804-react-legado](frontend/2804-react-legado) | Projeto React legado do curso balta.io #2804 | 2022-12-22 |
