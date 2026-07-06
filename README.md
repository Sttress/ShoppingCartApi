# ShoppingCart

API de carrinho de compras em .NET 10, com arquitetura em camadas (Clean Architecture) e CQRS via MediatR.

## Stack

- .NET 10 / ASP.NET Core Minimal APIs
- PostgreSQL + EF Core (Npgsql)
- MediatR 12.5.0 (última versão sob licença livre) + FluentValidation
- Scalar (documentação interativa da API)
- xUnit + Moq (testes)

## Arquitetura

| Projeto | Responsabilidade |
|---|---|
| `ShoppingCart.Domain` | Entidades, regras de negócio, interfaces de repositório |
| `ShoppingCart.Application` | Casos de uso (commands/queries via MediatR), validação, mapeamento pra DTOs |
| `ShoppingCart.Persistence` | EF Core, migrations, seed de dados, implementação dos repositórios |
| `ShoppingCart.Api` | Endpoints HTTP, configuração, tratamento de erro |
| `ShoppingCart.Domain.Tests` | Testes unitários das entidades de domínio |
| `ShoppingCart.Application.Tests` | Testes unitários de validators e handlers |

## Endpoints

### Produtos

| Método | Rota | Descrição |
|---|---|---|
| GET | `/api/products?page=1&pageSize=10` | Lista produtos, paginada |
| GET | `/api/products/{id}` | Busca um produto por id |

### Cupons

| Método | Rota | Descrição |
|---|---|---|
| GET | `/api/cupons?page=1&pageSize=10` | Lista cupons, paginada |
| GET | `/api/cupons/{code}` | Busca um cupom pelo código |

### Carrinhos

| Método | Rota | Descrição |
|---|---|---|
| GET | `/api/carts?page=1&pageSize=10` | Lista carrinhos, paginada |
| POST | `/api/carts` | Cria e finaliza um carrinho |

`POST /api/carts` faz, numa única operação:
- valida que cada produto existe e tem estoque suficiente (quantidades do mesmo produto em linhas repetidas são somadas antes da validação);
- se `couponCode` for informado, valida que o cupom existe e não está expirado, e aplica o desconto;
- decrementa o estoque dos produtos envolvidos e fecha o carrinho (`status: "Closed"`).

Exemplo de requisição:
```json
POST /api/carts
{
  "items": [
    { "productId": "48ed8470-2a25-43df-8800-1d736a36975c", "quantity": 2 }
  ],
  "couponCode": "BEMVINDO10"
}
```

Exemplo de resposta (200):
```json
{
  "id": "079a35cb-b1d8-4443-9055-6d1ee5044058",
  "items": [
    {
      "productId": "48ed8470-2a25-43df-8800-1d736a36975c",
      "productDescription": "AirPods Pro 2ª Geração",
      "unitPrice": 1999.00,
      "quantity": 2,
      "totalPrice": 3998.00
    }
  ],
  "couponCode": "BEMVINDO10",
  "subTotal": 3998.00,
  "discount": 399.80,
  "totalPrice": 3598.20,
  "status": "Closed"
}
```

### Erros

Toda resposta de erro segue o formato `ProblemDetails` (RFC 7807):

| Situação | Status |
|---|---|
| Recurso não encontrado (produto, cupom ou id inexistente) | 404 |
| Requisição inválida (ex.: `page=0`, carrinho sem itens, quantidade ≤ 0) | 400 |
| Conflito de regra de negócio (estoque insuficiente, cupom expirado) | 409 |

Exemplo (404):
```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.5",
  "title": "Recurso não encontrado",
  "status": 404,
  "detail": "Produto '...' não encontrado.",
  "errorCode": "Product.NotFound"
}
```

## Dados de exemplo (seed)

Ao iniciar, a aplicação verifica se as tabelas de produtos e cupons estão vazias e, se estiverem, carrega automaticamente:
- 20 produtos de uma loja de eletrônicos (celulares, tablets, TVs, acessórios);
- 3 cupons: `BEMVINDO10` (10%), `PROMO15` (15%), `DESCONTO5` (R$ 5,00 fixo).

Isso roda uma única vez — reiniciar a aplicação não duplica os dados.

## Como rodar

### Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (para o PostgreSQL)

### Opção 1 — API local, banco em container

```bash
docker compose up -d shoppingcart.db
dotnet run --project ShoppingCart.Api
```

O navegador abre automaticamente em `http://localhost:5290/scalar/v1` com a documentação interativa (a porta exata aparece no console).

O banco fica exposto em `localhost:5433` — porta 5433, não a padrão 5432, para não conflitar com uma instalação local do Postgres. A connection string está em `ShoppingCart.Api/appsettings.json`.

### Opção 2 — tudo em container

```bash
docker compose up -d --build
```

- API: `http://localhost:8080`
- Documentação: `http://localhost:8080/scalar/v1`
- Banco (para inspecionar com um client externo, se precisar): `localhost:5433`

### Zerando o banco

```bash
docker compose down -v
```
Remove o volume do Postgres; a próxima subida recria as tabelas e refaz o seed do zero.

## Testes

```bash
dotnet test ShoppingCart.sln
```

94 testes no total — 34 em `ShoppingCart.Domain.Tests` (regras das entidades `Cart`, `Product`, `Cupom`) e 60 em `ShoppingCart.Application.Tests` (validators e handlers, com dependências mockadas via Moq).
