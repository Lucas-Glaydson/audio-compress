# Audio API

API para processamento e gerenciamento de arquivos de áudio com integração ao Cloudinary e PostgreSQL.

## 📋 Descrição

O Audio API é uma aplicação .NET 10 que fornece funcionalidades para:
- Upload e gerenciamento de arquivos de áudio
- Processamento de metadados de áudio
- Armazenamento de informações em PostgreSQL
- Integração com Cloudinary para storage de arquivos
- API RESTful com documentação Swagger

## 🖠️ Tecnologias

### Backend
- **.NET 10**: Framework principal da aplicação
- **ASP.NET Core**: Framework web
- **C#**: Linguagem de programação
- **PostgreSQL 16**: Banco de dados
- **Entity Framework Core**: ORM para acesso ao banco de dados
- **Cloudinary**: Serviço de storage em nuvem

### Dependências do Projeto
- **CloudinaryDotNet** (v1.27.9): SDK oficial do Cloudinary
- **DotNetEnv** (v3.1.1): Gerenciamento de variáveis de ambiente
- **Microsoft.AspNetCore.OpenApi** (v10.0.1): Suporte a OpenAPI/Swagger
- **Microsoft.EntityFrameworkCore** (v10.0.1): Entity Framework Core
- **Microsoft.EntityFrameworkCore.Design** (v10.0.1): Ferramentas de design do EF
- **Npgsql.EntityFrameworkCore.PostgreSQL** (v10.0.8): Provider PostgreSQL para EF Core
- **Swashbuckle.AspNetCore.Swagger** (v10.1.0): Integração do Swagger
- **Swashbuckle.AspNetCore.SwaggerUI** (v10.1.0): UI do Swagger

### DevOps
- **Docker & Docker Compose**: Containerização e orquestração
- **Git/GitLab**: Versionamento de código

## 📁 Estrutura do Projeto

```
audio-api/
├── AudioProcessing/
│   ├── API/
│   │   ├── Config/              # Configurações (Cloudinary, Swagger, PostgreSQL)
│   │   ├── Controllers/         # Controllers das rotas HTTP
│   │   ├── Models/              # Modelos de request/response
│   │   ├── Routes/              # Rotas da aplicação
│   │   └── Services/            # Serviços de negócio
│   ├── Infrastructure/
│   │   └── Repository/          # Repositórios e acesso a dados
│   ├── Migrations/              # Migrações do Entity Framework
│   ├── Properties/              # Propriedades do projeto
│   ├── Program.cs               # Configuração e inicialização da aplicação
│   ├── AudioProcessing.csproj   # Arquivo de projeto
│   └── AudioProcessing.http     # Arquivo de testes HTTP
├── .env.example                 # Exemplo de variáveis de ambiente
├── Dockerfile                   # Configuração de Docker
├── compose.yml                  # Configuração de Docker Compose
├── .gitignore                   # Arquivos ignorados pelo Git
└── README.md                    # Este arquivo
```

### Descrição dos Diretórios

- **API/Config**: Contém as classes de configuração para Cloudinary, Swagger e PostgreSQL
- **API/Controllers**: Controllers que definem os endpoints da API
- **API/Models**: Modelos DTOs (Data Transfer Objects) para requisições e respostas
- **API/Routes**: Definição das rotas da aplicação
- **API/Services**: Lógica de negócio e serviços reutilizáveis
- **Infrastructure/Repository**: Padrão Repository para acesso aos dados
- **Migrations**: Arquivos de migração do banco de dados

## 🚀 Começando

### Pré-requisitos

- Docker e Docker Compose (recomendado)
- Ou: .NET 10 SDK e PostgreSQL 16 instalados localmente
- Conta no Cloudinary para obter credenciais
- Git

### Variáveis de Ambiente

Crie um arquivo `.env` na raiz do projeto (baseado em `.env.example`):

```env
# Cloudinary Configuration
CLOUDINARY_CLOUD_NAME=sua-cloud-name
CLOUDINARY_API_KEY=sua-api-key
CLOUDINARY_API_SECRET=seu-api-secret

# PostgreSQL Configuration
POSTGRES_PASSWORD=sua-senha-forte
POSTGRES_USER=seu-usuario
POSTGRES_DB=audio_db

# Database Connection String
DATABASE_URL=Host=localhost;Port=5432;Username=seu-usuario;Password=sua-senha-forte;Database=audio_db
```

## 🐳 Rodando com Docker

### Usando Docker Compose (Recomendado)

1. **Clone o repositório**:
   ```bash
   git clone <url-do-repositorio>
   cd audio-api
   ```

2. **Configure as variáveis de ambiente**:
   ```bash
   cp .env.example .env
   # Edite o arquivo .env com suas credenciais
   ```

3. **Inicie os serviços**:
   ```bash
   docker-compose up -d
   ```

   Isso irá:
   - Criar e iniciar o container PostgreSQL na porta 5432
   - Construir a imagem Docker da aplicação
   - Executar a aplicação na porta 8080

