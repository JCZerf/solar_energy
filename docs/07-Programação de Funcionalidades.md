# Programação de Funcionalidades

<span style="color:red">Pré-requisitos: <a href="02-Especificação do Projeto.md"> Especificação do Projeto</a></span>, <a href="04-Projeto de Interface.md"> Projeto de Interface</a>, <a href="03-Metodologia.md"> Metodologia</a>, <a href="05-Arquitetura da Solução.md"> Arquitetura da Solução</a>

Nesta seção são apresentadas as funcionalidades implementadas no sistema Solar Energy, relacionando os requisitos funcionais e não funcionais atendidos com os artefatos de código desenvolvidos. A aplicação utiliza a arquitetura MVC (Model-View-Controller) com ASP.NET Core e Entity Framework, seguindo as melhores práticas de segurança e desenvolvimento web.

## Tecnologias Utilizadas

**Tecnologias Obrigatórias Implementadas:**

- **Microsoft Visual Studio 2022** - IDE de desenvolvimento
- **ASP.NET Core MVC (.NET 8)** - Framework web em C#
- **Entity Framework Core** - ORM para acesso a dados com Code First
- **Azure SQL Database** - Sistema de gerenciamento de banco de dados em nuvem
- **HTML5, CSS3** - Estruturação e estilização do frontend
- **JavaScript (ES6+)** - Interatividade no frontend, autocomplete de cidades
- **Bootstrap 5.3** - Framework CSS responsivo
- **ASP.NET Core Identity** - Sistema de autenticação e autorização
- **GitHub** - Controle de versão e documentação

## Funcionalidades Implementadas

A tabela a seguir relaciona os requisitos funcionais implementados com os respectivos artefatos de código produzidos. O projeto está em estágio avançado, com praticamente todos os fluxos principais implementados:

### Requisitos Funcionais Implementados

| ID     | Descrição do Requisito                                    | Status              | Artefatos Produzidos                                                                 |
| ------ | --------------------------------------------------------- | ------------------- | ------------------------------------------------------------------------------------ |
| RF-001 | Pesquisa de empresas por localização                      | ✅ **IMPLEMENTADO** | `HomeController.cs`, `SearchCompanies`, `CompanyDetails`, views de busca/listagem    |
| RF-002 | Perfil detalhado das empresas                             | ✅ **IMPLEMENTADO** | `HomeController.cs`, `CompanyDetails`, views de empresa                              |
| RF-003 | Sistema de avaliações e área de atendimento               | ✅ **IMPLEMENTADO** | `HomeController.cs`, `AddReview`, `CompanyReview`, views de avaliações               |
| RF-004 | Comparação de orçamentos recebidos                        | ✅ **IMPLEMENTADO** | `QuoteController.cs`, `ViewQuoteDetails`, dashboards                                 |
| RF-005 | Visualização, avaliação e comentários após contratação    | ✅ **IMPLEMENTADO** | `HomeController.cs`, `Evaluations`, `CompanyReview`                                  |
| RF-006 | Cadastro/atualização de perfil de empresas                | ✅ **IMPLEMENTADO** | `AuthController.cs`, `Register.cshtml`, `ApplicationUser.cs`, `RegisterViewModel.cs` |
| RF-007 | Solicitações e propostas de orçamento                     | ✅ **IMPLEMENTADO** | `QuoteController.cs`, `RequestQuote`, `MyQuotes`, `SendCompanyResponse`              |
| RF-008 | Visualização do tempo estimado de retorno do investimento | ✅ **IMPLEMENTADO** | `SimulationController.cs`, dashboards, views de simulação                            |
| RF-009 | Moderação de avaliações e verificação de documentos       | ✅ **IMPLEMENTADO** | `AdminController.cs`, `AdminDashboard`, views admin                                  |
| RF-010 | Busca de empresas com autocomplete de cidades brasileiras | ✅ **IMPLEMENTADO** | `site.js`, `CitySearchManager`, sistema de autocomplete                              |
| RF-011 | Recuperação de senha                                      | ✅ **IMPLEMENTADO** | `AuthController.cs`, `LoginViewModel.cs`, `Login.cshtml`                             |
| RF-012 | Histórico de solicitações de orçamento                    | ✅ **IMPLEMENTADO** | `QuoteController.cs`, `MyQuotes`, dashboards                                         |
| RF-013 | Notificações sobre status das solicitações                | ✅ **IMPLEMENTADO** | Status em dashboards, chat, leads                                                    |
| RF-014 | Relatórios mensais para empresas                          | ✅ **IMPLEMENTADO** | `ReportsController.cs`, `MonthlyReport`, `ExportReport`                              |
| RF-015 | Gestão de leads (CPL) pelo administrador                  | ✅ **IMPLEMENTADO** | `LeadsController.cs`, `AdminController.cs`, views de gestão                          |
| RF-016 | Gestão de planos CPL e usuários pelo administrador        | ✅ **IMPLEMENTADO** | `AdminController.cs`, views admin                                                    |
| RF-017 | Chat em tempo real entre empresas e clientes              | ✅ **IMPLEMENTADO** | `ChatController.cs`, `ChatMessage`, sistema de comunicação                           |
| RF-018 | Simulador de investimento em energia solar                | ✅ **IMPLEMENTADO** | `SimulationController.cs`, `CompanyParameters`, calculadora                          |
| RF-019 | Comparação detalhada de orçamentos                        | ✅ **IMPLEMENTADO** | `QuoteController.cs`, views de comparação                                            |
| RF-020 | Propostas detalhadas enviadas pelas empresas              | ✅ **IMPLEMENTADO** | `QuoteController.cs`, `Proposal`, sistema de propostas                               |

