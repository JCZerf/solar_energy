# Especificações do Projeto

<span style="color:red">Pré-requisitos: <a href="1-Documentação de Contexto.md"> Documentação de Contexto</a></span>

Definição do problema e ideia de solução a partir da perspectiva do usuário. É composta pela definição do  diagrama de personas, histórias de usuários, requisitos funcionais e não funcionais além das restrições do projeto.

Apresente uma visão geral do que será abordado nesta parte do documento, enumerando as técnicas e/ou ferramentas utilizadas para realizar a especificações do projeto

## Personas

<img width="1920" height="1080" alt="1" src="https://github.com/user-attachments/assets/8ed2d8ee-3bb3-4501-a4d7-b90909e5ff3c" />

___

<img width="1920" height="1080" alt="2" src="https://github.com/user-attachments/assets/c85b204a-f54b-491d-afcd-5a6ddd05147e" /> 

___

<img width="1920" height="1080" alt="3" src="https://github.com/user-attachments/assets/2c5c248f-f720-4cbb-a243-4e02886bb100" />

___

<img width="1920" height="1080" alt="4" src="https://github.com/user-attachments/assets/51dc5b7d-89ac-4158-a7b4-941787ab5ddc" />

___

<img width="1920" height="1080" alt="5" src="https://github.com/user-attachments/assets/5f37989c-8e08-45f7-8d5c-b52138e9037e" />

---

## Histórias de Usuários

Com base na análise das personas forma identificadas as seguintes histórias de usuários:

|EU COMO... `PERSONA`| QUERO/PRECISO ... `FUNCIONALIDADE` |PARA ... `MOTIVO/VALOR`                 |
|--------------------|------------------------------------|----------------------------------------|
| Mariana | Acessar informações claras sobre aluguel de energia solar| Entender os benefícios e escolher a opção que caiba no meu orçamento|
| Mariana | Encontrar empresas confiáveis de forma rápida |Contratar o serviço sem correr riscos ou perder tempo|
| Carlos | Visualizar de forma clara e comparativa as diferenças entre aluguel e instalação de energia solar| Entender qual opção traz o melhor equilíbrio entre economia e impacto ambiental
| Carlos | Encontrar empresas que atuem na minha região e ofereçam energia limpa de forma transparente | Poder contratar um serviço sustentável com confiança e praticidade
| João | Visualizar de forma clara a economia e o tempo de retorno de uma solução de energia solar | Decidir se vale mais a pena alugar a energia ou parcelar a instalação
| João | Me conectar rapidamente apenas com empresas confiáveis | Contratar energia solar sem gastar tempo ou correr riscos de problemas futuros |
| Lucas | Receber apenas leads qualificados e realmente interessados | focar meu tempo e energia em oportunidades que têm chance real de fechamento |
| Lucas| Acessar um painel que mostre em tempo real os resultados do marketing | Acompanhar leads, custos por contato e taxas de conversão, otimizando meus investimentos |
| Helena | Receber apenas leads qualificados e realmente interessados | Poder focar meu tempo e energia em oportunidades que têm chance real de fechamento |
| Helena | Assinar pacotes de leads com possibilidade de desconto e acompanhar resultados | Otimizar investimentos e planejar a expansão da base de clientes para outras regiões de forma previsível

## Requisitos

As tabelas que se seguem apresentam os requisitos funcionais e não funcionais que detalham o escopo do projeto.

### Requisitos Funcionais

|ID    | Descrição do Requisito  | Prioridade |
|------|-----------------------------------------|----|
|RF-001| A aplicação deve permitir que o usuário avalie uma agência de intercâmbio com base na sua experiência| ALTA | 
|RF-002| A aplicação deve permitir que o usuário inclua comentários ao fazer uma avaliação de uma agência de intercâmbio    | ALTA |
|RF-003| A aplicação deve permitir que o usuário consulte todas as agências de intercâmbio cadastradas ordenando-as com base em suas notas | ALTA |

