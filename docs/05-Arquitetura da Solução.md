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

<img width="2660" height="2084" alt="Diagramas de Classe UML Exemplo (1)" src="https://github.com/user-attachments/assets/087c60f8-86ad-4489-8f46-c81fbbd0e8aa" />


<img width="2120" height="1684" alt="Diagramas de Classe UML Exemplo (1)" src="https://github.com/user-attachments/assets/7c9c32c4-4195-469e-96a1-c44fa7c3ddd6" />

O diagrama de classes ilustra graficamente como será a estrutura do software, e como cada uma das classes da sua estrutura estarão interligadas. Essas classes servem de modelo para materializar os objetos que executarão na memória.

O diagrama representa a estrutura orientada a objetos do sistema Solar Energy, ilustrando as entidades principais, seus atributos, métodos e relacionamentos. O modelo segue os princípios da UML e está alinhado com o padrão MVC adotado no projeto.

### **Classes Principais e Estrutura:**

#### **Usuario (Classe Base)**
- **Atributos**: idUsuario, nome, telefone, email, senhaCriptografada, dataCadastro, tipoUsuario
- **Métodos**: login(), recuperarSenha(), atualizarPerfil(), gerenciarEmpresas(), gerenciarPlanos(), gerenciarLeads()
- **Função**: Classe abstrata que serve como base para os diferentes tipos de usuários do sistema

#### **Administrador (Herança de Usuario)**
- **Atributos**: nivelAcesso
- **Métodos**: moderarAvaliacao(), gerenciarUsuarios(), gerenciarSistema()
- **Função**: Responsável pela moderação, administração do sistema e gestão de conteúdos

#### **Consumidor (Herança de Usuario)**
- **Atributos**: cpf, endereco
- **Métodos**: buscarEmpresas(), solicitarOrcamento(), agendarVisita(), visualizarHistorico()
- **Função**: Representa os clientes finais que buscam soluções de energia solar

#### **Empresa (Herança de Usuario)**
- **Atributos**: razaoSocial, cnpj, nomeFantasia, areaAtendimento, descricao, notaMedia, cidade, estado, statusVerificacao, planoCPL
- **Métodos**: cadastrarPerfil(), atualizarPerfil(), receberSolicitacaoOrcamento(), registrarVisita(), enviarProposta(), receberAvaliacao(), responderAvaliacao(), gerarRelatorio()
- **Função**: Empresas parceiras que oferecem serviços de energia solar

**PlanoCPL**
- **Atributos**: idPlano, nome, preco, capacidadeMaximaLeads
- **Métodos**: verificarDisponibilidade(), atualizarPlano()
- **Função**: Define os planos de aquisição de leads para as empresas

**Lead (Custo por Lead - CPL)**
- **Atributos**: idLead, status, valorPrevisto, dataCriacao
- **Métodos**: atualizarStatus(), calcularValor()
- **Função**: Representa os leads gerados no sistema CPL, conectando consumidores e empresas

**Simulacao**
- **Atributos**: idSimulacao, tipoSistema, consumoKwh, economiaEstimada, investimentoInicial
- **Métodos**: gerarSimulacao(), compararResultados()
- **Função**: Simulador de economia e investimento em energia solar para consumidores

#### **Orcamento**
- **Atributos**: idOrcamento, consumoMensalKwh, tipoServico, mensagem, dataSolicitacao
- **Função**: Gerencia as solicitações de orçamento dos consumidores

#### **Proposta**
- **Atributos**: idProposta, valorTotal, tempoRetornoMeses, componentes, garantia, dataEnvio
- **Função**: Representa as propostas comerciais enviadas pelas empresas

#### **Avaliacao**
- **Atributos**: idAvaliacao, nota, comentario, dataAvaliacao
- **Métodos**: criarAvaliacao(), editarAvaliacao(), deletarAvaliacao()
- **Função**: Sistema de avaliações e feedback das empresas

#### **Visita**
- **Atributos**: idVisita, dataVisita, status
- **Métodos**: agendarVisita(), cancelarVisita(), atualizarStatus()
- **Função**: Gerenciamento de visitas técnicas agendadas

### **Relacionamentos e Cardinalidades:**

