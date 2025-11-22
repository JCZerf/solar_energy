# Plano de Testes de Software

# Casos de Teste

| ID do teste | Requisito associado | Objetivo do teste | Passos | Critérios de êxito |
|-------------|---------------------|------------------|--------|---------------------|
| CT-001 | RNF-016 | Acessar URL protegida sem login (proteção de rotas) | 1) Abrir uma URL de área logada estando deslogado 2) Pressionar Enter | Redireciona para Login; após autenticar retorna à URL; nada sensível aparece deslogado |
| CT-002 | RNF-016 | Cadastro de CONSUMIDOR com dados válidos | 1) Criar Conta > CONSUMIDOR 2) Preencher obrigatórios 3) Aceitar termos 4) 'Criar Conta' | Conta criada; mensagem/redirect; registro no BD com status inicial correto |
| CT-003 | RNF-015 e 016| Cadastro com e-mail já existente | 1) Criar Conta > CONSUMIDOR 2) Usar e-mail já cadastrado | Erro 'e-mail já em uso'; |
| CT-004 | RNF-016 | Cadastro de EMPRESA com dados válidos | 1) Criar Conta > EMPRESA 2) Preencher Responsável, Razão Social, CNPJ, IE, contatos, senha | Empresa criada;  |
| CT-005 | RNF-015 E 016 | Validação de e-mail e CNPJ incorretos (empresa) | 1) Criar Conta > EMPRESA 2) Informar e-mail fora do padrão e CNPJ inválido | Envio bloqueado; mensagens por campo; nada persistido |
| CT-006 | RNF-013 | Mensagens de validação/erro no Login | 1) Digitar e-mail válido e senha incorreta 2) Clicar 'Entrar' | Não autentica; mensagem genérica; permanece na tela de login; tentativa registrada |
| CT-007 | RNF-004 | Política de senha — rejeitar senha fraca | 1) Em Criar Conta informar senha fora da política | Bloqueia envio; exibe critérios; nenhum usuário/empresa criado |
| CT-008 | RNF-016 | Login com credenciais válidas | 1) Acessar Login 2) Informar e-mail e senha válidos | Autentica; redireciona ao dashboard; sessão/cookie criado |
| CT-009 | RF-001 | Pesquisar empresas por localização | 1) Acessar página inicial 2) Localizar campo de pesquisa 3) Inserir cidade ou UF 4) Clicar em "Pesquisar" | Retorna lista de empresas filtradas por cidade/UF; empresas pertencem à localização informada |
| CT-010 | RF-002 | Exibir perfil detalhado das empresas | 1) Pesquisar empresas por localização 2) Clicar em uma empresa da lista 3) Acessar perfil completo | Exibe informações detalhadas da empresa; dados de contato; serviços; avaliações disponíveis |
| CT-011 | RF-004 e RF-012 | Comparar orçamentos e visualizar histórico | 1) Acessar "Meus Orçamentos" 2) Clicar em "Ver Detalhes e Propostas" para orçamento respondido 3) Visualizar propostas recebidas | Exibe comparação de propostas e histórico de solicitações
| CT-012 | RF-014 | Gerar relatório mensal de leads da empresa | 1) Acessar "Relatórios" 2) Selecionar mês 3) Analisar métricas exibidas | Exibe leads recebidos; receita total; satisfação; tempo de resposta; métricas do período selecionado |
| CT-013 | RF-003 e RF-005 | Exibir e visualizar avaliações/área de atendimento | 1) Pesquisar empresa por localização 2) Selecionar empresa da lista de resultados 3) Acessar perfil da empresa 4) Verificar seção de avaliações 5) Verificar área de atendimento | Exibe avaliações dos clientes; mostra área de atendimento da empresa |
| CT-015 | RF-009 | Moderar avaliações de empresas | 1) Acessar "Dashboard" 2) Clicar em "Moderar Avaliações" 3) Usar "Filtrar por nota" (selecionar estrelas) 4) Clicar em "Buscar" 5) Verificar resultados 6) Clicar em "Remover Avaliação" | Filtros por nota funcionam; busca retorna resultados; ação de remover disponível |