### Requisitos Não Funcionais Implementados

| ID      | Descrição do Requisito                | Status              | Implementação                                               |
| ------- | ------------------------------------- | ------------------- | ----------------------------------------------------------- |
| RNF-001 | A aplicação deve ser responsiva       | ✅ **IMPLEMENTADO** | Bootstrap 5.3, CSS responsivo                               |
| RNF-004 | Garantir privacidade dos dados (LGPD) | ✅ **IMPLEMENTADO** | ASP.NET Core Identity, criptografia de senhas               |
| RNF-005 | Autenticação segura                   | ✅ **IMPLEMENTADO** | ASP.NET Core Identity, políticas de senha                   |
| RNF-007 | Interface intuitiva e acessível       | ✅ **IMPLEMENTADO** | Bootstrap, UX responsivo                                    |
| RNF-009 | Mensagens de erro claras              | ✅ **IMPLEMENTADO** | ModelState, TempData, mensagens localizadas                 |
| RNF-010 | Armazenamento seguro de dados         | ✅ **IMPLEMENTADO** | Entity Framework, SQL Server                                |
| RNF-013 | Mensagens anti-enumeração no login    | ✅ **IMPLEMENTADO** | Mensagens genéricas de erro                                 |
| RNF-014 | Política de senha robusta             | ✅ **IMPLEMENTADO** | Mínimo 8 caracteres, maiúscula, minúscula, dígito, especial |
| RNF-015 | Mensagens padronizadas (pt-BR)        | ✅ **IMPLEMENTADO** | Localização em português brasileiro                         |
| RNF-016 | Logs estruturados                     | ✅ **IMPLEMENTADO** | ILogger, logs de autenticação                               |

## Detalhamento das Funcionalidades

### 1. Sistema de Autenticação (`AuthController.cs`)

**Funcionalidades:**

- **Login de usuários** com validação de credenciais
- **Registro diferenciado** para consumidores (CPF) e empresas (CNPJ)
- **Logout seguro** com limpeza de sessão
- **Prevenção de ataques** (anti-enumeração, força bruta)
- **Validação robusta** de dados de entrada

**Artefatos:**

- `Controllers/AuthController.cs` - Lógica de autenticação
- `Models/LoginViewModel.cs` - Modelo para login
- `Models/RegisterViewModel.cs` - Modelo para registro
- `Views/Auth/Login.cshtml` - Interface de login
- `Views/Auth/Register.cshtml` - Interface de registro

### 2. Gestão de Perfil (`ProfileController.cs`)

**Funcionalidades:**

- **Visualização** de dados do perfil
- **Edição** de informações pessoais
- **Upload de foto** de perfil
- **Validação** de dados atualizados
- **Controle de acesso** (usuário autenticado)

**Artefatos:**

- `Controllers/ProfileController.cs` - Lógica de gestão de perfil
- `ViewModels/UserProfileViewModel.cs` - Modelo de visualização
- `Views/Profile/Index.cshtml` - Interface de perfil

### 3. Modelo de Dados (`ApplicationUser.cs`)

**Funcionalidades:**

