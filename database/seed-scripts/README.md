# Scripts de Populaçãode Dados

Esta pasta contém scripts SQL para popular e corrigir dados no banco de dados durante o desenvolvimento.

## 📁 Scripts Organizados

### 🔧 Scripts de Correção

| Script                   | Descrição                                  | Uso                                                             |
| ------------------------ | ------------------------------------------ | --------------------------------------------------------------- |
| `fix_leads_data.sql`     | Corrige inconsistências nos dados de leads | Execução única - corrige saldos negativos e sincroniza consumos |
| `fix_negative_leads.sql` | Resolve saldos negativos de leads          | Execução sob demanda quando houver saldos negativos             |

### 💬 Scripts de Chat

| Script                     | Descrição                              | Uso                                                      |
| -------------------------- | -------------------------------------- | -------------------------------------------------------- |
| `create_logical_chats.sql` | Cria conversas lógicas estruturadas    | Substitui mensagens aleatórias por conversas realísticas |
| `add_chat_messages.sql`    | Adiciona mensagens de chat específicas | Script auxiliar para mensagens pontuais                  |

### ⭐ Scripts de Avaliações

| Script               | Descrição                                   | Uso                                         |
| -------------------- | ------------------------------------------- | ------------------------------------------- |
| `create_reviews.sql` | Popula avaliações realísticas para empresas | Cria avaliações com comentários contextuais |

### 👥 Scripts de Usuários

| Script                  | Descrição                                   | Uso                                    |
| ----------------------- | ------------------------------------------- | -------------------------------------- |
| `create_demo_users.sql` | Cria usuários específicos para demonstração | Para apresentações acadêmicas e testes |

## 🚀 Como Usar

### Executar Scripts no Docker

```bash
# Copiar script para o container
docker cp database/seed-scripts/[NOME_DO_SCRIPT].sql solarenergy-sqlserver:/tmp/

# Executar script
docker exec -it solarenergy-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "SolarEnergy123!" -d SolarEnergyDb -C -i /tmp/[NOME_DO_SCRIPT].sql
```

### Ordem Recomendada de Execução

Para um banco novo ou com problemas:

1. **create_demo_users.sql** - Criar usuários de demonstração
2. **fix_leads_data.sql** - Corrigir dados de leads
3. **create_logical_chats.sql** - Criar conversas realísticas
4. **create_reviews.sql** - Popular avaliações
5. **fix_negative_leads.sql** - Se necessário, corrigir saldos negativos

## ⚠️ Importante

- **Backup**: Sempre faça backup antes de executar scripts de correção
- **Ambiente**: Estes scripts foram desenvolvidos para desenvolvimento/teste
- **Senhas**: Scripts usam senhas padrão para demonstração
- **Dados**: Todos os dados são fictícios para fins educacionais

## 📊 Status dos Dados

Após executar todos os scripts, o sistema terá:

- ✅ **18 quotes** com dados consistentes
- ✅ **17 conversas** de chat lógicas (5 temas)
- ✅ **16 avaliações** realísticas distribuídas
- ✅ **Saldos de leads** positivos e consistentes
- ✅ **Usuários demo** prontos para apresentação

## 🏗️ Integração com DbSeeder

Os scripts aqui servem para corrigir dados existentes. O `DbSeeder.cs` foi atualizado para criar dados consistentes automaticamente em futuras regenerações do banco.
