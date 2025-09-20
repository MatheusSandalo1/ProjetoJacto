# 🚀 Instruções para Executar o Projeto Completo

## 📋 Pré-requisitos

- Node.js (versão 16 ou superior)
- .NET 8 SDK
- Visual Studio Code ou IDE de sua preferência

## 🔧 Passo a Passo

### 1. Executar a API .NET

Abra um terminal na pasta raiz do projeto e execute:

```bash
cd ProjetoJacto
dotnet run
```

A API estará disponível em:
- **HTTP**: `http://localhost:5254`
- **HTTPS**: `https://localhost:7113`
- **Swagger UI**: `http://localhost:5254/swagger`

### 2. Executar o Frontend React

Abra um **novo terminal** na pasta do frontend e execute:

```bash
cd FrontEndProjetoJacto
npm start
```

O frontend estará disponível em:
- **URL**: `http://localhost:3000`

## 🎯 Funcionalidades Disponíveis

### ✅ Tabela de Dados
- Exibe todos os dados agrícolas
- Colunas: Estado, Produto, Quantidade
- Design responsivo e moderno

### ✅ Gráfico de Barras
- Visualização da quantidade por estado
- Interativo com tooltips
- Cores e animações atrativas

### ✅ Tratamento de Erros
- Loading state durante carregamento
- Mensagens de erro amigáveis
- Botão para tentar novamente

## 🔍 Testando a API

Você pode testar a API diretamente:

```bash
curl http://localhost:5254/dados
```

Ou acesse o Swagger UI em `http://localhost:5254/swagger`

## 🛠️ Desenvolvimento

### Estrutura do Frontend
```
FrontEndProjetoJacto/
├── src/
│   ├── components/          # Componentes React
│   │   ├── DadosTable.tsx   # Tabela de dados
│   │   └── GraficoBarras.tsx # Gráfico de barras
│   ├── services/            # Serviços de API
│   │   └── api.ts          # Cliente HTTP
│   ├── types/              # Tipos TypeScript
│   │   └── DadosAgricolas.ts
│   ├── App.tsx             # Componente principal
│   └── App.css             # Estilos
```

### Comandos Úteis

```bash
# Instalar dependências
npm install

# Executar em modo desenvolvimento
npm start

# Build para produção
npm run build

# Executar testes
npm test
```

## 🎨 Características do Design

- **Gradiente moderno** no fundo
- **Cards com sombra** para seções
- **Hover effects** interativos
- **Design responsivo** para mobile
- **Tipografia** clara e legível
- **Cores** harmoniosas e profissionais

## 🔧 Configurações Técnicas

### CORS
A API está configurada para aceitar requisições do frontend React (localhost:3000).

### Mapeamento de Dados
O frontend mapeia automaticamente os dados da API (PascalCase) para o formato JavaScript (camelCase).

### TypeScript
Tipagem completa para melhor desenvolvimento e manutenção.

## 🚨 Solução de Problemas

### Erro de CORS
Se houver erro de CORS, verifique se a API está rodando na porta 5254 (HTTP) ou 7113 (HTTPS). A API está configurada para aceitar requisições de qualquer origem durante o desenvolvimento.

### Erro de Conexão
Verifique se a API está rodando e acessível em `http://localhost:5254/dados` ou `https://localhost:7113/dados`.

### Porta em Uso
Se a porta 3000 estiver em uso, o React perguntará se deseja usar outra porta.

## 📊 Dados de Exemplo

A API retorna dados mock com:
- **Estados**: SP, PR, RS, MT, GO, MG, BA
- **Produtos**: Soja, Milho, Café, Açúcar, Trigo, Arroz, Algodão, etc.
- **Quantidades**: Varia de 750 a 3000

## 🎉 Pronto!

Agora você tem um sistema completo funcionando:
- ✅ API .NET com dados agrícolas
- ✅ Frontend React com visualizações
- ✅ Tabela e gráfico interativos
- ✅ Design moderno e responsivo
