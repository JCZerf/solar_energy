-- Script para criar avaliações realistas para as empresas
-- Baseado nas quotes que têm resposta da empresa

-- Verificar estado atual
PRINT 'ESTADO ATUAL DAS AVALIAÇÕES:';
SELECT 
    u.CompanyTradeName,
    COUNT(cr.Id) as AvaliacoesRecebidas,
    AVG(CAST(cr.Rating as FLOAT)) as MediaAvaliacao
FROM AspNetUsers u
LEFT JOIN CompanyReviews cr ON u.Id = cr.CompanyId
WHERE u.UserType = 2
GROUP BY u.CompanyTradeName
ORDER BY u.CompanyTradeName;

-- Comentários realistas para avaliações
DECLARE @comentarios_5_estrelas TABLE (Comentario NVARCHAR(500));
INSERT INTO @comentarios_5_estrelas VALUES
('Excelente empresa! A instalação foi perfeita e a equipe muito profissional. Super recomendo!'),
('Atendimento excepcional desde o primeiro contato. Os painéis estão funcionando perfeitamente!'),
('Superou todas as expectativas. Instalação rápida e sistema funcionando muito bem!'),
('Equipe técnica muito competente. Explicaram tudo detalhadamente. Estou muito satisfeito!'),
('Melhor investimento que fiz! A economia na conta de luz já é visível. Empresa séria e confiável!'),
('Processo todo muito transparente. Cumpriram todos os prazos. Recomendo de olhos fechados!'),
('Instalação impecável e suporte técnico excelente. Estou economizando muito na energia!');

DECLARE @comentarios_4_estrelas TABLE (Comentario NVARCHAR(500));
INSERT INTO @comentarios_4_estrelas VALUES
('Muito boa empresa. Pequenos atrasos na instalação, mas resultado final excelente!'),
('Atendimento bom, preço justo. Sistema funcionando bem. Recomendo!'),
('Instalação bem feita, equipe educada. Apenas a comunicação poderia ser melhor.'),
('Boa empresa, sistema de qualidade. Alguns detalhes de acabamento poderiam ser melhores.'),
('Serviço de qualidade, mas o prazo foi um pouco maior que o prometido. No geral, satisfeito!'),
('Bom custo-benefício. A instalação foi profissional e estou economizando como esperado.');

DECLARE @comentarios_3_estrelas TABLE (Comentario NVARCHAR(500));
INSERT INTO @comentarios_3_estrelas VALUES
('Serviço ok, mas demorou mais que o esperado. Sistema funcionando normalmente.'),
('Atendimento razoável. Instalação foi feita corretamente, mas faltou proatividade.'),
('Preço bom, mas comunicação deixou a desejar. Sistema está funcionando bem.'),
('Instalação adequada, mas tiveram alguns problemas de agenda. No final deu certo.');

DECLARE @comentarios_2_estrelas TABLE (Comentario NVARCHAR(500));
INSERT INTO @comentarios_2_estrelas VALUES
('Instalação demorou muito e tivemos alguns problemas com documentação.'),
('Atendimento deixou a desejar. Sistema funcionando, mas processo foi complicado.');

DECLARE @comentarios_1_estrela TABLE (Comentario NVARCHAR(500));
INSERT INTO @comentarios_1_estrela VALUES
('Muitos problemas durante a instalação. Demora excessiva e falta de comunicação.');

-- Criar avaliações para quotes que têm resposta da empresa
DECLARE @quoteId INT, @companyId NVARCHAR(450), @clientId NVARCHAR(450), @responseDate DATETIME2;
DECLARE @rating INT, @comentario NVARCHAR(500);
DECLARE @contadorAvaliacoes INT = 0;

DECLARE quote_cursor CURSOR FOR
SELECT QuoteId, CompanyId, ClientId, CompanyResponseDate
FROM Quotes 
WHERE CompanyResponseDate IS NOT NULL 
  AND NOT EXISTS (SELECT 1 FROM CompanyReviews WHERE CompanyId = Quotes.CompanyId AND ReviewerId = Quotes.ClientId)