- **Usuario ← Consumidor/Empresa**: Herança (Generalização)
- **Consumidor → Orcamento**: 1 para N (Um consumidor pode fazer múltiplos orçamentos)
- **Orcamento → Proposta**: 1 para N (Um orçamento pode receber múltiplas propostas)
- **Consumidor → Avaliacao**: 1 para N (Um consumidor pode avaliar múltiplas empresas)
- **Empresa → Avaliacao**: 1 para N (Uma empresa pode receber múltiplas avaliações)
- **Consumidor → Visita**: 1 para N (Um consumidor pode agendar múltiplas visitas)
- **Empresa → Visita**: 1 para N (Uma empresa pode realizar múltiplas visitas)
- **Administrador → Avaliacao**: 1 para N (Moderação de avaliações)
- **Consumidor → Lead**: 1 para N (Geração de leads)
- **Empresa → Lead**: 1 para N (Recepção de leads)
- **Empresa → PlanoCPL**: 1 para 1 (Associação ao plano CPL)
- **Consumidor → Simulacao**: 1 para N (Realização de simulações)

### **Padrões de Design Aplicados:**

- **Herança**: Classe Usuario como superclasse para Consumidor e Empresa
- **Composição**: Relacionamentos entre as entidades principais
- **Encapsulamento**: Atributos privados com métodos de acesso controlado
- **Polimorfismo**: Comportamentos específicos para cada tipo de usuário

O diagrama garante a integridade dos dados e facilita a implementação das regras de negócio, servindo como base para o desenvolvimento das camadas Model no padrão MVC.

## Modelo ER (Projeto Conceitual)

![Modelo ER](img/ER%20FINAL.png)

O Modelo Entidade-Relacionamento (ER) representa a estrutura conceitual do banco de dados da plataforma Solar Energy, ilustrando as entidades principais, seus atributos e os relacionamentos entre elas. O modelo foi desenvolvido seguindo as melhores práticas de modelagem de dados e está alinhado com o diagrama de classes.

### **Entidades Principais:**

#### **USUARIO**
- **Atributos**: ID_USUARIO (PK), NOME, E_MAIL, SENHA, DATA_CADASTRO, TIPO_USUARIO
- **Função**: Entidade base que centraliza informações comuns a todos os tipos de usuários

#### **EMPRESA** 
- **Atributos**: ID_EMPRESA (PK), ID_USUARIO (FK), RAZÃO_SOCIAL, CNPJ, SITE, TELEFONE, CIDADE, ESTADO, LOGO_URL
- **Função**: Armazena dados específicos das empresas parceiras

#### **CONSUMIDOR**
- **Atributos**: ID_CONSUMIDOR (PK), ID_USUARIO (FK), TELEFONE, ENDEREÇO, CATEGORIA_DE_ENERGIA
- **Função**: Mantém informações específicas dos consumidores finais

#### **LEAD**
- **Atributos**: ID_LEAD (PK), ID_CONSUMIDOR (FK), ID_EMPRESA (FK), DATA_CRIAÇÃO, STATUS, URGÊNCIA_INICIAL, VALOR_PREV
- **Função**: Gerencia os leads gerados na plataforma

#### **AVALIAÇÃO**
- **Atributos**: ID_AVALIAÇÃO (PK), ID_CONSUMIDOR (FK), ID_EMPRESA (FK), NOTA, COMENTÁRIO, DATA_AVALIAÇÃO
- **Função**: Sistema de feedback e avaliações

#### **SIMULAÇÃO**
- **Atributos**: ID_SIMULAÇÃO (PK), ID_CONSUMIDOR (FK), TIPO_SIMULAÇÃO, CONSUMO_KWH_MÊS, CUSTO_ENERGIA_MES, ECONOMIA_ESTIMADA, INVESTIMENTO_INICIAL, DATA_SIMULAÇÃO  
- **Função**: Armazena dados das simulações de economia energética

#### **EMPRESA_SERVICO**
- **Atributos**: ID_EMPRESA_SERVICO (PK), ID_EMPRESA (FK), ID_SERVIÇO (FK), PREÇO_MÉDIO
- **Função**: Relaciona empresas com os serviços oferecidos

#### **SERVIÇO**
- **Atributos**: ID_SERVIÇO (PK), NOME_DO_SERVIÇO, DESCRIÇÃO
- **Função**: Cataloga os tipos de serviços de energia solar disponíveis

### **Relacionamentos e Cardinalidades:**