### Requisitos não Funcionais

|ID     | Descrição do Requisito  |Prioridade |
|-------|-------------------------|----|
|RNF-001| A aplicação deve ser responsiva | MÉDIA | 
|RNF-002| A aplicação deve processar requisições do usuário em no máximo 3s |  BAIXA | 

Com base nas Histórias de Usuário, enumere os requisitos da sua solução. Classifique esses requisitos em dois grupos:

- [Requisitos Funcionais
 (RF)](https://pt.wikipedia.org/wiki/Requisito_funcional):
 correspondem a uma funcionalidade que deve estar presente na
  plataforma (ex: cadastro de usuário).
- [Requisitos Não Funcionais
  (RNF)](https://pt.wikipedia.org/wiki/Requisito_n%C3%A3o_funcional):
  correspondem a uma característica técnica, seja de usabilidade,
  desempenho, confiabilidade, segurança ou outro (ex: suporte a
  dispositivos iOS e Android).
Lembre-se que cada requisito deve corresponder à uma e somente uma
característica alvo da sua solução. Além disso, certifique-se de que
todos os aspectos capturados nas Histórias de Usuário foram cobertos.

## Restrições

O projeto está restrito pelos itens apresentados na tabela a seguir.

|ID| Restrição                                             |
|--|-------------------------------------------------------|
|01| O projeto deverá ser entregue até o final do semestre |
|02| Não pode ser desenvolvido um módulo de backend        |


Enumere as restrições à sua solução. Lembre-se de que as restrições geralmente limitam a solução candidata.

> **Links Úteis**:
> - [O que são Requisitos Funcionais e Requisitos Não Funcionais?](https://codificar.com.br/requisitos-funcionais-nao-funcionais/)
> - [O que são requisitos funcionais e requisitos não funcionais?](https://analisederequisitos.com.br/requisitos-funcionais-e-requisitos-nao-funcionais-o-que-sao/)

## Diagrama de Casos de Uso

@startuml
left to right direction

actor Cliente
actor "Empresa de\nEnergia Solar" as Empresa
actor "Administrador" as Admin
actor "Mapas/Geolocalização" as Mapas

rectangle "Plataforma Energia Solar" {
  (Pesquisar empresas) as Pesq
  (Visualizar perfil) as Perfil
  (Solicitar orçamento) as Orc
  (Comparar orçamentos) as Comparar
  (Aceitar proposta) as Aceitar
  (Avaliar empresa) as Avaliar

  (Cadastro/Perfil da empresa) as CadEmp
  (Definir área de atendimento) as Area
  (Responder solicitações) as Responder
  (Enviar proposta) as Proposta
  (Atualizar status do projeto) as Status

  (Verificar documentos) as Verificar
  (Moderar avaliações) as Moderar

  (Geocodificar/Calcular cobertura) as Geo
}

' Cliente
Cliente --> Pesq
Cliente --> Perfil
Cliente --> Orc
Cliente --> Comparar
Cliente --> Aceitar
Cliente --> Avaliar

' Empresa
Empresa --> CadEmp
Empresa --> Area
Empresa --> Responder
Empresa --> Proposta
Empresa --> Status

' Admin
Admin --> Verificar
Admin --> Moderar

' Sistema externo
Mapas --> Geo

' Relações principais
Pesq .> Geo : <<include>>
Comparar .> Perfil : <<include>>

@enduml


> **Links Úteis**:
> - [Criando Casos de Uso](https://www.ibm.com/docs/pt-br/elm/6.0?topic=requirements-creating-use-cases)
> - [Como Criar Diagrama de Caso de Uso: Tutorial Passo a Passo](https://gitmind.com/pt/fazer-diagrama-de-caso-uso.html/)
> - [Lucidchart](https://www.lucidchart.com/)
> - [Astah](https://astah.net/)
> - [Diagrams](https://app.diagrams.net/)
