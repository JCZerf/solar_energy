# 🐳 Ambiente Docker para Desenvolvimento Solar Energy

Este documento descreve como configurar e usar o ambiente Docker para desenvolvimento do projeto Solar Energy.

## 📋 Pré-requisitos

1. **Docker Desktop** instalado e rodando no Windows
2. **.NET 9 SDK** (opcional, apenas se quiser desenvolver fora do container)
3. **Git** para versionamento

## 🚀 Início Rápido

### 1. Clone o repositório (se ainda não clonou)

```bash
git clone <url-do-repositorio>
cd pmv-ads-2025-2-e2-proj-int-t8-grupo-1-solar-energy
```

### 2. Execute o script de inicialização

```bash
# No Windows (via Prompt de Comando ou PowerShell)
.\start-dev.bat
```

### 3. Acesse a aplicação

- **Aplicação**: http://localhost:8080
- **SQL Server**: localhost:1433 (SA/SolarEnergy123!)
- **Redis**: localhost:6379

## 🏗️ Arquitetura do Ambiente

O ambiente Docker é composto por:

### 📦 Containers

| Container         | Serviço         | Porta | Descrição                  |
| ----------------- | --------------- | ----- | -------------------------- |
| `sqlserver`       | SQL Server 2022 | 1433  | Banco de dados principal   |
| `solarenergy-app` | .NET 9 App      | 8080  | Aplicação web Solar Energy |
| `redis`           | Redis           | 6379  | Cache e sessões            |

### 💾 Volumes Persistentes

- `sqlserver_data`: Dados do SQL Server
- `redis_data`: Dados do Redis

### 🌐 Rede

- Rede interna `solarenergy-network` para comunicação entre containers

## 👥 Usuários de Teste

O ambiente inclui dados de teste pré-populados:

### Administradores

- **Email**: admin@solarenergy.local
- **Senha**: Admin123!
- **Perfil**: Administrador do sistema

### Empresas

- **SolarPro**: solarpro@empresa.local / Solar123!
- **EcoSolar**: ecosolar@empresa.local / Solar123!
- **SunPower**: sunpower@empresa.local / Solar123!

### Clientes

- **João Silva**: joao.silva@cliente.local / Cliente123!
- **Maria Santos**: maria.santos@cliente.local / Cliente123!
- **Carlos Oliveira**: carlos.oliveira@cliente.local / Cliente123!
- **Ana Costa**: ana.costa@cliente.local / Cliente123!

## 📊 Dados de Teste Inclusos

O ambiente vem com uma base de dados rica para testes:

- ✅ **7 usuários** (1 admin, 3 empresas, 3 clientes)
- ✅ **15+ orçamentos e propostas** com status variados
- ✅ **Mensagens de chat** entre usuários
- ✅ **Avaliações de empresas** com notas de 3-5 estrelas
- ✅ **Leads CPL** simulando campanhas de marketing
- ✅ **Simulações de energia** completas
- ✅ **Configurações de empresa** realistas

## 🛠️ Scripts Disponíveis

### `start-dev.bat`

Inicia todo o ambiente de desenvolvimento:

- Para containers existentes
- Faz build da aplicação
- Inicia todos os serviços
- Aguarda SQL Server ficar pronto
- Executa migrations e seed de dados

```bash
# Início normal
.\start-dev.bat

# Início com limpeza completa dos volumes
.\start-dev.bat --clean
```

### `reset-dev.bat`

Reset completo do ambiente:

- Para todos os containers
- Remove volumes e dados
- Remove imagens locais
- Limpa cache do Docker

```bash
.\reset-dev.bat
```

## 🔧 Comandos Úteis

### Docker Compose Básico

```bash
# Iniciar serviços
docker-compose up -d

# Parar serviços
docker-compose down

# Ver logs
docker-compose logs -f

# Ver logs de um serviço específico
docker-compose logs -f solarenergy-app

# Rebuild da aplicação
docker-compose build solarenergy-app

# Executar comando na aplicação
docker-compose exec solarenergy-app dotnet --version
```

### Banco de Dados

```bash
# Conectar ao SQL Server via container
docker-compose exec sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U SA -P "SolarEnergy123!" -C

# Executar migrations
docker-compose exec solarenergy-app dotnet ef database update

# Executar seed de dados
docker-compose exec solarenergy-app dotnet run --args="seed"
```

### Debug e Desenvolvimento

```bash
# Entrar no container da aplicação
docker-compose exec solarenergy-app bash

# Ver variáveis de ambiente
docker-compose exec solarenergy-app env

# Reiniciar apenas a aplicação
docker-compose restart solarenergy-app
```

## 🔍 Troubleshooting

### SQL Server não inicia

```bash
# Verificar logs do SQL Server
docker-compose logs sqlserver

# Remover volumes e recriar
docker-compose down -v
.\start-dev.bat
```

### Aplicação não conecta no banco

```bash
# Verificar se SQL Server está pronto
docker-compose exec sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U SA -P "SolarEnergy123!" -Q "SELECT 1" -C

# Executar migrations manualmente
docker-compose exec solarenergy-app dotnet ef database update
```

### Erro de build da aplicação

```bash
# Rebuild forçando sem cache
docker-compose build --no-cache solarenergy-app

# Ver logs detalhados do build
docker-compose build solarenergy-app --progress=plain
```

### Porta já está em uso

```bash
# Verificar o que está usando a porta
netstat -ano | findstr :8080

# Parar processo específico
taskkill /PID <PID> /F

# Ou alterar porta no docker-compose.yml
```

## 📁 Estrutura de Arquivos Docker

```
📁 projeto/
├── 🐳 docker-compose.yml          # Orquestração dos serviços
├── 🐳 Dockerfile                  # Imagem da aplicação .NET
├── 🔧 start-dev.bat              # Script de inicialização Windows
├── 🔧 reset-dev.bat              # Script de reset completo
├── 📋 DOCKER-SETUP.md            # Esta documentação
└── 📁 src/
    └── 📁 SolarEnergy/
        └── 📁 Services/
            └── 🌱 DbSeeder.cs    # Seed de dados
```

## 🔐 Configurações de Segurança

### Passwords Padrão (apenas desenvolvimento!)

- **SQL Server SA**: SolarEnergy123!
- **Admin do Sistema**: Admin123!
- **Usuários de Teste**: Solar123! ou Cliente123!

> ⚠️ **IMPORTANTE**: Estas senhas são apenas para desenvolvimento local.
> Nunca use essas credenciais em produção!

### Connection Strings

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=sqlserver,1433;Database=SolarEnergyDB;User=SA;Password=SolarEnergy123!;TrustServerCertificate=True;"
  }
}
```

## 🎯 Próximos Passos

1. **Execute o ambiente**: `.\start-dev.bat`
2. **Acesse a aplicação**: http://localhost:8080
3. **Faça login** com um dos usuários de teste
4. **Explore as funcionalidades** com dados realistas
5. **Desenvolva novas features** com ambiente consistente

## 📞 Suporte

Em caso de problemas:

1. **Verifique os logs**: `docker-compose logs -f`
2. **Consulte o troubleshooting** nesta documentação
3. **Reset completo**: `.\reset-dev.bat` e `.\start-dev.bat`
4. **Documente issues** encontradas para melhorar o ambiente

---

_Este ambiente Docker foi criado para facilitar o desenvolvimento e testes do projeto Solar Energy, proporcionando um setup consistente e rápido para toda a equipe._
