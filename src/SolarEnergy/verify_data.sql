-- Script para verificar e corrigir possíveis problemas de dados
-- Execute este script se ainda houver problemas

-- 1. Verificar se há mensagens órfãs (sem Quote correspondente)
SELECT 'Mensagens órfãs:' as Verificacao, COUNT(*) as Total
FROM QuoteMessages qm
LEFT JOIN Quotes q ON qm.QuoteId = q.QuoteId
WHERE q.QuoteId IS NULL;

-- 2. Verificar se há mensagens com SenderId inválido
SELECT 'Mensagens com SenderId inválido:' as Verificacao, COUNT(*) as Total
FROM QuoteMessages qm
LEFT JOIN AspNetUsers u ON qm.SenderId = u.Id
WHERE u.Id IS NULL;

-- 3. Verificar estrutura da tabela QuoteMessages
SELECT 'Estrutura QuoteMessages:' as Info
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE, COLUMN_DEFAULT
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'QuoteMessages'
ORDER BY ORDINAL_POSITION;

-- 4. Limpar mensagens órfãs (se existirem)
-- DELETE FROM QuoteMessages 
-- WHERE QuoteId NOT IN (SELECT QuoteId FROM Quotes);

-- 5. Verificar contagem total de dados
SELECT 'Quotes:' as Tabela, COUNT(*) as Total FROM Quotes
UNION ALL
SELECT 'QuoteMessages:' as Tabela, COUNT(*) as Total FROM QuoteMessages
UNION ALL
SELECT 'Proposals:' as Tabela, COUNT(*) as Total FROM Proposals;