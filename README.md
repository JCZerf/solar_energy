# Solar Energy - Sistema de Gestão de Energia Solar

`Análise e desenvolvimento de sistemas`

`Projeto: Desenvolvimento de uma Aplicação Interativa`

`Eixo 2 - Segundo Semestre`

Este projeto tem como objetivo conectar usuários e empresas do setor de energia solar, facilitando o acesso a informações, serviços e orçamentos.
A aplicação busca resolver a dificuldade que muitas pessoas enfrentam ao procurar empresas confiáveis que atendam sua região, promovendo comparação de propostas, transparência e segurança no processo de contratação.

## Integrantes

- José Carlos Miranda Leite
- Juliano Barros Alvim
- Savio Araujo Feitosa
- Hellen Oliveira Ferreira
- Igor José de Oliveira Araújo
- Guilherme Lodron

## Orientador

- Neil Paiva Tizzo

## 🚀 Acesso à Aplicação

### 🌐 Ambiente de Produção

- **URL**: [https://solarenergydirect.site/](https://solarenergydirect.site/)
- **Status**: Online
- **Ambiente**: Homologação

### 👥 Usuários de Teste (Produção)

| Perfil            | Email                  | Senha     |
| ----------------- | ---------------------- | --------- |
| **Administrador** | admin@solarenergy.com  | Admin123! |
| **Cliente**       | teste@teste.com        | Solar2610 |
| **Empresa**       | testeempresa@teste.com | Solar2610 |

## 🐳 Ambiente Híbrido para Desenvolvimento

Para facilitar o desenvolvimento, usamos SQL Server no Docker e aplicação rodando localmente:

### Início Rápido

1. **Clone o repositório**

```bash
git clone <url-do-repositorio>
cd pmv-ads-2025-2-e2-proj-int-t8-grupo-1-solar-energy
```

2. **Inicie apenas o SQL Server**

```bash
# Windows - SQL Server no Docker
.\start-dev.bat

# Aplicação local
cd src\SolarEnergy
dotnet run
```

3. **Acesse a aplicação**
   - **Aplicação**: http://localhost:5000 ou https://localhost:5001
   - **SQL Server**: localhost:1433 (SA/SolarEnergy123!)

### 👥 Usuários de Teste (Docker)

| Perfil            | Email                         | Senha       |
| ----------------- | ----------------------------- | ----------- |
| **Administrador** | admin@solarenergy.local       | Admin123!   |
| **Empresas**      | solarpro@empresa.local        | Solar123!   |
|                   | ecosolar@empresa.local        | Solar123!   |
|                   | sunpower@empresa.local        | Solar123!   |
| **Clientes**      | joao.silva@cliente.local      | Cliente123! |
|                   | maria.santos@cliente.local    | Cliente123! |
|                   | carlos.oliveira@cliente.local | Cliente123! |

### 🎯 Usuários para Demonstração Acadêmica

| Perfil           | Email                              | Senha    | Descrição                                            |
| ---------------- | ---------------------------------- | -------- | ---------------------------------------------------- |
| **Cliente Demo** | pedro.silva@padariasilveira.com.br | Demo123! | Pedro Silva - Dono da Padaria Silveira (800 kWh/mês) |
| **Empresa Demo** | contato@ecosolarenergia.com.br     | Demo123! | EcoSolar Energia - 50 leads disponíveis              |

**Cenário Preparado**: Pedro já solicitou um orçamento para sua padaria. A EcoSolar pode responder, consumir leads e iniciar o chat. Ideal para demonstrar o fluxo completo da aplicação.

**Documentação completa do Docker**: [DOCKER-SETUP.md](DOCKER-SETUP.md)  
**Scripts de dados**: [database/seed-scripts/](database/seed-scripts/) - Scripts para popular e corrigir dados do banco

## Desenvolvimento Local (sem Docker)

### Pré-requisitos

- .NET 8 SDK
- SQL Server (LocalDB ou Express)
- Visual Studio 2022 ou VS Code

### Configuração

1. Clone o repositório
2. Configure a connection string em `appsettings.json`
3. Execute as migrations:

```bash
cd src/SolarEnergy
dotnet ef database update
```

4. Execute a aplicação:

```bash
dotnet run
```

## Tecnologias Utilizadas

### Backend

- **Framework**: .NET 8 / ASP.NET Core MVC
- **Banco de Dados**: SQL Server / Entity Framework Core
- **Autenticação**: ASP.NET Identity
- **ORM**: Entity Framework Core (Code First)

### Frontend

- **HTML5/CSS3/JavaScript ES6+**
- **Bootstrap 5.3** (Framework CSS)
- **jQuery** (Interatividade)
- **Chart.js** (Gráficos e relatórios)

### Infraestrutura

- **Docker** e **Docker Compose**
- **SQL Server 2022** (Container)
- **Redis** (Cache e sessões)

## Principais Funcionalidades

### Implementadas (20/20 requisitos)

| Módulo           | Funcionalidades                             |
| ---------------- | ------------------------------------------- |
| **Autenticação** | Login/logout, registro, perfis de usuário   |
| **Simulação**    | Calculadora solar, estimativas de economia  |
| **Orçamentos**   | Criação, edição, aprovação de orçamentos    |
| **Chat**         | Sistema de mensagens entre usuários         |
| **Relatórios**   | Dashboards, exportação, métricas            |
| **Admin**        | Gestão de usuários, empresas, configurações |
| **Leads**        | Captura CPL, gestão de campanhas            |
| **Propostas**    | Workflow de aprovação empresarial           |

## Status do Projeto

- **Requisitos Funcionais**: 20/20 (100%)
- **Requisitos Não-Funcionais**: 10/10 (100%)
- **Casos de Uso**: Implementados
- **Testes**: Ambiente configurado
- **Documentação**: Atualizada
- **Ambiente Docker**: Configurado

# Documentação

<ol>
<li><a href="docs/01-Documentação de Contexto.md"> Documentação de Contexto</a></li>
<li><a href="docs/02-Especificação do Projeto.md"> Especificação do Projeto</a></li>
<li><a href="docs/03-Metodologia.md"> Metodologia</a></li>
<li><a href="docs/04-Projeto de Interface.md"> Projeto de Interface</a></li>
<li><a href="docs/05-Arquitetura da Solução.md"> Arquitetura da Solução</a></li>
<li><a href="docs/06-Template Padrão da Aplicação.md"> Template Padrão da Aplicação</a></li>
<li><a href="docs/07-Programação de Funcionalidades.md"> Programação de Funcionalidades</a></li>
<li><a href="docs/08-Plano de Testes de Software.md"> Plano de Testes de Software</a></li>
<li><a href="docs/09-Registro de Testes de Software.md"> Registro de Testes de Software</a></li>
<li><a href="docs/10-Plano de Testes de Usabilidade.md"> Plano de Testes de Usabilidade</a></li>
<li><a href="docs/11-Registro de Testes de Usabilidade.md"> Registro de Testes de Usabilidade</a></li>
<li><a href="docs/12-Apresentação do Projeto.md"> Apresentação do Projeto</a></li>
<li><a href="docs/13-Referências.md"> Referências</a></li>
</ol>

# Código

<li><a href="src/README.md"> Código Fonte</a></li>

# Apresentação

<li><a href="docs/12-Apresentação do Projeto.md"> Apresentação do Projeto</a></li>

## Suporte e Desenvolvimento

- **Documentação Docker**: [DOCKER-SETUP.md](DOCKER-SETUP.md)
- **Issues**: Use as Issues do GitHub para reportar bugs
- **Desenvolvimento**: Ambiente Docker facilita onboarding da equipe

---

**Solar Energy** - Conectando o futuro sustentável ☀️🔋
