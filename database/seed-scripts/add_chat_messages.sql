USE SolarEnergyDB;

-- Inserir mensagens de chat para quotes que têm resposta da empresa
DECLARE @QuoteId INT, @ClientId NVARCHAR(450), @CompanyId NVARCHAR(450), @ResponseDate DATETIME2;

-- Cursor para iterar sobre quotes com resposta
DECLARE quote_cursor CURSOR FOR
SELECT QuoteId, ClientId, CompanyId, CompanyResponseDate
FROM Quotes 
WHERE CompanyResponseDate IS NOT NULL;

OPEN quote_cursor;
FETCH NEXT FROM quote_cursor INTO @QuoteId, @ClientId, @CompanyId, @ResponseDate;

WHILE @@FETCH_STATUS = 0
BEGIN
    -- Mensagem inicial do cliente (após receber a proposta)
    INSERT INTO QuoteMessages (QuoteId, SenderId, Message, SentDate, SenderType, ReadDate)
    VALUES (
        @QuoteId,
        @ClientId,
        CASE ABS(CHECKSUM(NEWID())) % 6
            WHEN 0 THEN 'Olá! Gostaria de mais informações sobre a proposta enviada.'
            WHEN 1 THEN 'Boa tarde! Recebi a proposta. Podemos conversar sobre os detalhes?'
            WHEN 2 THEN 'Olá, tenho algumas dúvidas sobre a instalação.'
            WHEN 3 THEN 'Boa tarde! A proposta está interessante, mas preciso esclarecer alguns pontos.'
            WHEN 4 THEN 'Olá! Gostaria de entender melhor sobre a garantia e manutenção.'
            ELSE 'Boa tarde! Vocês fazem financiamento direto?'
        END,
        DATEADD(HOUR, ABS(CHECKSUM(NEWID())) % 6 + 1, @ResponseDate),
        1, -- Client
        GETDATE()
    );

    -- Resposta da empresa
    INSERT INTO QuoteMessages (QuoteId, SenderId, Message, SentDate, SenderType, ReadDate)
    VALUES (
        @QuoteId,
        @CompanyId,
        CASE ABS(CHECKSUM(NEWID())) % 6
            WHEN 0 THEN 'Olá! Claro, estou à disposição. Qual informação específica gostaria de saber?'
            WHEN 1 THEN 'Boa tarde! Fico feliz com seu interesse. Como posso ajudá-lo?'
            WHEN 2 THEN 'Olá! Estou aqui para esclarecer todas suas dúvidas. O que gostaria de saber?'
            WHEN 3 THEN 'Boa tarde! Nossa equipe está preparada para atendê-lo. Qual sua principal dúvida?'
            WHEN 4 THEN 'Olá! Agradeço o retorno. Vamos conversar sobre todos os detalhes.'
            ELSE 'Boa tarde! Será um prazer esclarecer todos os pontos da proposta.'
        END,
        DATEADD(HOUR, ABS(CHECKSUM(NEWID())) % 4 + 1, DATEADD(HOUR, ABS(CHECKSUM(NEWID())) % 6 + 1, @ResponseDate)),
        2, -- Company
        CASE WHEN ABS(CHECKSUM(NEWID())) % 10 > 3 THEN GETDATE() ELSE NULL END
    );

    -- Pergunta adicional do cliente
    INSERT INTO QuoteMessages (QuoteId, SenderId, Message, SentDate, SenderType, ReadDate)
    VALUES (
        @QuoteId,
        @ClientId,
        CASE ABS(CHECKSUM(NEWID())) % 8
            WHEN 0 THEN 'Qual seria o prazo de instalação e as formas de pagamento disponíveis?'
            WHEN 1 THEN 'A garantia cobre todos os equipamentos?'
            WHEN 2 THEN 'Vocês fazem a homologação junto à concessionária?'
            WHEN 3 THEN 'Qual o tempo médio de retorno do investimento?'
            WHEN 4 THEN 'O sistema funciona mesmo em dias nublados?'
            WHEN 5 THEN 'Preciso fazer alguma alteração no quadro elétrico?'
            WHEN 6 THEN 'Quantos painéis seriam necessários para meu consumo?'
            ELSE 'Vocês oferecem monitoramento do sistema?'
        END,
        DATEADD(HOUR, ABS(CHECKSUM(NEWID())) % 12 + 2, DATEADD(HOUR, ABS(CHECKSUM(NEWID())) % 10 + 1, @ResponseDate)),
        1, -- Client
        GETDATE()
    );

    -- Resposta detalhada da empresa
    INSERT INTO QuoteMessages (QuoteId, SenderId, Message, SentDate, SenderType, ReadDate)
    VALUES (
        @QuoteId,
        @CompanyId,
        CASE ABS(CHECKSUM(NEWID())) % 8
            WHEN 0 THEN 'O prazo de instalação é de 30 a 45 dias após aprovação. Aceitamos cartão, boleto e financiamento.'
            WHEN 1 THEN 'Sim, nossa garantia cobre 25 anos nos painéis e 12 anos no inversor. Mão de obra tem 5 anos.'
            WHEN 2 THEN 'Sim, cuidamos de todo processo de homologação sem custo adicional.'
            WHEN 3 THEN 'Com seu perfil de consumo, estimamos retorno entre 4 a 6 anos.'
            WHEN 4 THEN 'Sim! Mesmo em dias nublados o sistema produz energia, apenas com menor eficiência.'
            WHEN 5 THEN 'Geralmente não é necessário, mas nossa equipe avalia durante a visita técnica.'
            WHEN 6 THEN 'Para seu consumo, recomendamos entre 8 a 12 painéis de alta eficiência.'
            ELSE 'Sim, inclui aplicativo para monitoramento em tempo real da produção.'
        END,
        DATEADD(HOUR, ABS(CHECKSUM(NEWID())) % 6 + 1, DATEADD(HOUR, ABS(CHECKSUM(NEWID())) % 14 + 2, @ResponseDate)),
        2, -- Company
        CASE WHEN ABS(CHECKSUM(NEWID())) % 10 > 4 THEN GETDATE() ELSE NULL END
    );

    FETCH NEXT FROM quote_cursor INTO @QuoteId, @ClientId, @CompanyId, @ResponseDate;
END

CLOSE quote_cursor;
DEALLOCATE quote_cursor;

PRINT 'Mensagens de chat adicionadas com sucesso!';