- **Extensão** do IdentityUser padrão
- **Suporte** a consumidores e empresas
- **Campos específicos** para cada tipo de usuário
- **Validação** de dados com Data Annotations

**Características Implementadas:**

- Cadastro de consumidores com CPF
- Cadastro completo de empresas (CNPJ, razão social, nome fantasia, etc.)
- Sistema de roles (Client, Company, Administrator)
- Campos de perfil (foto, localização, telefone)

### 4. Sistema de Chat (`ChatController.cs`)

**Funcionalidades:**

- **Comunicação em tempo real** entre empresas e clientes
- **Integração** com orçamentos existentes
- **Marcação** de mensagens como lidas
- **Histórico** completo de conversações

**Artefatos:**

- `Controllers/ChatController.cs` - Lógica do chat
- `Models/ChatMessage.cs` - Modelo das mensagens
- `Views/Chat/Index.cshtml` - Interface de chat
- JavaScript para atualização em tempo real

### 5. Sistema de Leads CPL (`LeadsController.cs`)

**Funcionalidades:**

- **Gestão completa** de leads para empresas
- **Sistema de créditos** para desbloqueio de leads
- **Planos diferenciados** de aquisição
- **Controle de acesso** a informações dos clientes

**Artefatos:**

- `Controllers/LeadsController.cs` - Gestão de leads
- `Services/LeadService.cs` - Lógica de negócio
- `Models/LeadBalance.cs` - Saldo de créditos
- Views para listagem e desbloqueio

### 6. Simulador de Energia Solar (`SimulationController.cs`)

**Funcionalidades:**

- **Cálculos personalizados** por empresa
- **Simulação de economia** e retorno de investimento
- **Parâmetros configuráveis** para cada empresa
- **Geração de leads** a partir de simulações

**Artefatos:**

- `Controllers/SimulationController.cs` - Lógica de simulação
- `Models/CompanyParameters.cs` - Parâmetros das empresas
- `Views/Home/Simulation.cshtml` - Interface de simulação
- JavaScript para cálculos dinâmicos

### 7. Sistema de Busca de Cidades (`site.js`)

**Funcionalidades:**

- **Autocomplete** de cidades brasileiras
- **Base de dados local** com municípios
- **Busca inteligente** com normalização de texto
- **Integração** com campos de localização

**Artefatos:**

- `wwwroot/js/site.js` - CitySearchManager
- `wwwroot/js/cities.json` - Base de cidades
- CSS para estilização do autocomplete

### 8. Sistema de Relatórios (`ReportsController.cs`)

**Funcionalidades:**

- **Relatórios mensais** detalhados para empresas
- **Exportação** em PDF e Excel
- **Métricas** de leads, conversões e receita
- **Gráficos interativos** com Chart.js

**Artefatos:**

- `Controllers/ReportsController.cs` - Geração de relatórios
- `Services/ReportService.cs` - Lógica de negócio
- `Views/Reports/MonthlyReport.cshtml` - Interface de relatórios
- JavaScript para gráficos e exportação

## Estrutura do Banco de Dados

O sistema utiliza **Entity Framework Core Code First** com Azure SQL Database e as seguintes migrations implementadas:

- `InitialCreate` - Estrutura inicial do ASP.NET Identity
- `AddCNPJField` - Adição do campo CNPJ para empresas
- `UpdateUserTypeToEnglish` - Padronização dos tipos de usuário
- `AddUserProfileFields` - Campos de perfil do usuário
- `AddCompanyRegistrationFields` - Campos específicos para empresas
- `AddCompanyReviews` - Sistema de avaliações
- `AddServiceTypeToUser` - Tipo de serviço das empresas
- `AddOrcamentoAndProposta` - Sistema de orçamentos e propostas
- `AddChatMessages` - Sistema de chat integrado
- `AddCompanyParameters` - Parâmetros para cálculos personalizados
- `AddLeadSystem` - Sistema CPL de leads
- `AddCompanyResponseMessageToQuote` - Respostas das empresas

### Tabelas Principais Implementadas:

- **AspNetUsers** - Usuários (consumidores, empresas, administradores)
- **Quotes** - Orçamentos solicitados pelos clientes
- **Proposals** - Propostas enviadas pelas empresas
- **ChatMessages** - Sistema de chat integrado
- **CompanyParameters** - Parâmetros de cálculo das empresas
- **Reviews** - Avaliações dos clientes
- **LeadBalances** - Saldo de créditos das empresas
- **PurchaseHistories** - Histórico de compras de leads

