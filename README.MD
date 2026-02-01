# 📦 Pedidos API

API REST simples para **gestão de pedidos**, construída com **.NET 8**, **Minimal APIs**, **Entity Framework Core 8** e **SQL Server (Docker)**.

Este projeto tem foco didático e prático, simulando um cenário real de backend, com versionamento de banco via migrations e boas práticas básicas de organização.

---

## 🚀 Tecnologias utilizadas

- **.NET 8**
- **ASP.NET Core Minimal APIs**
- **Entity Framework Core 8**
- **SQL Server 2022 (Docker)**
- **Docker / Docker Compose**

---

## 📁 Estrutura do projeto

```bash
Pedidos.Api/
├── Data/
│   ├── AppDbContext.cs
│   └── Mappings/
├── Models/
│   ├── Pedido.cs
│   └── ItemPedido.cs
├── Migrations/
├── Program.cs
├── appsettings.json
└── README.md
```

---

## 🧠 Domínio

### Pedido

- Id
- DataCriacao
- Cliente
- ValorTotal
- Itens

### ItemPedido

- Id
- PedidoId
- Produto
- Quantidade
- PrecoUnitario

Relacionamento:

- **Pedido 1:N ItemPedido**

---

## 🐳 Subindo o SQL Server com Docker

```bash
docker run -e "ACCEPT_EULA=Y" \
  -e "SA_PASSWORD=StrongP@ssw0rd!" \
  -p 1433:1433 \
  --name sqlserver_minimal_api \
  -d mcr.microsoft.com/mssql/server:2022-latest
```

---

## 🔌 Connection String

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost,1433;Database=PedidosDb;User Id=sa;Password=StrongP@ssw0rd!;TrustServerCertificate=True"
}
```

---

## 🗄️ Migrations (EF Core)

### Criar migration

```bash
dotnet ef migrations add InitialCreate
```

### Aplicar no banco

```bash
dotnet ef database update
```

---

## ▶️ Executando a aplicação

```bash
dotnet run
```

---

## 📌 Endpoints principais

### Criar pedido

```http
POST /pedidos
```

### Listar pedidos

```http
GET /pedidos
```

### Buscar pedido por ID

```http
GET /pedidos/{id}
```

---

## 📈 Próximos passos

- Validações
- DTOs
- Autenticação JWT
- Docker Compose
- Testes automatizados

---

## 🧑‍💻 Autor

Projeto para estudo e prática em **Backend com .NET**.
