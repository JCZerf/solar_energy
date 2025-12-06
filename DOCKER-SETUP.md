# 🐳 Ambiente Híbrido para Desenvolvimento Solar Energy

Este documento descreve como usar o ambiente híbrido: **SQL Server no Docker** + **Aplicação local**.

## 📋 Pré-requisitos

1. **Docker Desktop** instalado e rodando no Windows
2. **.NET 9 SDK** para executar a aplicação localmente
3. **Git** para versionamento

## 🚀 Início Rápido

### 1. Clone o repositório (se ainda não clonou)

```bash
git clone <url-do-repositorio>
cd pmv-ads-2025-2-e2-proj-int-t8-grupo-1-solar-energy
```

### 2. Inicie o SQL Server no Docker

```bash
# Windows (PowerShell)
.\start-dev.bat

# Linux/Mac (Terminal)
./start-dev.sh
```

O script irá:

- Construir e iniciar o container do SQL Server 2022
- Aguardar o banco estar saudável
- Aplicar as migrações automaticamente

### 3. Execute a aplicação localmente

```bash
cd src/SolarEnergy
dotnet run
```

A aplicação estará disponível em: **http://localhost:5226**

## 🧪 Verificação do Ambiente

### 1. Verificar se o SQL Server está funcionando

```bash
docker ps
```

Você deve ver um container com o nome `solar-energy-sql-server`.

### 2. Testar conexão com o banco

```bash
# Conectar ao SQL Server
docker exec -it solar-energy-sql-server /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "SolarEnergy2025!" -C

# Listar bancos
SELECT name FROM sys.databases;
GO

# Sair
exit
```

### 3. Verificar logs do container

```bash
docker logs solar-energy-sql-server
```

## 📊 Dados de Teste

O ambiente carrega automaticamente dados de exemplo incluindo:

- **Usuários administradores e clientes**
- **Empresas de energia solar com parâmetros**
- **Avaliações e reviews**
- **Simulações e propostas**
- **Leads e cotações**

### Acesso de Administrador

- **Email:** admin@solarenergy.com
- **Senha:** Admin123!

## 🏗️ Estrutura do Ambiente

### SQL Server Container

- **Imagem:** mcr.microsoft.com/mssql/server:2022-latest
- **Porta:** 1433
- **Banco:** SolarEnergyDb
- **Usuário:** sa
- **Senha:** SolarEnergy2025!

### Aplicação Local

- **Framework:** .NET 9 / ASP.NET Core MVC
- **Porta:** 5226
- **ORM:** Entity Framework Core
- **Autenticação:** ASP.NET Identity

## 🛠️ Comandos Úteis

### Docker

```bash
# Parar todos os containers
docker-compose down

# Reiniciar apenas o SQL Server
docker restart solar-energy-sql-server

# Ver logs em tempo real
docker logs -f solar-energy-sql-server

# Limpar volumes (CUIDADO: perde dados)
docker-compose down -v
```

### Aplicação

```bash
# Executar em modo de desenvolvimento com hot reload
dotnet watch run

# Aplicar novas migrações
dotnet ef database update

# Criar nova migração
dotnet ef migrations add <NomeDaMigração>
```

## 🐛 Solução de Problemas

### SQL Server não inicia

1. Verificar se Docker Desktop está rodando
2. Verificar se a porta 1433 não está em uso
3. Verificar logs: `docker logs solar-energy-sql-server`

### Erro de conexão

1. Aguardar o SQL Server ficar saudável
2. Verificar string de conexão em `appsettings.json`
3. Testar conexão manual com sqlcmd

### Migrações falhando

1. Verificar se todas as 26 migrações estão presentes
2. Verificar ordem das migrações
3. Resetar banco: `docker-compose down -v` e reiniciar

### Aplicação não inicia

1. Verificar se .NET 9 está instalado
2. Verificar se o SQL Server está rodando
3. Verificar se a porta 5226 está livre

## 🔄 Workflow de Desenvolvimento

1. **Iniciar ambiente:** `.\start-dev.bat`
2. **Desenvolver:** Editar código na pasta `src/SolarEnergy`
3. **Testar:** Acessar http://localhost:5226
4. **Migrations:** `dotnet ef migrations add` + `dotnet ef database update`
5. **Parar ambiente:** `docker-compose down`

## 📁 Estrutura de Arquivos

```
├── docker-compose.yml          # Configuração do SQL Server
├── start-dev.bat              # Script Windows para iniciar
├── start-dev.sh               # Script Linux/Mac para iniciar
├── src/
│   └── SolarEnergy/
│       ├── appsettings.json    # Configuração da aplicação
│       ├── Program.cs          # Configuração da aplicação
│       └── ...                 # Código da aplicação
└── database/
    └── init-scripts/           # Scripts de inicialização do banco
```

## 🎯 Vantagens da Arquitetura Híbrida

- **Simplicidade:** Apenas SQL Server no Docker
- **Performance:** Aplicação roda nativa no Windows
- **Debug:** Hot reload e debug nativo do .NET
- **Flexibilidade:** Fácil de desenvolver e testar
- **Portabilidade:** SQL Server isolado e consistente

## 📞 Suporte

Em caso de problemas:

1. **Verifique os logs**: `docker logs solar-energy-sql-server`
2. **Reset completo**: `docker-compose down -v` e `.\start-dev.bat`
3. **Verifique .NET 9**: `dotnet --version`

---

_Este ambiente híbrido foi criado para simplificar o desenvolvimento, mantendo apenas o essencial no Docker._