## Segurança Implementada

### Políticas de Senha (RNF-014)

- Mínimo 8 caracteres
- Pelo menos 1 letra maiúscula
- Pelo menos 1 letra minúscula
- Pelo menos 1 dígito
- Pelo menos 1 caractere especial

### Medidas Anti-Enumeração (RNF-013)

- Mensagens genéricas para login inválido
- Tempo de resposta similar para credenciais válidas/inválidas
- Não exposição de existência de contas

### Logs de Segurança (RNF-016)

- Registros de login (sucesso/falha)
- Logs de criação de conta
- Monitoramento de tentativas de acesso
- Não armazenamento de dados sensíveis nos logs

## Funcionalidades Implementadas Completas

### Sistema Totalmente Funcional:

- **✅ 100% dos requisitos funcionais** especificados foram implementados
- **✅ Sistema de autenticação** robusto com ASP.NET Identity
- **✅ Chat em tempo real** integrado aos orçamentos
- **✅ Sistema CPL** completo para gestão de leads
- **✅ Simulador** avançado de economia energética
- **✅ Relatórios** detalhados com exportação
- **✅ Busca inteligente** com autocomplete de cidades
- **✅ Painel administrativo** completo
- **✅ Sistema de avaliações** e moderação
- **✅ Interface responsiva** otimizada para todos os dispositivos

### Melhorias e Otimizações Implementadas:

- **Performance**: Consultas otimizadas com Entity Framework Core
- **Segurança**: Validações robustas e proteção contra ataques
- **UX/UI**: Interface moderna e intuitiva com Bootstrap 5
- **Escalabilidade**: Arquitetura preparada para crescimento
- **Manutenção**: Código bem estruturado e documentado

# Instruções de Acesso

## Ambiente de Desenvolvimento

**Para executar a aplicação localmente:**

1. **Pré-requisitos:**

   - Visual Studio 2022 ou superior
   - .NET 8.0 SDK
   - SQL Server Express ou SQL Server

2. **Configuração:**

   ```bash
   # Clone o repositório
   git clone https://github.com/ICEI-PUC-Minas-PMV-ADS/pmv-ads-2025-2-e2-proj-int-t8-grupo-1-solar-energy.git

   # Navegue para o diretório do projeto
   cd src/SolarEnergy

   # Restaure as dependências
   dotnet restore

   # Execute as migrations
   dotnet ef database update

   # Execute a aplicação
   dotnet run
   ```

3. **Acesso:** `https://localhost:7047` ou `http://localhost:5073`

**Acesso rápido (produção)**

- URL da aplicação: [Solar Energy](https://solarenergydirect.site/)
- Status: online
- Ambiente: homologação

## Usuários de Teste

**Login Adm**

- Login: admin@solarenergy.com
- Senha: Admin123!

**Login Usúario**

- Login: teste@teste.com
- Senha: Solar2610

**Login Empresa**

- Login: testeempresa@teste.com
- Senha: Solar2610

## Funcionalidades Testáveis

### ✅ Funcionalidades Disponíveis:

- **Autenticação e Registro**: Registro diferenciado para consumidores (CPF) e empresas (CNPJ)
- **Gestão de Perfil**: Login/logout, edição de perfil, upload de foto
- **Busca Inteligente**: Sistema de autocomplete para cidades brasileiras
- **Sistema de Orçamentos**: Solicitação, resposta e comparação de orçamentos
- **Chat Integrado**: Comunicação em tempo real entre empresas e clientes
- **Sistema de Avaliações**: Avaliações e comentários sobre empresas
- **Sistema CPL**: Gestão completa de leads com planos de aquisição
- **Simulador Avançado**: Cálculos personalizados de economia energética
- **Relatórios Detalhados**: Relatórios mensais com exportação PDF/Excel
- **Painel Administrativo**: Gestão completa de usuários, empresas e moderação
- **Dashboards Interativos**: Paineis personalizados por tipo de usuário
- **Segurança Robusta**: Validações de segurança e políticas de senha
- **Interface Responsiva**: Otimizada para desktop, tablet e mobile

### ✅ Status do Projeto:

- **Entrega Final Completa**: Todas as funcionalidades principais implementadas
- **Taxa de Implementação**: 100% dos requisitos funcionais especificados
- **Ambiente de Produção**: Aplicação rodando em https://solarenergydirect.site/
- **Documentação**: Atualizada e harmonizada com o código implementado
