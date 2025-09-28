# Plano de Testes de Software

<span style="color:red">Pré-requisitos: <a href="2-Especificação do Projeto.md"> Especificação do Projeto</a></span>, <a href="3-Projeto de Interface.md"> Projeto de Interface</a>

Apresente os cenários de testes utilizados na realização dos testes da sua aplicação. Escolha cenários de testes que demonstrem os requisitos sendo satisfeitos.

Não deixe de enumerar os casos de teste de forma sequencial e de garantir que o(s) requisito(s) associado(s) a cada um deles está(ão) correto(s) - de acordo com o que foi definido na seção "2 - Especificação do Projeto". 

Por exemplo:
 
| **Caso de Teste** 	| **CT01 – Cadastrar perfil** 	|
|:---:	|:---:	|
|	Requisito Associado 	| RF-00X - A aplicação deve apresentar, na página principal, a funcionalidade de cadastro de usuários para que esses consigam criar e gerenciar seu perfil. |
| Objetivo do Teste 	| Verificar se o usuário consegue se cadastrar na aplicação. |
| Passos 	| - Acessar o navegador <br> - Informar o endereço do site https://adota-pet.herokuapp.com/src/index.html<br> - Clicar em "Criar conta" <br> - Preencher os campos obrigatórios (e-mail, nome, sobrenome, celular, CPF, senha, confirmação de senha) <br> - Aceitar os termos de uso <br> - Clicar em "Registrar" |
|Critério de Êxito | - O cadastro foi realizado com sucesso. |
|  	|  	|
| Caso de Teste 	| CT02 – Efetuar login	|
|Requisito Associado | RF-00Y	- A aplicação deve possuir opção de fazer login, sendo o login o endereço de e-mail. |
| Objetivo do Teste 	| Verificar se o usuário consegue realizar login. |
| Passos 	| - Acessar o navegador <br> - Informar o endereço do site https://adota-pet.herokuapp.com/src/index.html<br> - Clicar no botão "Entrar" <br> - Preencher o campo de e-mail <br> - Preencher o campo da senha <br> - Clicar em "Login" |
|Critério de Êxito | - O login foi realizado com sucesso. |

 
> **Links Úteis**:
> - [IBM - Criação e Geração de Planos de Teste](https://www.ibm.com/developerworks/br/local/rational/criacao_geracao_planos_testes_software/index.html)
> - [Práticas e Técnicas de Testes Ágeis](http://assiste.serpro.gov.br/serproagil/Apresenta/slides.pdf)
> -  [Teste de Software: Conceitos e tipos de testes](https://blog.onedaytesting.com.br/teste-de-software/)
> - [Criação e Geração de Planos de Teste de Software](https://www.ibm.com/developerworks/br/local/rational/criacao_geracao_planos_testes_software/index.html)
> - [Ferramentas de Test para Java Script](https://geekflare.com/javascript-unit-testing/)
> - [UX Tools](https://uxdesign.cc/ux-user-research-and-user-testing-tools-2d339d379dc7)


# Casos de Teste

| ID do teste | Requisito associado | Objetivo do teste | Passos | Critérios de êxito |
|-------------|---------------------|------------------|--------|---------------------|
| CT-001 | RF-001 | Validar busca por localização (lista e mapa) | 1) Acessar Home 2) Informar CEP válido e raio 3) Clicar 'Buscar' 4) Alternar lista/mapa | Lista de empresas com distância; marcadores no mapa; paginação/ordenação sem erros |
| CT-002 | RF-002 | Validar retorno sem resultados | 1) Buscar por CEP sem cobertura | Mensagem clara de 'Sem empresas na região' e sugestão de ampliar raio |
| CT-003 | RF-003 | Validar perfil detalhado da empresa | 1) Abrir perfil pela busca | Descrição, serviços, contatos e área de atendimento visíveis e consistentes |
| CT-004 | RF-004 | Validar exibição de avaliações | 1) Abrir aba 'Avaliações' | Média calculada, comentários paginados; filtros funcionam |
| CT-005 | RF-005 | Validar resposta da empresa à solicitação | 1) Logar como empresa 2) Abrir solicitações 3) Enviar proposta | Proposta registrada; cliente notificado; status atualizado |
| CT-006 | RF-006 | Validar comparação de orçamentos | 1) Selecionar 2+ propostas 2) Abrir 'Comparar' | Tabela com preço/prazo/garantia; destaque melhor opção |
| CT-007 | RF-007 | Validar agendamento de visita | 1) Escolher data/horário disponível 2) Confirmar | Visita criada; conflito de agenda impedido |
| CT-008 | RF-008 | Validar simulador ROI (aluguel x instalação) | 1) Informar consumo/tarifa/investimento 2) Calcular | Mostra economia e tempo de retorno; gráfico gerado; valida entradas |
| CT-009 | RF-009 | Validar atualização de perfil e área | 1) Editar perfil 2) Desenhar/editar área no mapa 3) Salvar | Dados visíveis; versão auditável; mapa atualizado |
| CT-010 | RF-010 | Validar cadastro de empresa | 1) Preencher formulário e enviar documentos 2) Salvar | Validações OK; empresa criada com status 'Em verificação' |
| CT-011 | RF-011 | Validar recuperação de senha (cliente) | 1) Solicitar reset 2) Abrir link 3) Redefinir senha | Token single-use; expiração válida; login com nova senha |
| CT-012 | RF-012 | Validar notificações de status | 1) Alterar status de solicitações 2) Revisar preferências de notificação | Notificações enviadas segundo opt-in; histórico de envios |
| CT-013 | RF-013 | Validar opt-in/out de notificações | 1) Alterar preferências 2) Disparar evento | Sistema respeita preferências; logs registrados |
| CT-014 | RF-014 | Validar relatório mensal de desempenho | 1) Selecionar mês 2) Abrir relatório | KPIs corretos (leads, convertidos, taxa); exportação se existir |
| CT-015 | RF-015 | Validar gerenciamento de leads (CPL) | 1) Criar lead 2) Atribuir a empresa 3) Alterar status | Lead visível no painel; permissões respeitadas |
| CT-016 | RF-016 | Validar gerenciamento de planos e usuários | 1) Criar plano 2) Suspender e restaurar usuário | Regras aplicadas; notificações disparadas |
| CT-017 | RF-017 | Validar cálculo de cobertura geográfica | 1) Executar cálculo para endereço 2) Conferir lista | Empresas dentro do endereço identificadas corretamente |
| CT-018 | RF-018 | Validar envio de proposta detalhada | 1) Preencher formulário completo (anexos?) 2) Enviar | Proposta salva; anexos validados; cliente pode visualizar/baixar |
| CT-019 | RF-019 | Validar comparação com dados inválidos | 1) Incluir proposta com valor negativo 2) Tentar comparar | Erro validado; comparação não é executada |