ORDER BY CompanyResponseDate;

OPEN quote_cursor;
FETCH NEXT FROM quote_cursor INTO @quoteId, @companyId, @clientId, @responseDate;

WHILE @@FETCH_STATUS = 0
BEGIN
    -- 85% chance de ter avaliação (para simular que nem todo cliente avalia)
    IF ABS(CHECKSUM(NEWID())) % 100 < 85
    BEGIN
        -- Gerar rating realista (maioria positiva)
        DECLARE @sorteio INT = ABS(CHECKSUM(NEWID())) % 100;
        
        SET @rating = CASE 
            WHEN @sorteio < 50 THEN 5  -- 50% nota 5
            WHEN @sorteio < 75 THEN 4  -- 25% nota 4
            WHEN @sorteio < 88 THEN 3  -- 13% nota 3
            WHEN @sorteio < 96 THEN 2  -- 8% nota 2
            ELSE 1                     -- 4% nota 1
        END;
        
        -- Selecionar comentário baseado na nota
        IF @rating = 5
            SELECT TOP 1 @comentario = Comentario FROM @comentarios_5_estrelas ORDER BY NEWID();
        ELSE IF @rating = 4
            SELECT TOP 1 @comentario = Comentario FROM @comentarios_4_estrelas ORDER BY NEWID();
        ELSE IF @rating = 3
            SELECT TOP 1 @comentario = Comentario FROM @comentarios_3_estrelas ORDER BY NEWID();
        ELSE IF @rating = 2
            SELECT TOP 1 @comentario = Comentario FROM @comentarios_2_estrelas ORDER BY NEWID();
        ELSE
            SELECT TOP 1 @comentario = Comentario FROM @comentarios_1_estrela ORDER BY NEWID();
        
        -- Criar a avaliação
        INSERT INTO CompanyReviews (CompanyId, ReviewerId, Rating, Comment, CreatedAt, UpdatedAt)
        VALUES (
            @companyId,
            @clientId,
            @rating,
            @comentario,
            DATEADD(DAY, ABS(CHECKSUM(NEWID())) % 30 + 7, @responseDate), -- Entre 7-37 dias após a resposta
            DATEADD(DAY, ABS(CHECKSUM(NEWID())) % 30 + 7, @responseDate) -- Mesma data de criação
        );
        
        SET @contadorAvaliacoes = @contadorAvaliacoes + 1;
    END
    
    FETCH NEXT FROM quote_cursor INTO @quoteId, @companyId, @clientId, @responseDate;
END;

CLOSE quote_cursor;
DEALLOCATE quote_cursor;

PRINT CONCAT(@contadorAvaliacoes, ' avaliações criadas com sucesso!');

-- Verificar resultado final
PRINT '';
PRINT 'RESULTADO FINAL DAS AVALIAÇÕES:';
SELECT 
    u.CompanyTradeName as Empresa,
    COUNT(cr.Id) as TotalAvaliacoes,
    ROUND(AVG(CAST(cr.Rating as FLOAT)), 2) as MediaAvaliacao,
    COUNT(CASE WHEN cr.Rating = 5 THEN 1 END) as Nota5,
    COUNT(CASE WHEN cr.Rating = 4 THEN 1 END) as Nota4,
    COUNT(CASE WHEN cr.Rating = 3 THEN 1 END) as Nota3,
    COUNT(CASE WHEN cr.Rating = 2 THEN 1 END) as Nota2,
    COUNT(CASE WHEN cr.Rating = 1 THEN 1 END) as Nota1
FROM AspNetUsers u
LEFT JOIN CompanyReviews cr ON u.Id = cr.CompanyId
WHERE u.UserType = 2
GROUP BY u.CompanyTradeName
ORDER BY MediaAvaliacao DESC, TotalAvaliacoes DESC;

PRINT 'Script de criação de avaliações concluído!';