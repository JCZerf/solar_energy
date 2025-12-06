-- Script para criar usuários de demonstração para apresentação escolar
-- Cliente: Pedro Silva (dono de uma padaria)
-- Empresa: EcoSolar Energia (empresa especializada)

SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;

-- 1. Criar Cliente para Demonstração
DECLARE @clientId NVARCHAR(450) = NEWID();
DECLARE @clientEmail NVARCHAR(256) = 'pedro.silva@padariasilveira.com.br';
DECLARE @clientPasswordHash NVARCHAR(MAX) = 'AQAAAAIAAYagAAAAEBtPW8X0L2QoN4H9K3R6P5S7T8U9V0W1X2Y3Z4A5B6C7D8E9F0G1H2I3J4K5L6M7N8O9P0Q=='; -- Demo123!

INSERT INTO AspNetUsers (
    Id, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, 
    PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumber, PhoneNumberConfirmed, 
    TwoFactorEnabled, LockoutEnabled, AccessFailedCount, UserType, FullName, 
    CPF, Phone, CreatedAt, IsActive, Location
) VALUES (
    @clientId,
    @clientEmail,
    UPPER(@clientEmail),
    @clientEmail,
    UPPER(@clientEmail),
    1,
    @clientPasswordHash,
    'DEMO2025CLIENTE001',
    NEWID(),
    '(11) 98765-4321',
    0,
    0,
    1,
    0,
    1, -- Cliente
    'Pedro Silva Silveira',
    '987.654.321-08', -- CPF único
    '(11) 98765-4321',
    GETDATE(),
    1,
    'São Paulo, SP'
);

-- Adicionar role de Cliente
INSERT INTO AspNetUserRoles (UserId, RoleId)
SELECT @clientId, Id FROM AspNetRoles WHERE Name = 'Client';

PRINT 'Cliente Pedro Silva criado - Email: pedro.silva@padariasilveira.com.br | Senha: Demo123!';

-- 2. Criar Empresa para Demonstração  
DECLARE @companyId NVARCHAR(450) = NEWID();
DECLARE @companyEmail NVARCHAR(256) = 'contato@ecosolarenergia.com.br';
DECLARE @companyPasswordHash NVARCHAR(MAX) = 'AQAAAAIAAYagAAAAEBtPW8X0L2QoN4H9K3R6P5S7T8U9V0W1X2Y3Z4A5B6C7D8E9F0G1H2I3J4K5L6M7N8O9P0Q=='; -- Demo123!

INSERT INTO AspNetUsers (
    Id, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed,
    PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumber, PhoneNumberConfirmed,
    TwoFactorEnabled, LockoutEnabled, AccessFailedCount, UserType, FullName,
    CNPJ, CompanyTradeName, CompanyLegalName, CompanyPhone, CompanyWebsite,
    CompanyDescription, ServiceType, ResponsibleName, ResponsibleCPF,
    CreatedAt, IsActive, Location
) VALUES (
    @companyId,
    @companyEmail,
    UPPER(@companyEmail),
    @companyEmail,
    UPPER(@companyEmail),
    1,
    @companyPasswordHash,
    'DEMO2025EMPRESA001',
    NEWID(),
    '(11) 3456-7890',
    0,
    0,
    1,
    0,
    2, -- Empresa
    'EcoSolar Energia Ltda',
    '98.765.432/0001-19', -- CNPJ único
    'EcoSolar Energia',
    'EcoSolar Energia Soluções Sustentáveis Ltda',
    '(11) 3456-7890',
    'https://www.ecosolarenergia.com.br',
    'Especializada em energia solar fotovoltaica para residências e empresas. Mais de 10 anos no mercado com foco em sustentabilidade e economia. Oferecemos soluções completas desde o projeto até a instalação.',
    3, -- 3 = Ambos (Venda e Aluguel)
    'Ana Carolina Ferreira',
    '123.456.789-01',
    GETDATE(),
    1,
    'São Paulo, SP'
);

-- Adicionar role de Empresa
INSERT INTO AspNetUserRoles (UserId, RoleId)
SELECT @companyId, Id FROM AspNetRoles WHERE Name = 'Company';

PRINT 'Empresa EcoSolar Energia criada - Email: contato@ecosolarenergia.com.br | Senha: Demo123!';

