# FrotaHub

API REST para gerenciamento de frota de caminhões, com veículos, motoristas e viagens, desenvolvida com ASP.NET Core.

## Tecnologias

- C# / .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- AutoMapper
- JWT (autenticação e perfis Admin e Motorista)
- Swagger / OpenAPI
- xUnit e Moq
- Arquitetura em camadas (Domain, Application, Infrastructure, Web)

## Funcionalidades

- Login com token JWT
- CRUD de Veículos, Motoristas, Viagens e Admins
- Controle de status do veículo e do motorista
- Validações na viagem: veículo disponível, motorista ativo, peso da carga dentro da capacidade e data que não esteja no passado
- Busca de veículo e motorista com suas viagens
- Histórico de viagens do motorista
- Paginação nas listagens
- Middleware global de tratamento de exceções
- Testes unitários

## Como rodar

1. Clone o repositório
2. Configure os dados secretos na pasta FrotaHub.Web (ajuste a connection string para o seu SQL Server):

```
dotnet user-secrets set "Jwt:Token" "uma-chave-com-no-minimo-32-caracteres"
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=SEU_SERVIDOR;Database=FrotaHub;Trusted_Connection=True;TrustServerCertificate=True"
dotnet user-secrets set "AdminInicial:Nome" "Admin"
dotnet user-secrets set "AdminInicial:Email" "admin@exemplo.com"
dotnet user-secrets set "AdminInicial:Senha" "SenhaForte123!"
```

3. Execute as migrations: dotnet ef database update --project FrotaHub.Infrastructure --startup-project FrotaHub.Web
4. Rode o projeto: dotnet run --project FrotaHub.Web
5. Acesse o Swagger em: https://localhost:{porta}/swagger
6. Faça login em POST /Usuarios com o email e a senha do admin, copie o token e cole em Authorize

## Testes

Para rodar os testes: dotnet test
