USE SolarEnergyDB;

-- Script para corrigir dados de leads e consumos

-- 1. Criar compras de leads para todas as empresas
DECLARE @CompanyId NVARCHAR(450), @CompanyName NVARCHAR(MAX);

-- Cursor para empresas
DECLARE company_cursor CURSOR FOR
SELECT Id, ISNULL(CompanyTradeName, CompanyLegalName) 
FROM AspNetUsers 
WHERE UserType = 2; -- Companies

OPEN company_cursor;
FETCH NEXT FROM company_cursor INTO @CompanyId, @CompanyName;

WHILE @@FETCH_STATUS = 0
BEGIN
    -- Verificar se já tem compras de leads
    IF NOT EXISTS (SELECT 1 FROM LeadPurchases WHERE CompanyId = @CompanyId)
    BEGIN
        -- Criar compra de 10 leads para cada empresa
        INSERT INTO LeadPurchases (CompanyId, LeadQuantity, UnitPrice, DiscountPercentage, TotalAmount, PurchaseDate, PaymentStatus, TransactionId, Notes)
        VALUES (
            @CompanyId,
            10, -- Quantidade
            14.99, -- Preço unitário
            5.00, -- 5% desconto
            (10 * 14.99 * 0.95), -- Total com desconto
            DATEADD(DAY, -ABS(CHECKSUM(NEWID())) % 30, GETDATE()), -- Data aleatória últimos 30 dias
            'Completed',
            UPPER(LEFT(NEWID(), 8)),
            'Compra inicial para desenvolvimento - ' + @CompanyName
        );
        
        PRINT 'Compra criada para empresa: ' + @CompanyName;
    END

    -- Verificar se já tem saldo
    IF NOT EXISTS (SELECT 1 FROM CompanyLeadBalances WHERE CompanyId = @CompanyId)
    BEGIN
        -- Calcular total de leads comprados
        DECLARE @TotalPurchased INT = (SELECT ISNULL(SUM(LeadQuantity), 0) FROM LeadPurchases WHERE CompanyId = @CompanyId);
        DECLARE @TotalConsumed INT = (SELECT COUNT(*) FROM LeadConsumptions WHERE CompanyId = @CompanyId);
        
        INSERT INTO CompanyLeadBalances (CompanyId, AvailableLeads, ConsumedLeads, TotalPurchasedLeads, CreatedAt, UpdatedAt)
        VALUES (
            @CompanyId,
            @TotalPurchased - @TotalConsumed, -- Disponíveis = Comprados - Consumidos
            @TotalConsumed, -- Consumidos
            @TotalPurchased, -- Total comprados
            DATEADD(DAY, -ABS(CHECKSUM(NEWID())) % 30, GETDATE()),
            GETDATE()
        );
        
        PRINT 'Saldo criado para empresa: ' + @CompanyName;
    END
    ELSE
    BEGIN
        -- Atualizar saldo existente
        DECLARE @TotalPurchased2 INT = (SELECT ISNULL(SUM(LeadQuantity), 0) FROM LeadPurchases WHERE CompanyId = @CompanyId);
        DECLARE @TotalConsumed2 INT = (SELECT COUNT(*) FROM LeadConsumptions WHERE CompanyId = @CompanyId);
        
        UPDATE CompanyLeadBalances 
        SET 
            TotalPurchasedLeads = @TotalPurchased2,
            ConsumedLeads = @TotalConsumed2,
            AvailableLeads = @TotalPurchased2 - @TotalConsumed2,
            UpdatedAt = GETDATE()
        WHERE CompanyId = @CompanyId;
        
        PRINT 'Saldo atualizado para empresa: ' + @CompanyName;
    END

    FETCH NEXT FROM company_cursor INTO @CompanyId, @CompanyName;
END

CLOSE company_cursor;
DEALLOCATE company_cursor;

-- 2. Consumir leads para todos os quotes que têm chat mas não têm consumo
INSERT INTO LeadConsumptions (CompanyId, QuoteId, ConsumedAt)
SELECT DISTINCT 
    q.CompanyId,
    q.QuoteId,
    DATEADD(HOUR, -ABS(CHECKSUM(NEWID())) % 72, MIN(qm.SentDate)) -- Consumido algumas horas antes da primeira mensagem
FROM Quotes q
INNER JOIN QuoteMessages qm ON q.QuoteId = qm.QuoteId
LEFT JOIN LeadConsumptions lc ON lc.CompanyId = q.CompanyId AND lc.QuoteId = q.QuoteId
WHERE lc.CompanyId IS NULL -- Não tem consumo ainda
GROUP BY q.CompanyId, q.QuoteId;

PRINT 'Consumos de leads criados para quotes com chat';

-- 3. Atualizar saldos após consumos
UPDATE clb 
SET 
    ConsumedLeads = (SELECT COUNT(*) FROM LeadConsumptions WHERE CompanyId = clb.CompanyId),
    AvailableLeads = clb.TotalPurchasedLeads - (SELECT COUNT(*) FROM LeadConsumptions WHERE CompanyId = clb.CompanyId),
    UpdatedAt = GETDATE()
FROM CompanyLeadBalances clb;

PRINT 'Saldos atualizados após consumos';

-- 4. Verificar resultado final
SELECT 
    u.CompanyTradeName as Empresa,
    clb.TotalPurchasedLeads as LeadsComprados,
    clb.ConsumedLeads as LeadsConsumidos, 
    clb.AvailableLeads as LeadsDisponiveis,
    (SELECT COUNT(*) FROM Quotes WHERE CompanyId = u.Id) as TotalQuotes,
    (SELECT COUNT(DISTINCT qm.QuoteId) FROM QuoteMessages qm INNER JOIN Quotes q ON qm.QuoteId = q.QuoteId WHERE q.CompanyId = u.Id) as QuotesComChat
FROM AspNetUsers u
INNER JOIN CompanyLeadBalances clb ON u.Id = clb.CompanyId
WHERE u.UserType = 2
ORDER BY u.CompanyTradeName;

PRINT 'Script concluído com sucesso!';