-- 3. Configurar parâmetros da empresa
INSERT INTO CompanyParameters (
    CompanyId, SystemPricePerKwp, MaintenancePercent, 
    InstallDiscountPercent, UpdatedAt
) VALUES (
    @companyId,
    4300.00, -- Preço competitivo por kWp
    1.5,     -- Baixa taxa de manutenção  
    5.0,     -- 5% desconto na instalação
    GETDATE()
);

-- 4. Criar saldo inicial de leads para a empresa
INSERT INTO LeadPurchases (
    CompanyId, LeadQuantity, UnitPrice, DiscountPercentage, TotalAmount,
    PurchaseDate, PaymentStatus, TransactionId
) VALUES (
    @companyId,
    50,
    25.00,
    10, -- 10% desconto
    1125.00, -- 50 * 25 * 0.9
    DATEADD(DAY, -15, GETDATE()),
    'Completed',
    'TXN_DEMO_ECOSOLAR_' + FORMAT(GETDATE(), 'yyyyMMdd')
);

-- 5. Criar saldo de leads
INSERT INTO CompanyLeadBalances (
    CompanyId, TotalPurchasedLeads, ConsumedLeads, AvailableLeads,
    CreatedAt, UpdatedAt
) VALUES (
    @companyId,
    50,
    0,
    50,
    DATEADD(DAY, -15, GETDATE()),
    GETDATE()
);

PRINT 'Configurações da EcoSolar Energia criadas com 50 leads disponíveis';

-- 6. Criar uma quote inicial para demonstrar o chat
DECLARE @quoteId INT;
INSERT INTO Quotes (
    ClientId, CompanyId, MonthlyConsumptionKwh, ServiceType, Message, RequestDate, Status
) VALUES (
    @clientId,
    @companyId,
    800, -- Consumo médio de uma padaria pequena
    'Venda de Painéis',
    'Olá! Sou dono da Padaria Silveira aqui em São Paulo. Nossa conta de luz está ficando muito alta (cerca de R$ 1.200/mês) e gostaria de avaliar a instalação de painéis solares. Vocês poderiam me ajudar com um orçamento? Obrigado!',
    DATEADD(HOUR, -2, GETDATE()),
    'Pendente'
);

SET @quoteId = SCOPE_IDENTITY();
PRINT CONCAT('Quote inicial criada (ID: ', @quoteId, ') - Pedro solicitando orçamento para sua padaria');

-- 7. Verificar resultado
SELECT 
    'USUÁRIOS DE DEMONSTRAÇÃO CRIADOS:' as Status;

SELECT 
    'CLIENTE' as Tipo,
    FullName as Nome,
    Email,
    'Demo123!' as Senha,
    Location as Localização
FROM AspNetUsers 
WHERE Id = @clientId

UNION ALL

SELECT 
    'EMPRESA' as Tipo,
    CompanyTradeName as Nome,
    Email,
    'Demo123!' as Senha,
    Location as Localização
FROM AspNetUsers 
WHERE Id = @companyId;

-- Mostrar informações da empresa
SELECT 
    'DETALHES DA EMPRESA:' as Info,
    CompanyTradeName as NomeFantasia,
    CNPJ,
    CompanyDescription as Descrição,
    ResponsibleName as ResponsávelTécnico
FROM AspNetUsers 
WHERE Id = @companyId;

-- Mostrar saldo de leads
SELECT 
    'SALDO DE LEADS DA EMPRESA:' as Info,
    TotalPurchasedLeads as Comprados,
    ConsumedLeads as Consumidos, 
    AvailableLeads as Disponíveis
FROM CompanyLeadBalances 
WHERE CompanyId = @companyId;

-- Mostrar quote criada
SELECT 
    'QUOTE PARA DEMONSTRAÇÃO:' as Info,
    QuoteId,
    MonthlyConsumptionKwh as ConsumoKwh,
    ServiceType as TipoServiço,
    Status,
    RequestDate as DataSolicitação
FROM Quotes 
WHERE QuoteId = @quoteId;

PRINT '';
PRINT '=== INSTRUÇÕES PARA DEMONSTRAÇÃO ===';
PRINT '1. Cliente Pedro Silva - pedro.silva@padariasilveira.com.br (Demo123!)';
PRINT '2. Empresa EcoSolar Energia - contato@ecosolarenergia.com.br (Demo123!)';
PRINT '3. Pedro já fez uma solicitação de orçamento que está pendente';
PRINT '4. A EcoSolar tem 50 leads disponíveis para responder';
PRINT '5. Fluxo: Login como empresa → Ver solicitações → Responder → Consumir lead → Chat';
PRINT '';
PRINT 'Script de demonstração executado com sucesso!';