USE SolarEnergyDB;

-- Script para criar conversas lógicas e sequenciais nos chats

DECLARE @QuoteId INT, @ClientId NVARCHAR(450), @CompanyId NVARCHAR(450), @ResponseDate DATETIME2;
DECLARE @ConversationIndex INT = 1;

-- Conversas pré-definidas com sequência lógica
DECLARE @Conversations TABLE (
    ConvId INT,
    MessageNum INT,
    SenderType INT, -- 1=Client, 2=Company
    Message NVARCHAR(2000)
);

-- Conversa 1: Dúvidas sobre instalação
INSERT INTO @Conversations VALUES
(1, 1, 1, 'Olá! Recebi a proposta. Tenho algumas dúvidas sobre o processo de instalação.'),
(1, 2, 2, 'Oi! Claro, estou aqui para esclarecer. Qual sua principal dúvida sobre a instalação?'),
(1, 3, 1, 'Quanto tempo demora a instalação e vocês fazem toda a homologação?'),
(1, 4, 2, 'A instalação leva de 1 a 2 dias. Sim, cuidamos de toda homologação junto à concessionária, sem custo adicional.'),
(1, 5, 1, 'Perfeito! E sobre a garantia, como funciona?'),
(1, 6, 2, 'Oferecemos 25 anos de garantia nos painéis, 12 anos no inversor e 5 anos na mão de obra.');

-- Conversa 2: Dúvidas financeiras
INSERT INTO @Conversations VALUES
(2, 1, 1, 'Boa tarde! Gostei muito da proposta. Vocês oferecem financiamento?'),
(2, 2, 2, 'Boa tarde! Sim, temos parceria com bancos para financiamento de até 120 meses.'),
(2, 3, 1, 'Qual seria a taxa de juros e qual o valor da entrada?'),
(2, 4, 2, 'Taxa a partir de 1,2% ao mês. Entrada mínima de 20% do valor total. Quer simular?'),
(2, 5, 1, 'Sim, gostaria da simulação. E aceita como entrada painéis antigos?'),
(2, 6, 2, 'Fazemos avaliação de equipamentos usados para desconto. Vou preparar a simulação.');

-- Conversa 3: Funcionamento técnico
INSERT INTO @Conversations VALUES
(3, 1, 1, 'Olá! Preciso entender melhor como funciona o sistema nos dias nublados.'),
(3, 2, 2, 'Oi! O sistema produz energia mesmo com pouca luz, mas com eficiência reduzida em dias nublados.'),
(3, 3, 1, 'E se produzir mais energia do que consumo?'),
(3, 4, 2, 'O excesso é injetado na rede e vira créditos na sua conta, válidos por 5 anos.'),
(3, 5, 1, 'Interessante! Vocês fazem monitoramento da produção?'),
(3, 6, 2, 'Sim! Incluímos app para monitorar em tempo real a geração e consumo do seu sistema.');

-- Conversa 4: Estrutura e segurança
INSERT INTO @Conversations VALUES
(4, 1, 1, 'Boa tarde! Meu telhado é antigo. Vocês fazem avaliação estrutural?'),
(4, 2, 2, 'Boa tarde! Sim, fazemos visita técnica gratuita para avaliar a estrutura do telhado.'),
(4, 3, 1, 'E se precisar de reforços na estrutura?'),
(4, 4, 2, 'Indicamos parceiros especializados. O reforço estrutural tem custo à parte.'),
(4, 5, 1, 'O sistema oferece algum risco de incêndio ou problema elétrico?'),
(4, 6, 2, 'Não! Usamos equipamentos certificados com proteções contra surtos e incêndios.');

-- Conversa 5: Manutenção
INSERT INTO @Conversations VALUES
(5, 1, 1, 'Olá! Qual tipo de manutenção o sistema solar precisa?'),
(5, 2, 2, 'Oi! A manutenção é bem simples: limpeza dos painéis e inspeção anual dos equipamentos.'),
(5, 3, 1, 'Vocês fazem essa manutenção ou preciso contratar separado?'),
(5, 4, 2, 'Oferecemos plano de manutenção opcional. Mas você pode fazer a limpeza básica mesmo.'),
(5, 5, 1, 'Como faço a limpeza dos painéis corretamente?'),
(5, 6, 2, 'Água e detergente neutro com escova macia. Evite produtos abrasivos e alta pressão.');

-- Cursor para iterar sobre quotes com resposta
DECLARE quote_cursor CURSOR FOR
SELECT QuoteId, ClientId, CompanyId, CompanyResponseDate
FROM Quotes 
WHERE CompanyResponseDate IS NOT NULL
ORDER BY QuoteId;

OPEN quote_cursor;
FETCH NEXT FROM quote_cursor INTO @QuoteId, @ClientId, @CompanyId, @ResponseDate;

WHILE @@FETCH_STATUS = 0
BEGIN
    -- Selecionar uma conversa baseada no índice
    DECLARE @ConvToUse INT = ((@ConversationIndex - 1) % 5) + 1;
    DECLARE @BaseTime DATETIME2 = DATEADD(HOUR, 2, @ResponseDate);
    
    -- Inserir todas as mensagens da conversa selecionada
    INSERT INTO QuoteMessages (QuoteId, SenderId, Message, SentDate, SenderType, ReadDate)
    SELECT 
        @QuoteId,
        CASE 
            WHEN c.SenderType = 1 THEN @ClientId 
            ELSE @CompanyId 
        END,
        c.Message,
        DATEADD(HOUR, (c.MessageNum - 1) * 2, @BaseTime), -- 2 horas entre mensagens
        c.SenderType,
        CASE 
            WHEN c.SenderType = 1 THEN GETDATE() -- Cliente sempre lê
            WHEN c.MessageNum <= 4 THEN GETDATE() -- Empresa lê primeiras 4
            ELSE NULL -- Últimas mensagens da empresa podem não estar lidas pelo cliente
        END
    FROM @Conversations c
    WHERE c.ConvId = @ConvToUse
    ORDER BY c.MessageNum;
    
    SET @ConversationIndex = @ConversationIndex + 1;
    
    FETCH NEXT FROM quote_cursor INTO @QuoteId, @ClientId, @CompanyId, @ResponseDate;
END

CLOSE quote_cursor;
DEALLOCATE quote_cursor;

PRINT 'Conversas lógicas criadas com sucesso!';