# Projeto Jacto - Dashboard Agrícola

## Visão Geral

Sistema de dashboard para visualização de dados agrícolas por estado e produto, desenvolvido com .NET 8 e React.

## Tecnologias

### Backend
- .NET 8
- Minimal APIs
- Swagger/OpenAPI

### Frontend
- React 19
- TypeScript
- Recharts
- Axios

## Estrutura do Projeto

```
ProjetoJacto/
├── ProjetoJacto/          # API .NET
│   ├── Application/       # Serviços e DTOs
│   ├── Domain/           # Entidades e Interfaces
│   ├── Infra/            # Repositórios e Dados
│   └── Presentation/     # Endpoints
└── FrontEndProjetoJacto/ # Frontend React
    ├── src/
    │   ├── components/   # Componentes React
    │   ├── services/     # Serviços de API
    │   └── types/        # Tipos TypeScript
```

## Como Executar

### 1. API Backend
```bash
cd ProjetoJacto
dotnet run
```
API disponível em: `http://localhost:5254`

### 2. Frontend
```bash
cd FrontEndProjetoJacto
npm install
npm start
```
Frontend disponível em: `http://localhost:3000`

## Funcionalidades

- Visualização de dados agrícolas por estado
- Gráfico de barras interativo
- Tabela de dados ordenada
- Design responsivo

## Desenvolvimento

Para desenvolvimento local, certifique-se de que ambas as aplicações estejam rodando simultaneamente.

## Licença

Projeto desenvolvido para fins acadêmicos.