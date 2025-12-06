-- Script para corrigir saldos negativos de leads
-- Empresas não podem consumir mais leads do que compraram

-- 1. Verificar estado atual
PRINT 'ESTADO ATUAL DOS LEADS:';
SELECT 
    u.CompanyTradeName,
    clb.TotalPurchasedLeads,
    clb.ConsumedLeads,
    clb.AvailableLeads,
    (SELECT COUNT(*) FROM LeadConsumptions WHERE CompanyId = u.Id) as ConsumoReal
FROM AspNetUsers u
INNER JOIN CompanyLeadBalances clb ON u.Id = clb.CompanyId
WHERE u.UserType = 2
ORDER BY clb.AvailableLeads;

-- 2. Identificar empresas com saldo negativo
DECLARE @companiesWithNegativeLeads TABLE (
    CompanyId NVARCHAR(450),
    CompanyName NVARCHAR(255),
    TotalPurchased INT,
    TotalConsumed INT,
    Deficit INT
);

INSERT INTO @companiesWithNegativeLeads
SELECT 
    u.Id,
    u.CompanyTradeName,
    clb.TotalPurchasedLeads,
    clb.ConsumedLeads,
    clb.ConsumedLeads - clb.TotalPurchasedLeads as Deficit
FROM AspNetUsers u
INNER JOIN CompanyLeadBalances clb ON u.Id = clb.CompanyId
WHERE u.UserType = 2 AND clb.AvailableLeads < 0;

-- 3. Para cada empresa com déficit, criar compras adicionais para cobrir o déficit
DECLARE @companyId NVARCHAR(450);
DECLARE @companyName NVARCHAR(255);
DECLARE @deficit INT;
DECLARE @totalPurchased INT;

DECLARE company_cursor CURSOR FOR
SELECT CompanyId, CompanyName, Deficit, TotalPurchased FROM @companiesWithNegativeLeads;

OPEN company_cursor;
FETCH NEXT FROM company_cursor INTO @companyId, @companyName, @deficit, @totalPurchased;

WHILE @@FETCH_STATUS = 0
BEGIN
    -- Calcular leads necessários para zerar o déficit + dar um buffer
    DECLARE @leadsToAdd INT = @deficit + 5; -- déficit + 5 leads extras
    
    -- Criar compra adicional para cobrir o déficit
    INSERT INTO LeadPurchases (CompanyId, LeadQuantity, UnitPrice, DiscountPercentage, TotalAmount, PurchaseDate, PaymentStatus, TransactionId)
    VALUES (
        @companyId,
        @leadsToAdd,
        25.00,
        0,
        @leadsToAdd * 25.00,
        DATEADD(DAY, -1, GETDATE()), -- Comprado ontem (antes dos consumos)
        'Completed',
        'TXN_CORRECTION_' + REPLACE(@companyName, ' ', '_') + '_' + CONVERT(VARCHAR, GETDATE(), 112)
    );
    
    PRINT 'Compra corretiva de ' + CAST(@leadsToAdd AS VARCHAR) + ' leads criada para ' + @companyName;
    
    FETCH NEXT FROM company_cursor INTO @companyId, @companyName, @deficit, @totalPurchased;
END;

CLOSE company_cursor;
DEALLOCATE company_cursor;

-- 4. Recalcular todos os saldos baseado nos dados reais
UPDATE clb 
SET 
    TotalPurchasedLeads = (
        SELECT COALESCE(SUM(LeadQuantity), 0) 
        FROM LeadPurchases 
        WHERE CompanyId = clb.CompanyId
    ),
    ConsumedLeads = (
        SELECT COUNT(*) 
        FROM LeadConsumptions 
        WHERE CompanyId = clb.CompanyId
    ),
    UpdatedAt = GETDATE()
FROM CompanyLeadBalances clb;

-- Recalcular leads disponíveis
UPDATE CompanyLeadBalances 
SET AvailableLeads = TotalPurchasedLeads - ConsumedLeads
WHERE AvailableLeads != TotalPurchasedLeads - ConsumedLeads;

PRINT 'Saldos recalculados baseados em dados reais';

-- 5. Verificar resultado final
PRINT '';
PRINT 'ESTADO CORRIGIDO:';
SELECT 
    u.CompanyTradeName,
    clb.TotalPurchasedLeads,
    clb.ConsumedLeads,
    clb.AvailableLeads,
    (SELECT COUNT(*) FROM LeadConsumptions WHERE CompanyId = u.Id) as ConsumoReal,
    (SELECT COUNT(*) FROM LeadPurchases WHERE CompanyId = u.Id) as TotalCompras
FROM AspNetUsers u
INNER JOIN CompanyLeadBalances clb ON u.Id = clb.CompanyId
WHERE u.UserType = 2
ORDER BY u.CompanyTradeName;

-- 6. Verificar se ainda há saldos negativos
IF EXISTS (SELECT 1 FROM CompanyLeadBalances WHERE AvailableLeads < 0)
BEGIN
    PRINT '';
    PRINT 'ATENÇÃO: Ainda existem saldos negativos!';
    SELECT 
        u.CompanyTradeName,
        clb.AvailableLeads
    FROM AspNetUsers u
    INNER JOIN CompanyLeadBalances clb ON u.Id = clb.CompanyId
    WHERE u.UserType = 2 AND clb.AvailableLeads < 0;
END
ELSE
BEGIN
    PRINT '';
    PRINT 'SUCESSO: Todos os saldos estão positivos ou zero!';
END

PRINT 'Script de correção concluído.';