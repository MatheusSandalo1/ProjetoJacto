# Frontend Projeto Jacto

Frontend React com TypeScript para consumir a API de dados agrícolas do Projeto Jacto.

## Funcionalidades

- ✅ Consumir a API `/dados` da aplicação .NET
- ✅ Exibir dados em uma tabela responsiva
- ✅ Exibir gráfico de barras com quantidade por estado
- ✅ Interface moderna e responsiva
- ✅ Tratamento de erros e loading states

## Tecnologias Utilizadas

- **React 18** com TypeScript
- **Axios** para requisições HTTP
- **Recharts** para gráficos
- **CSS3** com design responsivo

## Como Executar

### Pré-requisitos

1. Node.js (versão 16 ou superior)
2. A API .NET rodando na porta 7000 (HTTPS)

### Instalação e Execução

1. Instalar dependências:
```bash
npm install
```

2. Iniciar o servidor de desenvolvimento:
```bash
npm start
```

3. Acessar no navegador: `http://localhost:3000`

### Executar a API .NET

Certifique-se de que a API .NET está rodando:

```bash
cd ../ProjetoJacto
dotnet run
```

A API estará disponível em `https://localhost:7000`

## Estrutura do Projeto

```
src/
├── components/
│   ├── DadosTable.tsx      # Componente da tabela
│   └── GraficoBarras.tsx   # Componente do gráfico
├── services/
│   └── api.ts              # Serviço para consumir a API
├── types/
│   └── DadosAgricolas.ts   # Tipos TypeScript
├── App.tsx                 # Componente principal
├── App.css                 # Estilos da aplicação
└── index.tsx               # Ponto de entrada
```

## Configuração da API

A API .NET foi configurada com CORS para permitir requisições do frontend React. A configuração permite:

- Origem: `http://localhost:3000`
- Métodos: Todos
- Headers: Todos

## Dados Exibidos

O frontend consome o endpoint `/dados` que retorna dados agrícolas com:

- **Estado**: Estado brasileiro (SP, PR, RS, etc.)
- **Produto**: Tipo de produto agrícola
- **Quantidade**: Quantidade produzida

### Visualizações

1. **Gráfico de Barras**: Mostra a quantidade total por estado
2. **Tabela**: Lista todos os dados com estado, produto e quantidade

## Desenvolvimento

Para fazer alterações:

1. Modifique os arquivos em `src/`
2. O servidor de desenvolvimento recarregará automaticamente
3. Para build de produção: `npm run build`