4. **Verifique o status**:
   ```bash
   docker-compose ps
   ```

5. **Acesse a API**:
   - Swagger UI: http://localhost:8080/swagger
   - API: http://localhost:8080

### Docker Compose Configuration

O arquivo `compose.yml` define:

```yaml
services:
  postgres:
    image: postgres:16
    container_name: audio-postgres
    restart: always
    environment:
      POSTGRES_USER: ${POSTGRES_USER}
      POSTGRES_PASSWORD: ${POSTGRES_PASSWORD}
      POSTGRES_DB: ${POSTGRES_DB}
    ports:
      - "5432:5432"
    volumes:
      - pgdata:/var/lib/postgresql/data

volumes:
  pgdata:
```

## 🏃 Rodando Localmente

Se preferir rodar sem Docker:

1. **Instale as dependências do .NET**:
   ```bash
   cd AudioProcessing
   dotnet restore
   ```

2. **Configure o PostgreSQL**:
   - Inicie o servidor PostgreSQL
   - Crie um banco de dados conforme definido em `.env`

3. **Execute as migrações**:
   ```bash
   dotnet ef database update
   ```

4. **Inicie a aplicação**:
   ```bash
   dotnet run
   ```

A API estará disponível em `http://localhost:8080`

## 🔄 Migrações de Banco de Dados

As migrações são gerenciadas pelo Entity Framework Core.

### Ver migrações pendentes:
```bash
cd AudioProcessing
dotnet ef migrations list
```

### Criar uma nova migração:
```bash
dotnet ef migrations add NomeDaMigracao
```

### Aplicar migrações:
```bash
dotnet ef database update
```

### Desfazer última migração:
```bash
dotnet ef migrations remove
```

O diretório `Migrations` contém todos os arquivos de histórico de mudanças do schema.

## 📚 Documentação da API

A documentação interativa está disponível via Swagger UI em:
```
http://localhost:8080/swagger
```

Endpoints principais:
- `GET /audio` - Listar áudios
- `POST /audio` - Criar/upload de áudio
- `GET /audio/{id}` - Obter detalhes de um áudio
- `PUT /audio/{id}` - Atualizar áudio
- `DELETE /audio/{id}` - Deletar áudio

## 🔌 Integração com Cloudinary

A aplicação utiliza Cloudinary para armazenar os arquivos de áudio na nuvem.

### Configuração

As credenciais do Cloudinary devem ser configuradas em `.env`:
- `CLOUDINARY_CLOUD_NAME`: Seu Cloud Name do Cloudinary
- `CLOUDINARY_API_KEY`: Sua API Key
- `CLOUDINARY_API_SECRET`: Seu API Secret

A configuração é feita em `API/Config/CloudinaryConfig.cs` durante o startup.

## 💾 Banco de Dados

### Conexão PostgreSQL

A aplicação se conecta ao PostgreSQL através da string de conexão definida em `DATABASE_URL`:

```
Host=localhost;Port=5432;Username=usuario;Password=senha;Database=audio_db
```

### Modelos do Banco

Os modelos estão definidos em `API/Models` e mapeados através do Entity Framework Core em `Infrastructure/Repository`.

## 📦 Dependências Principais

- **CloudinaryDotNet**: Integração com Cloudinary API
- **Npgsql.EntityFrameworkCore.PostgreSQL**: Driver PostgreSQL para EF Core
- **Microsoft.AspNetCore.OpenApi**: Suporte a OpenAPI 3.0
- **Swashbuckle**: Documentação e UI do Swagger
- **DotNetEnv**: Leitura de variáveis de ambiente do arquivo `.env`

## 🪨 Testando a API

Use arquivos `.http` ou ferramentas como Postman/Insomnia.

Exemplo com curl:
```bash
curl -X GET http://localhost:8080/audio \\
  -H "Content-Type: application/json"
```

## 🚡 Parando os Serviços

### Com Docker Compose:
```bash
docker-compose down
```

Para remover volumes de dados também:
```bash
docker-compose down -v
```

## 🐛 Troubleshooting

### Porta 5432 já em uso:
```bash
docker ps  # Identifique containers usando a porta
docker stop <container-id>
```

### Erro de conexão ao banco:
- Verifique se PostgreSQL está rodando
- Confira as credenciais em `.env`
- Verifique se o container está saudável: `docker-compose ps`

### Migrações não aplicadas:
```bash
cd AudioProcessing
dotnet ef database update
```

## 📋 Notas de Desenvolvimento

- Use `docker-compose logs -f` para ver logs em tempo real
- Dockerfile usa build multi-stage para otimizar o tamanho da imagem
- Program.cs configura Swagger, Cloudinary e PostgreSQL
- A aplicação roda na porta 8080 dentro do container

## 📄 Licença

[Adicione informações de licença conforme necessário]

## 👤 Autor

Lucas Glaydson da Silva - Jala University

---

**Última atualização**: Janeiro 2026