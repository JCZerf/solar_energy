# Ambiente de Desenvolvimento Dockerizado

Este ambiente Docker facilita o desenvolvimento e testes do projeto Solar Energy, fornecendo todos os serviços necessários (SQL Server, Redis) e dados de seed para desenvolvimento.

## 📋 Pré-requisitos

- [Docker Desktop](https://www.docker.com/products/docker-desktop/) instalado
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (para desenvolvimento local)
- Pelo menos 4GB de RAM disponível
- 10GB de espaço em disco

## 🚀 Quick Start

### 1. Iniciar o Ambiente

```bash
# Clone o repositório (se ainda não fez)
git clone https://github.com/ICEI-PUC-Minas-PMV-ADS/pmv-ads-2025-2-e2-proj-int-t8-grupo-1-solar-energy.git
cd pmv-ads-2025-2-e2-proj-int-t8-grupo-1-solar-energy

# Inicie todos os serviços
docker-compose up -d

# Aguarde os serviços ficarem prontos (30-60 segundos)
docker-compose logs -f sqlserver
```

### 2. Popular o Banco com Dados de Seed

```bash
# Execute o script de seed
docker-compose exec solarenergy-app dotnet run --seed-data

# Ou execute manualmente se preferir:
cd src/SolarEnergy
dotnet ef database update
dotnet run --args="seed"
```

### 3. Acessar a Aplicação

- **Aplicação Web**: http://localhost:8080
- **SQL Server**: `localhost:1433` (SA/SolarEnergy123!)
- **Redis**: `localhost:6379`

## 📊 Dados de Seed Inclusos

### 👥 Usuários de Teste

| Tipo          | Email                         | Senha       | Descrição                       |
| ------------- | ----------------------------- | ----------- | ------------------------------- |
| **Admin**     | admin@solarenergy.local       | Admin123!   | Administrador do sistema        |
| **Empresa 1** | solarpro@empresa.local        | Solar123!   | SolarPro Ltda - São Paulo       |
| **Empresa 2** | suntech@empresa.local         | Solar123!   | SunTech Energy - Rio de Janeiro |
| **Empresa 3** | greenenergy@empresa.local     | Solar123!   | Green Energy - Belo Horizonte   |
| **Cliente 1** | joao.silva@cliente.local      | Cliente123! | João Silva - Consumidor         |
| **Cliente 2** | maria.santos@cliente.local    | Cliente123! | Maria Santos - Consumidor       |
| **Cliente 3** | carlos.oliveira@cliente.local | Cliente123! | Carlos Oliveira - Consumidor    |

### 🏢 Empresas com Dados Completos

- **3 empresas** diferentes estados (SP, RJ, MG)
- **Avaliações** e comentários realistas
- **Parâmetros configurados** para simulações
- **Histórico de leads** e conversões

### 💰 Sistema CPL Configurado

- **Planos de leads** ativos para cada empresa
- **Saldo de créditos** para testes
- **Histórico de compras** de leads
- **Leads desbloqueados** e bloqueados

### 📋 Orçamentos e Propostas

- **15+ orçamentos** em diferentes status
- **Propostas detalhadas** com valores realistas
- **Chat messages** entre empresas e clientes
- **Histórico completo** de interações

### 📊 Dados para Relatórios

- **Dados mensais** dos últimos 6 meses
- **Métricas de conversão** realistas
- **Gráficos** com dados variados
- **Exportações** testáveis

## 🛠️ Comandos Úteis

### Docker Compose

```bash
# Iniciar todos os serviços
docker-compose up -d

# Parar todos os serviços
docker-compose down

# Rebuild da aplicação
docker-compose build solarenergy-app
docker-compose up -d solarenergy-app

# Ver logs
docker-compose logs -f solarenergy-app
docker-compose logs sqlserver

# Resetar banco de dados (CUIDADO: remove todos os dados)
docker-compose down -v
docker-compose up -d
```

### Banco de Dados

```bash
# Conectar ao SQL Server via Docker
docker-compose exec sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U SA -P 'SolarEnergy123!'

# Backup do banco
docker-compose exec sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U SA -P 'SolarEnergy123!' -Q "BACKUP DATABASE SolarEnergyDB TO DISK = '/var/backups/SolarEnergyDB.bak'"

# Restore do banco
docker-compose exec sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U SA -P 'SolarEnergy123!' -Q "RESTORE DATABASE SolarEnergyDB FROM DISK = '/var/backups/SolarEnergyDB.bak'"
```

### Development

```bash
# Executar migrations
cd src/SolarEnergy
dotnet ef database update

# Criar nova migration
dotnet ef migrations add NomeDaMigration

# Re-seed dados (limpa e recria)
dotnet run --args="reseed"

# Apenas adicionar dados de seed
dotnet run --args="seed"
```

## 🔧 Configuração Personalizada

### Modificar Connection String

Edite o arquivo `docker-compose.yml` na seção `environment` da aplicação:

```yaml
environment:
  - ConnectionStrings__DefaultConnection=Server=sqlserver,1433;Database=SeuBanco;User Id=SA;Password=SuaSenha!;TrustServerCertificate=true
```

### Modificar Dados de Seed

Os dados de seed estão em `src/SolarEnergy/Data/DbSeeder.cs`. Para modificar:

1. Edite o arquivo `DbSeeder.cs`
2. Rebuild a aplicação: `docker-compose build solarenergy-app`
3. Restart: `docker-compose restart solarenergy-app`
4. Execute o seed: `docker-compose exec solarenergy-app dotnet run --args="reseed"`

### Adicionar Novos Serviços

Para adicionar novos serviços (ex: Elasticsearch, MinIO), edite o `docker-compose.yml`:

```yaml
services:
  # ... serviços existentes

  elasticsearch:
    image: docker.elastic.co/elasticsearch/elasticsearch:8.8.0
    container_name: solarenergy-elasticsearch
    environment:
      - discovery.type=single-node
      - xpack.security.enabled=false
    ports:
      - "9200:9200"
    networks:
      - solarenergy-network
```

## 🐛 Troubleshooting

### SQL Server não inicia

```bash
# Verificar logs
docker-compose logs sqlserver

# Limpar volumes e reiniciar
docker-compose down -v
docker volume prune
docker-compose up -d sqlserver
```

### Aplicação não conecta ao banco

```bash
# Verificar se o SQL Server está rodando
docker-compose ps

# Testar conexão manualmente
docker-compose exec sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U SA -P 'SolarEnergy123!' -Q "SELECT 1"
```

### Porta já está em uso

```bash
# Verificar quais portas estão em uso
netstat -an | findstr :1433
netstat -an | findstr :8080

# Modificar portas no docker-compose.yml se necessário
```

### Resetar ambiente completamente

```bash
# CUIDADO: Remove TODOS os dados
docker-compose down -v
docker system prune -a
docker volume prune
docker-compose up -d
```

## 📝 Estrutura de Arquivos

```
/
├── docker-compose.yml              # Configuração principal dos serviços
├── database/
│   ├── init-scripts/              # Scripts de inicialização do banco
│   └── backups/                   # Backups do banco
├── src/
│   ├── SolarEnergy/
│   │   ├── Data/DbSeeder.cs       # Dados de seed
│   │   ├── appsettings.Docker.json # Config para Docker
│   │   └── Dockerfile             # Build da aplicação
│   └── ...
└── docs/
    └── DOCKER-SETUP.md           # Esta documentação
```

## 🚀 Deploy em Produção

Este ambiente Docker também pode ser adaptado para produção:

1. **Remover dados de seed** do startup
2. **Configurar variáveis de ambiente** seguras
3. **Usar volumes externos** para persistência
4. **Adicionar proxy reverso** (nginx)
5. **Configurar SSL/TLS** adequado

### Exemplo para Produção

```yaml
# docker-compose.prod.yml
version: "3.8"
services:
  solarenergy-app:
    build: ./src
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ConnectionStrings__DefaultConnection=${DATABASE_CONNECTION}
    # Remover volumes de desenvolvimento
    # Adicionar healthchecks
    # Configurar limits de recursos
```

## 📞 Suporte

Para problemas com o ambiente Docker:

1. Verifique os logs: `docker-compose logs`
2. Consulte esta documentação
3. Abra uma issue no repositório
4. Contate a equipe de desenvolvimento

---

**Nota**: Este ambiente é otimizado para desenvolvimento. Para produção, considere usar orquestradores como Kubernetes ou Docker Swarm com configurações específicas de segurança e performance.
