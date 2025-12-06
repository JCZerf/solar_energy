# Solar Energy - Sistema de Gestão de Energia Solar

`Análise e desenvolvimento de sistemas`

`Projeto: Desenvolvimento de uma Aplicação Interativa`

`Eixo 2 - Segundo Semestre`

Este projeto tem como objetivo conectar usuários e empresas do setor de energia solar, facilitando o acesso a informações, serviços e orçamentos.
A aplicação busca resolver a dificuldade que muitas pessoas enfrentam ao procurar empresas confiáveis que atendam sua região, promovendo comparação de propostas, transparência e segurança no processo de contratação.

## 📋 Integrantes

* José Carlos Miranda Leite
* Juliano Barros Alvim
* Savio Araujo Feitosa
* Hellen Oliveira Ferreira
* Igor José de Oliveira Araújo
* Guilherme Lodron

## 👨‍🏫 Orientador

* Neil Paiva Tizzo

## 🚀 Acesso à Aplicação

### 🌐 Ambiente de Produção
* **URL**: [https://solarenergydirect.site/](https://solarenergydirect.site/)
* **Status**: Online
* **Ambiente**: Homologação

### 👥 Usuários de Teste (Produção)

| Perfil | Email | Senha |
|--------|-------|-------|
| **Administrador** | admin@solarenergy.com | Admin123! |
| **Cliente** | teste@teste.com | Solar2610 |
| **Empresa** | testeempresa@teste.com | Solar2610 |

## 🐳 Ambiente Docker para Desenvolvimento

Para facilitar o desenvolvimento e testes, criamos um ambiente Docker completo com dados de teste:

### 🚀 Início Rápido com Docker

1. **Clone o repositório**
```bash
git clone <url-do-repositorio>
cd pmv-ads-2025-2-e2-proj-int-t8-grupo-1-solar-energy
```

2. **Execute o ambiente Docker**
```bash
# Windows
.\start-dev.bat
```

3. **Acesse a aplicação local**
   - **Aplicação**: http://localhost:8080
   - **SQL Server**: localhost:1433 (SA/SolarEnergy123!)

### 👥 Usuários de Teste (Docker)

| Perfil | Email | Senha |
|--------|-------|-------|
| **Administrador** | admin@solarenergy.local | Admin123! |
| **Empresas** | solarpro@empresa.local | Solar123! |
| | ecosolar@empresa.local | Solar123! |
| | sunpower@empresa.local | Solar123! |
| **Clientes** | joao.silva@cliente.local | Cliente123! |
| | maria.santos@cliente.local | Cliente123! |
| | carlos.oliveira@cliente.local | Cliente123! |

📖 **Documentação completa do Docker**: [DOCKER-SETUP.md](DOCKER-SETUP.md)

## 💻 Desenvolvimento Local (sem Docker)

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

## 🏗️ Tecnologias Utilizadas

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

## ⚡ Principais Funcionalidades

### ✅ Implementadas (20/20 requisitos)

| Módulo | Funcionalidades |
|--------|-----------------|
| **Autenticação** | Login/logout, registro, perfis de usuário |
| **Simulação** | Calculadora solar, estimativas de economia |
| **Orçamentos** | Criação, edição, aprovação de orçamentos |
| **Chat** | Sistema de mensagens entre usuários |
| **Relatórios** | Dashboards, exportação, métricas |
| **Admin** | Gestão de usuários, empresas, configurações |
| **Leads** | Captura CPL, gestão de campanhas |
| **Propostas** | Workflow de aprovação empresarial |

## 📊 Status do Projeto

- 🟢 **Requisitos Funcionais**: 20/20 (100%)
- 🟢 **Requisitos Não-Funcionais**: 10/10 (100%)
- 🟢 **Casos de Uso**: Implementados
- 🟢 **Testes**: Ambiente configurado
- 🟢 **Documentação**: Atualizada
- 🟢 **Ambiente Docker**: Configurado

# 📚 Documentação

<div align="center">

## [📋 Documentação de Contexto](docs/01-Documentação%20de%20Contexto.md)
## [🎯 Especificação do Projeto](docs/02-Especificação%20do%20Projeto.md)
## [🔧 Metodologia](docs/03-Metodologia.md)
## [🎨 Projeto de Interface](docs/04-Projeto%20de%20Interface.md)
## [🏗️ Arquitetura da Solução](docs/05-Arquitetura%20da%20Solução.md)
## [📄 Template Padrão da Aplicação](docs/06-Template%20Padrão%20da%20Aplicação.md)
## [💻 Programação de Funcionalidades](docs/07-Programação%20de%20Funcionalidades.md)
## [🧪 Plano de Testes de Software](docs/08-Plano%20de%20Testes%20de%20Software.md)
## [📝 Registro de Testes de Software](docs/09-Registro%20de%20Testes%20de%20Software.md)
## [👥 Plano de Testes de Usabilidade](docs/10-Plano%20de%20Testes%20de%20Usabilidade.md)
## [📊 Registro de Testes de Usabilidade](docs/11-Registro%20de%20Testes%20de%20Usabilidade.md)
## [🎯 Apresentação do Projeto](docs/12-Apresentação%20do%20Projeto.md)
## [📚 Referências](docs/13-Referências.md)

</div>

## 🆘 Suporte e Desenvolvimento

- **Documentação Docker**: [DOCKER-SETUP.md](DOCKER-SETUP.md)
- **Issues**: Use as Issues do GitHub para reportar bugs
- **Desenvolvimento**: Ambiente Docker facilita onboarding da equipe

---

**Solar Energy** - Conectando o futuro sustentável ☀️🔋