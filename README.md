# InfoStore API

API desenvolvida em C# (.NET 9.0) utilizando Entity Framework Core e PostgreSQL como banco de dados.
O projeto faz parte de um sistema de gerenciamento de loja online (e-commerce), incluindo controle de clientes, produtos, pedidos, itens de pedido e rastreamento.

## Tecnologias Utilizadas

- .NET 9.0
- Entity Framework Core
- PostgreSQL
- AutoMapper
- Swagger/OpenAPI

## Requisitos

- .NET SDK 9.0 ou superior
- PostgreSQL em execução local
- Ferramenta EF Core CLI instalada:

```
dotnet tool install --global dotnet-ef
```

## Configuração do Banco de Dados

Crie um banco de dados PostgreSQL (exemplo):

```sql
CREATE DATABASE infoStore_DB;
```

No arquivo `appsettings.json`, configure a string de conexão:

```json
"ConnectionStrings": {
  "PgConnection": "Host=localhost;Port=5432;Pooling=true;Database=infoStore_DB;User Id=postgres;Password=SUASENHA"
}
```

Aplique as migrações do Entity Framework:

```
cd api
dotnet ef database update
```

## Executando a API

Navegue até o diretório principal da API:
```
cd api
```

Execute o projeto:

```
dotnet run
```

## Testando com Swagger

Após executar a API, acesse:

```
http://localhost:5000/swagger/index.html
```

ou

```
https://localhost:5001/swagger/index.html
```

O Swagger exibirá todas as rotas disponíveis:

- **Customer** - Gerenciamento de clientes (CRUD completo)
- **Product** - Gerenciamento de produtos (CRUD completo)
- **Order** - Gerenciamento de pedidos (CRUD + finalização)
- **OrderItem** - Gerenciamento de itens de pedido
- **Tracking** - Rastreamento de pedidos

## Estrutura da API

### Endpoints Principais

#### Customer (Clientes)
- `GET /api/Customer` - Lista todos os clientes
- `GET /api/Customer/{id}` - Busca cliente por ID
- `POST /api/Customer` - Cria um novo cliente
- `PUT /api/Customer/{id}` - Atualiza um cliente
- `DELETE /api/Customer/{id}` - Remove um cliente

#### Product (Produtos)
- `GET /api/Product` - Lista todos os produtos
- `GET /api/Product/{id}` - Busca produto por ID
- `POST /api/Product` - Cria um novo produto
- `PUT /api/Product/{id}` - Atualiza um produto
- `DELETE /api/Product/{id}` - Remove um produto

#### Order (Pedidos)
- `GET /api/Order` - Lista todos os pedidos
- `GET /api/Order/{id}` - Busca pedido por ID
- `POST /api/Order` - Cria um novo pedido
- `PUT /api/Order/{id}` - Atualiza um pedido
- `PATCH /api/Order/{id}/finalize` - Finaliza um pedido
- `DELETE /api/Order/{id}` - Remove um pedido

#### OrderItem (Itens de Pedido)
- `GET /api/Order/{orderId}/item` - Lista itens de um pedido
- `GET /api/Order/{orderId}/item/{productId}` - Busca item específico
- `POST /api/Order/{orderId}/item` - Adiciona item ao pedido
- `PATCH /api/Order/{orderId}/item/{productId}/quantity` - Atualiza quantidade
- `DELETE /api/Order/{orderId}/item/{productId}` - Remove item do pedido

#### Tracking (Rastreamento)
- `GET /api/Tracking` - Lista todos os rastreamentos
- `GET /api/Tracking/{id}` - Busca rastreamento por ID
- `GET /api/Tracking/code/{code}` - Busca rastreamento por código
- `POST /api/Tracking` - Cria um novo rastreamento
- `PUT /api/Tracking/{id}` - Atualiza um rastreamento
- `DELETE /api/Tracking/{id}` - Remove um rastreamento

## Principais Comandos EF Core

| Comando                                   | Descrição                       |
| ----------------------------------------- | ------------------------------- |
| `dotnet ef migrations add NomeDaMigracao` | Cria uma nova migração          |
| `dotnet ef database update`               | Aplica as migrações ao banco    |
| `dotnet ef database drop`                 | Exclui o banco de dados atual   |
| `dotnet ef migrations remove`             | Remove a última migração criada |

## Arquitetura

O projeto segue uma arquitetura em camadas:

- **Controllers** - Endpoints da API REST
- **Services** - Lógica de negócio
- **Repository** - Acesso a dados (Entity Framework)
- **DTOs** - Data Transfer Objects (validação e segurança)
- **Models** - Entidades do domínio
- **Mapping** - Configuração do AutoMapper (conversão DTO ↔ Model)

## Autores

Projeto desenvolvido para a disciplina Linguagem de Programação 2.

Membros:

- Italo Monteiro Silva
- Davi dos Santos Nascimento
- Felipe da Silva Lobão
- Ângelo Rodrigues dos Santos