- **USUARIO → EMPRESA**: 1:1 (Um usuário pode ser uma empresa)
- **USUARIO → CONSUMIDOR**: 1:1 (Um usuário pode ser um consumidor)
- **EMPRESA → LEAD**: 1:N (Uma empresa pode receber múltiplos leads)
- **CONSUMIDOR → LEAD**: 1:N (Um consumidor pode gerar múltiplos leads)
- **CONSUMIDOR → AVALIAÇÃO**: 1:N (Um consumidor pode fazer múltiplas avaliações)
- **EMPRESA → AVALIAÇÃO**: 1:N (Uma empresa pode receber múltiplas avaliações)
- **CONSUMIDOR → SIMULAÇÃO**: 1:N (Um consumidor pode fazer múltiplas simulações)
- **EMPRESA → EMPRESA_SERVICO**: 1:N (Uma empresa pode oferecer múltiplos serviços)
- **SERVIÇO → EMPRESA_SERVICO**: 1:N (Um serviço pode ser oferecido por múltiplas empresas)


### **Características do Modelo:**

- **Normalização**: O modelo segue as formas normais para evitar redundâncias
- **Integridade Referencial**: Todas as chaves estrangeiras garantem consistência dos dados
- **Escalabilidade**: Estrutura permite crescimento da base de dados
- **Flexibilidade**: Suporta diferentes tipos de usuário e serviços
- **Rastreabilidade**: Histórico completo de interações e atividades

O diagrama de classes, o modelo entidade-relacionamento e o projeto físico do banco foram desenvolvidos de forma sequencial e integrada, garantindo coerência total entre as camadas conceitual, lógica e física do sistema.

## Projeto da Base de Dados

<img width="1640" height="1142" alt="Blank ERD (1)" src="https://github.com/user-attachments/assets/66aea78c-6530-46c4-aa39-92db8cafa3aa" />

O projeto da base de dados representa a implementação física do modelo conceitual, traduzindo as entidades e relacionamentos do Modelo ER para tabelas SQL Server com suas respectivas colunas, tipos de dados, chaves primárias e estrangeiras. A estrutura foi otimizada para performance e integridade referencial.

### **Estrutura das Tabelas:**

#### **USUARIO (Tabela Principal)**
```sql
CREATE TABLE USUARIO (
    idUsuario INT PRIMARY KEY IDENTITY(1,1),
    nome VARCHAR(100) NOT NULL,
    telefone VARCHAR(20),
    email VARCHAR(100) UNIQUE NOT NULL,
    senhaCriptografada VARCHAR(255) NOT NULL,
    dataCadastro DATETIME DEFAULT GETDATE(),
    tipoUsuario ENUM('CONSUMIDOR', 'EMPRESA', 'ADMIN') NOT NULL
);
```
- **Função**: Tabela base para todos os tipos de usuários do sistema
- **Chave Primária**: idUsuario (auto incremento)
- **Índices**: email (único), tipoUsuario

#### **CONSUMIDOR (Especialização de Usuario)**
```sql
CREATE TABLE CONSUMIDOR (
    idConsumidor INT PRIMARY KEY IDENTITY(1,1),
    usuario_id INT NOT NULL,
    cpf VARCHAR(14) UNIQUE,
    endereco_completo TEXT,
    FOREIGN KEY (usuario_id) REFERENCES USUARIO(idUsuario)
);
```
- **Relacionamento**: 1:1 com USUARIO (herança)
- **Restrições**: CPF único, usuario_id obrigatório

#### **EMPRESA (Especialização de Usuario)**
```sql
CREATE TABLE EMPRESA (
    idEmpresa INT PRIMARY KEY IDENTITY(1,1),
    usuario_id INT NOT NULL,
    razaoSocial VARCHAR(255) NOT NULL,
    cnpj VARCHAR(18) UNIQUE NOT NULL,
    nomeFantasia VARCHAR(255),
    areaAtendimento VARCHAR(255),
    descricao TEXT,
    notaMedia DECIMAL(3,2) DEFAULT 0.00,
    cidade VARCHAR(100),
    estado VARCHAR(2),
    statusVerificacao BOOLEAN DEFAULT FALSE,
    FOREIGN KEY (usuario_id) REFERENCES USUARIO(idUsuario)
);
```
- **Relacionamento**: 1:1 com USUARIO (herança)
- **Restrições**: CNPJ único, razaoSocial obrigatória
- **Índices**: cnpj, cidade, estado, statusVerificacao

