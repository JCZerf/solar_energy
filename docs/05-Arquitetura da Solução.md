# Arquitetura da Solução

<span style="color:red">Pré-requisitos: <a href="3-Projeto de Interface.md"> Projeto de Interface</a></span>

A arquitetura da solução Solar Energy é baseada no padrão MVC (Model-View-Controller) e estruturada em camadas para facilitar a manutenção e escalabilidade. O sistema é composto por uma aplicação web responsiva que conecta consumidores de energia solar com empresas especializadas, gerenciada por administradores através de painéis de controle.

**Componentes principais:**
- **Frontend**: Interface web responsiva desenvolvida em HTML5, CSS3, JavaScript e Bootstrap
- **Backend**: API REST desenvolvida em C# com .NET Framework seguindo arquitetura MVC
- **Banco de Dados**: SQL Server para persistência de dados dos usuários, empresas, orçamentos e avaliações
- **Sistema de Autenticação**: Gerenciamento seguro de sessões e permissões por perfil de usuário
- **Módulo de Geolocalização**: Integração com APIs de mapas para busca de empresas por região
- **Sistema de Notificações**: Comunicação automatizada entre consumidores e empresas
- **Painel Administrativo**: Interface para moderação, relatórios e gestão de leads CPL

A aplicação será hospedada em ambiente cloud com alta disponibilidade, garantindo performance e segurança dos dados conforme LGPD.

## Diagrama de Classes

O diagrama de classes ilustra graficamente como será a estrutura do software, e como cada uma das classes da sua estrutura estarão interligadas. Essas classes servem de modelo para materializar os objetos que executarão na memória.

As referências abaixo irão auxiliá-lo na geração do artefato “Diagrama de Classes”.

> - [Diagramas de Classes - Documentação da IBM](https://www.ibm.com/docs/pt-br/rational-soft-arch/9.6.1?topic=diagrams-class)
> - [O que é um diagrama de classe UML? | Lucidchart](https://www.lucidchart.com/pages/pt/o-que-e-diagrama-de-classe-uml)

## Modelo ER (Projeto Conceitual)

![Modelo ER](img/ER%20FINAL.png)

O diagrama de classes, o modelo entidade-relacionamento e o projeto físico do banco foram desenvolvidos de forma sequencial e integrada.

## Projeto da Base de Dados

O projeto da base de dados corresponde à representação das entidades e relacionamentos identificadas no Modelo ER, no formato de tabelas, com colunas e chaves primárias/estrangeiras necessárias para representar corretamente as restrições de integridade.
 
Para mais informações, consulte o microfundamento "Modelagem de Dados".

## ATENÇÃO!!!

Os três artefatos — **Diagrama de Classes, Modelo ER e Projeto da Base de Dados** — devem ser desenvolvidos de forma sequencial e integrada, garantindo total coerência e compatibilidade entre eles. O diagrama de classes orienta a estrutura e o comportamento do software; o modelo ER traduz essa estrutura para o nível conceitual dos dados; e o projeto da base de dados materializa essas definições no formato físico (tabelas, colunas, chaves e restrições). A construção isolada ou desconexa desses elementos pode gerar inconsistências, dificultar a implementação e comprometer a qualidade do sistema.

## Tecnologias Utilizadas

A solução Solar Energy será desenvolvida utilizando um stack tecnológico robusto e moderno, seguindo as restrições do projeto e boas práticas de desenvolvimento web.

### **Frontend (Camada de Apresentação)**
- **HTML5**: Estruturação semântica das páginas web
- **CSS3**: Estilização e layout responsivo
- **JavaScript (ES6+)**: Interatividade e manipulação do DOM
- **Bootstrap 5**: Framework CSS para responsividade e componentes visuais
- **jQuery**: Biblioteca para manipulação de elementos e requisições AJAX

### **Backend (Camada de Aplicação)**
- **C#**: Linguagem de programação principal
- **.NET Framework**: Plataforma de desenvolvimento
- **ASP.NET MVC**: Framework web seguindo padrão Model-View-Controller
- **Entity Framework**: ORM para acesso aos dados
- **ASP.NET Web API**: Criação de APIs RESTful
- **AutoMapper**: Mapeamento entre objetos de domínio e DTOs

### **Banco de Dados**
- **SQL Server**: Sistema de gerenciamento de banco de dados relacional
- **SQL Server Management Studio (SSMS)**: Ferramenta de administração do banco

### **Ferramentas de Desenvolvimento**
- **Visual Studio**: IDE principal para desenvolvimento
- **Git**: Controle de versão
- **GitHub**: Hospedagem do repositório e colaboração
- **Postman**: Testes de APIs REST
- **SQL Server Profiler**: Monitoramento de consultas

### **APIs e Serviços Externos**
- **Google Maps API**: Geolocalização e mapas interativos
- **ViaCEP API**: Consulta de endereços por CEP
- **SendGrid/SMTP**: Envio de emails e notificações

### **Segurança e Autenticação**
- **ASP.NET Identity**: Sistema de autenticação e autorização
- **BCrypt**: Criptografia de senhas
- **JWT (JSON Web Tokens)**: Tokens de autenticação para APIs
- **HTTPS/SSL**: Comunicação segura

### **Ferramentas de Gestão**
- **Figma**: Prototipagem e design das interfaces
- **Slack**: Comunicação da equipe
- **GitHub Projects**: Gerenciamento de tarefas
- **Canva**: Criação de diagramas de fluxo

### **Arquitetura e Fluxo de Dados**


**Fluxo de Interação do Usuario:**

1. **Camada de Apresentação (Frontend)**
   - Usuario acessa via navegador web
   - Interface responsiva renderizada com HTML/CSS/Bootstrap
   - JavaScript gerencia interações e validações

2. **Camada de Aplicação (Backend)**
   - Requisições HTTP processadas pelos Controllers MVC
   - Regras de negócio implementadas nos Services
   - Validação de dados e autorização de acesso

3. **Camada de Dados**
   - Entity Framework converte operações em consultas SQL
   - SQL Server armazena e recupera dados
   - Triggers e procedures para operações complexas

4. **Serviços Externos**
   - Google Maps API para geolocalização
   - APIs de email para notificações
   - Integração via HTTP/REST

**Exemplo de Fluxo - Busca de Empresas:**
```
Usuario → Interface Web → Controller (C#) → Service Layer → 
Entity Framework → SQL Server → Retorno dos dados → 
JSON Response → JavaScript → Renderização na tela
```

## Hospedagem

*Em desenvolvimento*
