# WebApi - Books & Authors Management

Uma API REST desenvolvida em ASP.NET Core para gerenciamento de livros e autores, utilizando Entity Framework Core e SQL Server.

## 📋 Descrição

Esta aplicação é uma WebApi que permite o gerenciamento de um catálogo de livros e seus autores. Oferece endpoints para operações CRUD (Create, Read, Update, Delete) de autores e livros, com suporte a relacionamentos entre entidades.

## 🛠️ Tecnologias

- **Framework**: ASP.NET Core
- **ORM**: Entity Framework Core
- **Banco de Dados**: SQL Server
- **API Documentation**: OpenAPI/Swagger
- **Linguagem**: C#
- **.NET Version**: Conforme configurado no projeto

## 📁 Estrutura do Projeto

```
WebApi/
├── Controllers/          # Controladores da API
│   └── Teste.cs         # Exemplo de controller
├── Data/
│   └── AppDbContext.cs  # Contexto do Entity Framework
├── Models/              # Modelos de dados
│   ├── AuthorModel.cs   # Modelo de Autor
│   └── BookModel.cs     # Modelo de Livro
├── Interfaces/
│   └── BaseModel.cs     # Interface base para modelos
├── Migrations/          # Migrações do banco de dados
├── Properties/
│   └── launchSettings.json
├── appsettings.json     # Configurações da aplicação
├── Program.cs           # Ponto de entrada
└── WebApi.csproj        # Arquivo do projeto
```

## 📊 Modelos de Dados

### AuthorModel
```csharp
public class AuthorModel : BaseModel
{
    public string Name { get; set; }
    public string Surname { get; set; }
    public ICollection<BookModel> books { get; set; }
}
```

### BookModel
```csharp
public class BookModel : BaseModel
{
    public string Title { get; set; }
    public AuthorModel Author { get; set; }
}
```

## 🚀 Como Executar

### Pré-requisitos
- .NET SDK (versão compatível com o projeto)
- SQL Server instalado e configurado
- Visual Studio ou Visual Studio Code

### Passos

1. **Restaurar as dependências**
   ```bash
   dotnet restore
   ```

2. **Configurar a String de Conexão**
   
   Edite o arquivo `appsettings.json` com suas credenciais do SQL Server:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "server=SEU_SERVIDOR; database=WebApi; trusted_connection=true; trustservercertificate=true;"
   }
   ```

3. **Aplicar as Migrações**
   ```bash
   dotnet ef database update
   ```

4. **Executar a Aplicação**
   ```bash
   dotnet run
   ```

A API estará disponível em: `https://localhost:7xxx` (verifique a porta em `launchSettings.json`)

## 📡 Endpoints

- **GET** `/teste` - Endpoint de teste que retorna "Teste 123"

> Nota: Adicione mais endpoints conforme necessário para gerenciar autores e livros.

## 🔧 Configuração

### appsettings.json
- **ConnectionStrings**: String de conexão do SQL Server
- **Logging**: Configurações de logs da aplicação
- **AllowedHosts**: Hosts permitidos para a API

## 📝 Licença

Este projeto é parte do desenvolvimento da Baroni.

## 👥 Autor

Desenvolvido como projeto de teste.