#### **ORCAMENTO (Transações)**
```sql
CREATE TABLE ORCAMENTO (
    idOrcamento INT PRIMARY KEY IDENTITY(1,1),
    consumidor_id INT NOT NULL,
    empresa_id INT,
    consumoMensalKwh FLOAT,
    tipoServico VARCHAR(100),
    mensagem TEXT,
    dataSolicitacao DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (consumidor_id) REFERENCES CONSUMIDOR(idConsumidor),
    FOREIGN KEY (empresa_id) REFERENCES EMPRESA(idEmpresa)
);
```
- **Relacionamentos**: N:1 com CONSUMIDOR e EMPRESA
- **Função**: Solicitações de orçamento dos consumidores

#### **PROPOSTA (Resposta aos Orçamentos)**
```sql
CREATE TABLE PROPOSTA (
    idProposta INT PRIMARY KEY IDENTITY(1,1),
    orcamento_id INT NOT NULL,
    valorTotal INT,
    tempoRetornoMeses INT,
    componentes TEXT,
    garantia VARCHAR(50),
    dataEnvio DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (orcamento_id) REFERENCES ORCAMENTO(idOrcamento)
);
```
- **Relacionamento**: N:1 com ORCAMENTO
- **Função**: Propostas comerciais das empresas

#### **AVALIACAO (Sistema de Feedback)**
```sql
CREATE TABLE AVALIACAO (
    idAvaliacao INT PRIMARY KEY IDENTITY(1,1),
    consumidor_id INT NOT NULL,
    empresa_id INT NOT NULL,
    nota FLOAT CHECK (nota >= 1 AND nota <= 5),
    comentario TEXT,
    dataAvaliacao DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (consumidor_id) REFERENCES CONSUMIDOR(idConsumidor),
    FOREIGN KEY (empresa_id) REFERENCES EMPRESA(idEmpresa)
);
```
- **Relacionamentos**: N:1 com CONSUMIDOR e EMPRESA
- **Restrições**: nota entre 1 e 5
- **Índices**: empresa_id (para cálculo de nota média)

#### **VISITA (Agendamentos)**
```sql
CREATE TABLE VISITA (
    idVisita INT PRIMARY KEY IDENTITY(1,1),
    consumidor_id INT NOT NULL,
    empresa_id INT NOT NULL,
    dataVisita DATETIME,
    status VARCHAR(20) DEFAULT 'AGENDADA',
    FOREIGN KEY (consumidor_id) REFERENCES CONSUMIDOR(idConsumidor),
    FOREIGN KEY (empresa_id) REFERENCES EMPRESA(idEmpresa)
);
```
- **Relacionamentos**: N:1 com CONSUMIDOR e EMPRESA
- **Status**: AGENDADA, CONFIRMADA, REALIZADA, CANCELADA

### **Constraints e Integridade Referencial:**

- **Chaves Estrangeiras**: Todas as FKs implementadas com CASCADE apropriado
- **Check Constraints**: Validação de dados (ex: nota entre 1-5)
- **Unique Constraints**: CPF, CNPJ, email únicos
- **Not Null**: Campos obrigatórios definidos
- **Default Values**: Valores padrão para datas e status

### **Índices de Performance:**

```sql
-- Índices para otimização de consultas
CREATE INDEX idx_usuario_email ON USUARIO(email);
CREATE INDEX idx_empresa_cidade_estado ON EMPRESA(cidade, estado);
CREATE INDEX idx_orcamento_data ON ORCAMENTO(dataSolicitacao);
CREATE INDEX idx_avaliacao_empresa ON AVALIACAO(empresa_id);
CREATE INDEX idx_visita_data ON VISITA(dataVisita);
```

### **Triggers para Regras de Negócio:**

```sql
-- Trigger para atualizar nota média da empresa
CREATE TRIGGER trg_update_nota_media 
ON AVALIACAO AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    UPDATE EMPRESA 
    SET notaMedia = (
        SELECT AVG(nota) 
        FROM AVALIACAO 
        WHERE empresa_id = EMPRESA.idEmpresa
    )
    WHERE idEmpresa IN (SELECT DISTINCT empresa_id FROM inserted)
       OR idEmpresa IN (SELECT DISTINCT empresa_id FROM deleted);
END;
```

### **Características Técnicas:**

- **SGBD**: SQL Server 2019 ou superior
- **Collation**: SQL_Latin1_General_CP1_CI_AS
- **Backup**: Automated backup daily
- **Particionamento**: Por data para tabelas de transação
- **Segurança**: Row-level security implementada
- **Auditoria**: Triggers para log de alterações críticas

A estrutura garante alta performance, integridade dos dados e facilita a manutenção e evolução do sistema.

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
