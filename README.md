# Controle de Estoque

Aplicação de cadastro de produtos e gestão de estoque.

## Stack

- Backend: ASP.NET Core, Identity, JWT Bearer, Swagger, FluentValidation, Serilog, SQLite
- Frontend: Vue 3, Vite, Vue Router, Pinia, Axios
- Arquitetura: separação em `Domain`, `Application`, `Infrastructure` e `Api`

## Funcionalidades

- Login de usuário
- Cadastro de usuário
- Cadastro e listagem de produtos
- Cadastro de movimentações de estoque
- Listagem de movimentações
- Middleware global para tratamento de erros
- Logs estruturados com Serilog

## Como executar

### Backend

```powershell
cd backend\src\StockManager.Api
dotnet run
```

API: `http://localhost:5050/api` ou `http://localhost:44363/api`

Swagger: `http://localhost:5050/swagger` ou `https://localhost:44363/swagger`

Usuário inicial:

- E-mail: `admin@stockmanager.local`
- Senha: `Admin123`

### Frontend

```powershell
cd frontend
npm install
npm run dev
```

App: `http://localhost:5173/login`

## Observação sobre autenticação

Autenticação com ASP.NET Identity + JWT Bearer para proteger o backend e o frontend.
