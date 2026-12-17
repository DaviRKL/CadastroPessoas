# Sistema de Cadastro de Clientes

Aplicação server-side para cadastro e gerenciamento de clientes, desenvolvida com ASP.NET Core MVC.

## Tecnologias

- C# e .NET 8
- ASP.NET Core MVC e Razor Views
- Entity Framework Core 8 e SQL Server LocalDB
- Bootstrap, jQuery e IMask
- BrasilAPI para consulta de CEP e preenchimento de endereço

## Funcionalidades

- CRUD assíncrono de clientes (listar, consultar, cadastrar, editar e excluir)
- Validação dos dados com DataAnnotations
- Estado civil representado por `enum`
- Evolução do banco de dados por migrations do Entity Framework Core
- Máscara de CEP e preenchimento de logradouro, bairro, cidade e UF via BrasilAPI

## Pré-requisitos

- .NET 8 SDK
- SQL Server Express LocalDB (disponível no Windows)
- Ferramenta `dotnet-ef` na versão 8.0.34
- Acesso à internet para consulta de CEP pela BrasilAPI e carregamento do IMask

## Executar localmente

No terminal do Windows:

```powershell
git clone https://github.com/DaviRKL/CadastroPessoas.git
cd CadastroPessoas
dotnet tool install --global dotnet-ef --version 8.0.34
dotnet restore
dotnet ef database update
dotnet run
```

Se `dotnet-ef` já estiver instalado, atualize-o com:

```powershell
dotnet tool update --global dotnet-ef --version 8.0.34
```

A aplicação usa a conexão `CadastroPessoasContext` definida em `appsettings.json`, configurada para SQL Server LocalDB. Após iniciar, abra no navegador a URL indicada pelo comando `dotnet run`.

> A migration de validações reduz o tamanho máximo de algumas colunas. Antes de aplicá-la em um banco que já contenha dados, faça backup e confira se os valores existentes respeitam os limites definidos no modelo.
