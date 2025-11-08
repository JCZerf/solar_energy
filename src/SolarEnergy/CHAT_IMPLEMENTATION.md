# Sistema de Chat para Orçamentos - SolarEnergy

## Resumo da Implementação

Foi implementado um sistema de chat completo que permite comunicação em tempo real entre clientes e empresas através dos orçamentos solicitados. O sistema integra-se perfeitamente com a estrutura existente da aplicação sem quebrar funcionalidades.

## ?? Componentes Implementados

### 1. Modelos de Dados
- **QuoteMessage.cs**: Modelo para armazenar mensagens do chat
- **MessageSenderType**: Enum para identificar se é cliente ou empresa
- Relacionamento com Quote através de navigation properties

### 2. Banco de Dados
- Tabela `QuoteMessages` criada via migration
- Relacionamentos com `Quotes` e `AspNetUsers`
- Índices otimizados para performance

### 3. Controllers
- **ChatController.cs**: Gerencia todas as operações do chat
  - `Index`: Exibe o chat para um orçamento específico
  - `SendMessage`: Envia uma nova mensagem
  - `MarkAsRead`: Marca mensagens como lidas
  - `GetUnreadCount`: Retorna contagem de mensagens não lidas

### 4. ViewModels
- **ChatViewModel.cs**: ViewModels específicos para o chat
  - `QuoteChatViewModel`: Dados completos do chat
  - `ChatMessageViewModel`: Dados de uma mensagem
  - `SendChatMessageViewModel`: Formulário de envio

### 5. Views
- **Views/Chat/Index.cshtml**: Interface completa do chat
  - Layout responsivo com sidebar de informações
  - Área de mensagens com scroll automático
  - Formulário de envio com atalho Ctrl+Enter
  - Auto-refresh a cada 30 segundos

### 6. Atualizações nas Views Existentes

#### Para Clientes:
- **MyQuotes.cshtml**: Botão de chat e contador de mensagens não lidas
- **Details.cshtml**: Link para abrir chat na sidebar

#### Para Empresas:
- **Leads.cshtml**: Botão de chat em cada lead com contador
- **ViewQuoteDetails.cshtml**: Botão de chat nas ações disponíveis

## ?? Funcionalidades

