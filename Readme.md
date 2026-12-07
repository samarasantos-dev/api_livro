# Chapter Web API

API REST desenvolvida em **.NET 10** com **Entity Framework Core** e **SQL Server** para gerenciamento de catálogo de livros, com autenticação via **JSON Web Token (JWT)** e documentação interativa via **Swagger UI**.

## Funcionalidades Implementadas

- **Gerenciamento de Livros (`/api/Livros`)**
  - Listagem, consulta por ID, cadastro, atualização e exclusão de livros no banco de dados `Chapter`.
  - Proteção da rota de exclusão (`DELETE /api/Livros/{id}`) com o atributo `[Authorize]`, exigindo token JWT válido.
- **Autenticação de Usuários (`/api/login`)**
  - Validação de credenciais (`email` e `senha`) na tabela de usuários via `UsuarioRepository`.
  - Geração de token JWT assinado com chave simétrica (`HMAC-SHA256`), contendo claims de identificação (`Email` e `Jti`), `Issuer` e `Audience` configurados como `chapter.webapi`.
- **Documentação e Testes com Swagger**
  - Interface Swagger configurada com suporte a segurança **Bearer JWT** (botão **Authorize**), permitindo testar rotas públicas e protegidas diretamente pelo navegador.

## Tecnologias Utilizadas

- **.NET 10** (ASP.NET Core Web API)
- **Entity Framework Core** + **Microsoft.Data.SqlClient**
- **SQL Server** (`SQLEXPRESS` / banco `Chapter`)
- **Microsoft.AspNetCore.Authentication.JwtBearer**
- **Swashbuckle.AspNetCore (Swagger)**

## Estrutura do Projeto

```text
Chapter.WebApi/
├── Contexts/
│   └── ChapterContext.cs          # Contexto do EF Core e conexão com o SQL Server
├── Controllers/
│   ├── LivrosController.cs        # Endpoints CRUD de livros (DELETE protegido com [Authorize])
│   └── LoginController.cs         # Endpoint de login e emissão do token JWT
├── Models/
│   ├── Livro.cs                   # Entidade de livros
│   └── Usuario.cs                 # Entidade de usuários (Id, Email, Senha)
├── Repositories/
│   ├── LivroRepository.cs         # Operações de acesso a dados de livros
│   └── UsuarioRepositories.cs     # Consulta e validação de login de usuários
└── Program.cs                     # Configuração de serviços, JWT Bearer e Swagger