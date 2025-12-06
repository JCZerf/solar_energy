using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SolarEnergy.Data;
using SolarEnergy.Models;

namespace SolarEnergy.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var loggerFactory = scope.ServiceProvider.GetRequiredService<ILoggerFactory>();
            var logger = loggerFactory.CreateLogger("DbSeeder");

            try
            {
                // Aplicar migrations
                await context.Database.MigrateAsync();
                logger.LogInformation("Migrations aplicadas com sucesso");

                // Criar roles
                await CreateRoles(roleManager, logger);

                // Criar usuários
                await CreateUsers(userManager, logger);

                // Criar dados de seed
                await CreateSeedData(context, userManager, logger);

                logger.LogInformation("Seed de dados concluído com sucesso");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erro durante o seed de dados");
                throw;
            }
        }

        private static async Task CreateRoles(RoleManager<IdentityRole> roleManager, ILogger logger)
        {
            string[] roles = { "Admin", "Company", "Client" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                    logger.LogInformation($"Role {role} criada");
                }
            }
        }

        private static async Task CreateUsers(UserManager<ApplicationUser> userManager, ILogger logger)
        {
            // Admin
            await CreateUserIfNotExists(userManager, logger, new ApplicationUser
            {
                UserName = "admin@solarenergy.local",
                Email = "admin@solarenergy.local",
                FullName = "Administrador Sistema",
                UserType = UserType.Administrator,
                EmailConfirmed = true,
                Location = "São Paulo, SP",
                CreatedAt = DateTime.Now.AddMonths(-6)
            }, "Admin123!", "Admin");

            // Empresas
            await CreateCompany(userManager, logger, 
                "solarpro@empresa.local", 
                "SolarPro Tecnologia Ltda", 
                "SolarPro", 
                "12.345.678/0001-90",
                "São Paulo, SP",
                "Especializada em sistemas fotovoltaicos residenciais e comerciais com mais de 10 anos de experiência.",
                SolarServiceType.Both);

            await CreateCompany(userManager, logger, 
                "suntech@empresa.local", 
                "SunTech Energy Solutions S.A.", 
                "SunTech Energy", 
                "98.765.432/0001-10",
                "Rio de Janeiro, RJ",
                "Líder em soluções de energia solar no Rio de Janeiro, atendemos todo o estado com excelência.",
                SolarServiceType.PanelSales);

            await CreateCompany(userManager, logger, 
                "greenenergy@empresa.local", 
                "Green Energy Sustentável Ltda", 
                "Green Energy", 
                "45.678.901/0001-23",
                "Belo Horizonte, MG",
                "Empresa mineira focada em energia limpa e sustentável para residências e empresas.",
                SolarServiceType.EnergyRental);

            // Clientes
            await CreateClient(userManager, logger,
                "joao.silva@cliente.local",
                "João Silva Santos",
                "123.456.789-01",
                "São Paulo, SP");

            await CreateClient(userManager, logger,
                "maria.santos@cliente.local",
                "Maria Santos Oliveira",
                "234.567.890-12",
                "Rio de Janeiro, RJ");

            await CreateClient(userManager, logger,
                "carlos.oliveira@cliente.local",
                "Carlos Oliveira Lima",
                "345.678.901-23",
                "Belo Horizonte, MG");

            await CreateClient(userManager, logger,
                "ana.costa@cliente.local",
                "Ana Costa Pereira",
                "456.789.012-34",
                "Curitiba, PR");

            await CreateClient(userManager, logger,
                "pedro.almeida@cliente.local",
                "Pedro Almeida Souza",
                "567.890.123-45",
                "Porto Alegre, RS");

            await CreateClient(userManager, logger,
                "juliana.ferreira@cliente.local",
                "Juliana Ferreira Costa",
                "678.901.234-56",
                "Salvador, BA");

            await CreateClient(userManager, logger,
                "roberto.martins@cliente.local",
                "Roberto Martins Silva",
                "789.012.345-67",
                "Fortaleza, CE");
        }

        private static async Task CreateUserIfNotExists(UserManager<ApplicationUser> userManager, ILogger logger,
            ApplicationUser user, string password, string role)
        {
            var existingUser = await userManager.FindByEmailAsync(user.Email!);
            if (existingUser == null)
            {
                var result = await userManager.CreateAsync(user, password);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, role);
                    logger.LogInformation($"Usuário {user.Email} criado com role {role}");
                }
                else
                {
                    logger.LogError($"Erro ao criar usuário {user.Email}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }
            }
        }

        private static async Task CreateCompany(UserManager<ApplicationUser> userManager, ILogger logger,
            string email, string legalName, string tradeName, string cnpj, string location, string description, SolarServiceType serviceType)
        {
            await CreateUserIfNotExists(userManager, logger, new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = tradeName,
                UserType = UserType.Company,
                EmailConfirmed = true,
                CompanyLegalName = legalName,
                CompanyTradeName = tradeName,
                CNPJ = cnpj,
                Location = location,
                CompanyDescription = description,
                ServiceType = serviceType,
                CompanyPhone = "(11) 9999-8888",
                CompanyWebsite = $"https://{tradeName.ToLower().Replace(" ", "")}.com.br",
                CreatedAt = DateTime.Now.AddMonths(-3),
                ResponsibleName = "Diretor Comercial",
                ResponsibleCPF = "111.222.333-44"
            }, "Solar123!", "Company");
        }

        private static async Task CreateClient(UserManager<ApplicationUser> userManager, ILogger logger,
            string email, string fullName, string cpf, string location)
        {
            await CreateUserIfNotExists(userManager, logger, new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = fullName,
                UserType = UserType.Client,
                EmailConfirmed = true,
                CPF = cpf,
                Location = location,
                Phone = "(11) 9999-7777",
                CreatedAt = DateTime.Now.AddMonths(-2)
            }, "Cliente123!", "Client");
        }

        private static async Task CreateSeedData(ApplicationDbContext context, UserManager<ApplicationUser> userManager, ILogger logger)
        {
            // Obter usuários para criar relacionamentos
            var companies = await userManager.GetUsersInRoleAsync("Company");
            var clients = await userManager.GetUsersInRoleAsync("Client");

            if (!companies.Any() || !clients.Any())
            {
                logger.LogWarning("Não há empresas ou clientes suficientes para criar dados de seed");
                return;
            }

            // Criar parâmetros das empresas
            await CreateCompanyParameters(context, companies, logger);

            // Criar orçamentos e propostas
            await CreateQuotesAndProposals(context, companies, clients, logger);

            // Criar avaliações
            await CreateReviews(context, companies, clients, logger);

            // Criar leads e saldo
            await CreateLeadsAndBalance(context, companies, clients, logger);

            // Criar mensagens de chat
            await CreateChatMessages(context, logger);

            await context.SaveChangesAsync();
            logger.LogInformation("Dados de seed criados com sucesso");
        }

        private static async Task CreateCompanyParameters(ApplicationDbContext context, IList<ApplicationUser> companies, ILogger logger)
        {
            foreach (var company in companies)
            {
                if (!context.CompanyParameters.Any(cp => cp.CompanyId == company.Id))
                {
                    context.CompanyParameters.Add(new CompanyParameters
                    {
                        CompanyId = company.Id,
                        SystemPricePerKwp = company.CompanyTradeName switch
                        {
                            "SolarPro" => 4500m,
                            "SunTech Energy" => 4800m,
                            "Green Energy" => 4200m,
                            _ => 4500m
                        },
                        MaintenancePercent = 2m,
                        InstallDiscountPercent = company.CompanyTradeName switch
                        {
                            "SolarPro" => 10m,
                            "SunTech Energy" => 8m,
                            "Green Energy" => 12m,
                            _ => 10m
                        },
                        RentalFactorPercent = company.CompanyTradeName switch
                        {
                            "SolarPro" => 85m,
                            "SunTech Energy" => 80m,
                            "Green Energy" => 90m,
                            _ => 85m
                        },
                        RentalMinMonthly = company.CompanyTradeName switch
                        {
                            "SolarPro" => 150m,
                            "SunTech Energy" => 200m,
                            "Green Energy" => 120m,
                            _ => 150m
                        },
                        RentalSetupPerKwp = company.CompanyTradeName switch
                        {
                            "SolarPro" => 300m,
                            "SunTech Energy" => 250m,
                            "Green Energy" => 350m,
                            _ => 300m
                        },
                        RentalAnnualIncreasePercent = 5m,
                        RentalDiscountPercent = 15m
                    });
                }
            }

            await context.SaveChangesAsync();
            logger.LogInformation("Parâmetros das empresas criados");
        }

        private static async Task CreateQuotesAndProposals(ApplicationDbContext context, IList<ApplicationUser> companies, IList<ApplicationUser> clients, ILogger logger)
        {
            var random = new Random();

            foreach (var client in clients)
            {
                // Cada cliente pode ter no máximo 1 quote por empresa
                var companiesUsed = new HashSet<string>();
                
                // Criar 1-3 orçamentos por cliente (1 por empresa)
                var quotesCount = Math.Min(random.Next(1, 4), companies.Count);

                for (int i = 0; i < quotesCount; i++)
                {
                    // Selecionar uma empresa que ainda não foi usada por este cliente
                    ApplicationUser company;
                    do
                    {
                        company = companies[random.Next(companies.Count)];
                    }
                    while (companiesUsed.Contains(company.Id));
                    
                    companiesUsed.Add(company.Id);

                    var requestDate = DateTime.Now.AddDays(-random.Next(1, 120)); // Até 4 meses atrás

                    var consumptions = new[] { 150, 200, 300, 450, 600, 800, 1200, 1500, 2000 };
                    var serviceTypes = new[] { "Venda de Painéis", "Aluguel de Energia", "Ambos" };
                    
                    var quote = new Quote
                    {
                        // Remover QuoteId - deixar auto incrementar
                        ClientId = client.Id,
                        CompanyId = company.Id,
                        MonthlyConsumptionKwh = consumptions[random.Next(consumptions.Length)],
                        ServiceType = serviceTypes[random.Next(serviceTypes.Length)],
                        Message = GetRandomQuoteMessage(),
                        RequestDate = requestDate,
                        Status = "Pendente",
                        // 85% das empresas respondem
                        CompanyResponseDate = random.NextDouble() > 0.15 ? requestDate.AddHours(random.Next(2, 72)) : null,
                        CompanyResponseMessage = random.NextDouble() > 0.15 ? GetRandomResponseMessage(company.CompanyTradeName!) : null
                    };

                    // Atualizar status se empresa respondeu
                    if (quote.CompanyResponseDate.HasValue)
                    {
                        quote.Status = "Respondido";
                    }

                    context.Quotes.Add(quote);
                    await context.SaveChangesAsync(); // Para obter o ID

                    // Criar proposta se empresa respondeu
                    if (quote.CompanyResponseDate.HasValue)
                    {
                        // Valores mais realistas baseados no consumo
                        var baseValue = quote.MonthlyConsumptionKwh * random.Next(45, 85); // R$ 45-85 por kWh/mês de consumo
                        
                        var proposal = new Proposal
                        {
                            QuoteId = quote.QuoteId,
                            Value = baseValue + random.Next(-5000, 10000), // Variação de preço
                            InstallationTimeframe = random.Next(15, 90), // 15 a 90 dias
                            Description = GetRandomProposalDescription(quote.ServiceType),
                            Warranty = new[] { 20, 25, 30 }[random.Next(3)], // Garantias variadas
                            EstimatedMonthlySavings = quote.MonthlyConsumptionKwh * 0.8m * random.Next(60, 85) / 100, // Economia mensal estimada
                            ProposalDate = quote.CompanyResponseDate.Value,
                            ValidUntil = quote.CompanyResponseDate.Value.AddDays(30),
                            Status = "Ativa"
                        };

                        context.Proposals.Add(proposal);
                    }
                }
            }

            await context.SaveChangesAsync();
            logger.LogInformation("Orçamentos e propostas criados");
        }

        private static async Task CreateReviews(ApplicationDbContext context, IList<ApplicationUser> companies, IList<ApplicationUser> clients, ILogger logger)
        {
            var random = new Random();

            // Criar avaliações para empresas que já têm propostas
            var quotesWithProposals = context.Quotes
                .Where(q => q.CompanyResponseDate.HasValue)
                .Take(20) // Mais avaliações para dados ricos
                .ToList();

            foreach (var quote in quotesWithProposals)
            {
                if (random.NextDouble() > 0.25) // 75% chance de ter avaliação
                {
                    // Ratings mais realistas - a maioria das avaliações são positivas
                    var rating = random.NextDouble() switch
                    {
                        < 0.6 => 5, // 60% nota 5
                        < 0.8 => 4, // 20% nota 4
                        < 0.92 => 3, // 12% nota 3
                        < 0.97 => 2, // 5% nota 2
                        _ => 1 // 3% nota 1
                    };

                    var createdDate = quote.CompanyResponseDate!.Value.AddDays(random.Next(7, 60));
                    
                    context.CompanyReviews.Add(new CompanyReview
                    {
                        CompanyId = quote.CompanyId,
                        ReviewerId = quote.ClientId,
                        Rating = rating,
                        Comment = GetRandomReviewComment(rating),
                        CreatedAt = createdDate,
                        UpdatedAt = createdDate
                    });
                }
            }

            await context.SaveChangesAsync();
            logger.LogInformation("Avaliações criadas");
        }

        private static async Task CreateLeadsAndBalance(ApplicationDbContext context, IList<ApplicationUser> companies, IList<ApplicationUser> clients, ILogger logger)
        {
            foreach (var company in companies)
            {
                // Criar compras de leads realistas
                var initialLeads = company.CompanyTradeName switch
                {
                    "SolarPro" => 50,
                    "Green Energy" => 100,
                    "SunTech Energy" => 75,
                    _ => 50
                };

                // Criar histórico de compras de leads
                context.LeadPurchases.Add(new LeadPurchase
                {
                    CompanyId = company.Id,
                    LeadQuantity = initialLeads,
                    UnitPrice = 25.00m,
                    DiscountPercentage = 0,
                    TotalAmount = initialLeads * 25.00m,
                    PurchaseDate = DateTime.Now.AddDays(-30),
                    PaymentStatus = "Completed",
                    TransactionId = $"TXN_{company.CompanyTradeName?.Replace(" ", "").ToUpper()}_{DateTime.Now:yyyyMMdd}"
                });

                logger.LogInformation($"Compra de {initialLeads} leads criada para {company.CompanyTradeName}");
            }

            await context.SaveChangesAsync();

            // Criar consumos de leads respeitando o limite por empresa
            var quotes = context.Quotes.ToList();
            var quotesByCompany = quotes.GroupBy(q => q.CompanyId).ToList();

            foreach (var companyQuotes in quotesByCompany)
            {
                var companyId = companyQuotes.Key;
                var company = companies.FirstOrDefault(c => c.Id == companyId);
                
                if (company == null) continue;

                // Obter limite de leads comprados por esta empresa
                var companyLeadLimit = company.CompanyTradeName switch
                {
                    "SolarPro" => 50,
                    "Green Energy" => 100,
                    "SunTech Energy" => 75,
                    _ => 50
                };

                // Consumir leads apenas até o limite disponível
                var quotesToConsume = companyQuotes.Take(companyLeadLimit - 5).ToList(); // Deixar 5 leads livres
                
                foreach (var quote in quotesToConsume)
                {
                    context.LeadConsumptions.Add(new LeadConsumption
                    {
                        CompanyId = quote.CompanyId,
                        QuoteId = quote.QuoteId,
                        ConsumedAt = quote.RequestDate.AddHours(new Random().Next(1, 24))
                    });
                }

                logger.LogInformation($"{company.CompanyTradeName} consumiu {quotesToConsume.Count} leads de {companyQuotes.Count()} quotes disponíveis");
            }

            await context.SaveChangesAsync();

            // Calcular e criar saldos corretos baseados nos dados reais
            foreach (var company in companies)
            {
                var totalPurchased = context.LeadPurchases
                    .Where(lp => lp.CompanyId == company.Id)
                    .Sum(lp => lp.LeadQuantity);

                var totalConsumed = context.LeadConsumptions
                    .Where(lc => lc.CompanyId == company.Id)
                    .Count();

                var available = totalPurchased - totalConsumed;

                context.CompanyLeadBalances.Add(new CompanyLeadBalance
                {
                    CompanyId = company.Id,
                    TotalPurchasedLeads = totalPurchased,
                    ConsumedLeads = totalConsumed,
                    AvailableLeads = available,
                    CreatedAt = DateTime.Now.AddDays(-30),
                    UpdatedAt = DateTime.Now
                });

                logger.LogInformation($"Saldo criado para {company.CompanyTradeName}: {totalPurchased} comprados, {totalConsumed} consumidos, {available} disponíveis");
            }

            await context.SaveChangesAsync();
            logger.LogInformation("Sistema de leads configurado com consistência total");
        }

        private static async Task CreateChatMessages(ApplicationDbContext context, ILogger logger)
        {
            // Buscar apenas quotes que têm consumo de lead (empresas podem acessar o chat)
            var quotesWithLeadConsumption = context.Quotes
                .Where(q => q.CompanyResponseDate.HasValue && 
                           context.LeadConsumptions.Any(lc => lc.QuoteId == q.QuoteId))
                .ToList();

            var conversations = new[]
            {
                // Conversa 1: Dúvidas sobre instalação
                new[]
                {
                    (1, "Olá! Recebi a proposta. Tenho algumas dúvidas sobre o processo de instalação."),
                    (2, "Oi! Claro, estou aqui para esclarecer. Qual sua principal dúvida sobre a instalação?"),
                    (1, "Quanto tempo demora a instalação e vocês fazem toda a homologação?"),
                    (2, "A instalação leva de 1 a 2 dias. Sim, cuidamos de toda homologação junto à concessionária, sem custo adicional."),
                    (1, "Perfeito! E sobre a garantia, como funciona?"),
                    (2, "Oferecemos 25 anos de garantia nos painéis, 12 anos no inversor e 5 anos na mão de obra.")
                },
                // Conversa 2: Dúvidas financeiras
                new[]
                {
                    (1, "Boa tarde! Gostei muito da proposta. Vocês oferecem financiamento?"),
                    (2, "Boa tarde! Sim, temos parceria com bancos para financiamento de até 120 meses."),
                    (1, "Qual seria a taxa de juros e qual o valor da entrada?"),
                    (2, "Taxa a partir de 1,2% ao mês. Entrada mínima de 20% do valor total. Quer simular?"),
                    (1, "Sim, gostaria da simulação. E aceita como entrada painéis antigos?"),
                    (2, "Fazemos avaliação de equipamentos usados para desconto. Vou preparar a simulação.")
                },
                // Conversa 3: Funcionamento técnico
                new[]
                {
                    (1, "Olá! Preciso entender melhor como funciona o sistema nos dias nublados."),
                    (2, "Oi! O sistema produz energia mesmo com pouca luz, mas com eficiência reduzida em dias nublados."),
                    (1, "E se produzir mais energia do que consumo?"),
                    (2, "O excesso é injetado na rede e vira créditos na sua conta, válidos por 5 anos."),
                    (1, "Interessante! Vocês fazem monitoramento da produção?"),
                    (2, "Sim! Incluímos app para monitorar em tempo real a geração e consumo do seu sistema.")
                },
                // Conversa 4: Estrutura e segurança
                new[]
                {
                    (1, "Boa tarde! Meu telhado é antigo. Vocês fazem avaliação estrutural?"),
                    (2, "Boa tarde! Sim, fazemos visita técnica gratuita para avaliar a estrutura do telhado."),
                    (1, "E se precisar de reforços na estrutura?"),
                    (2, "Indicamos parceiros especializados. O reforço estrutural tem custo à parte."),
                    (1, "O sistema oferece algum risco de incêndio ou problema elétrico?"),
                    (2, "Não! Usamos equipamentos certificados com proteções contra surtos e incêndios.")
                },
                // Conversa 5: Manutenção
                new[]
                {
                    (1, "Olá! Qual tipo de manutenção o sistema solar precisa?"),
                    (2, "Oi! A manutenção é bem simples: limpeza dos painéis e inspeção anual dos equipamentos."),
                    (1, "Vocês fazem essa manutenção ou preciso contratar separado?"),
                    (2, "Oferecemos plano de manutenção opcional. Mas você pode fazer a limpeza básica mesmo."),
                    (1, "Como faço a limpeza dos painéis corretamente?"),
                    (2, "Água e detergente neutro com escova macia. Evite produtos abrasivos e alta pressão.")
                }
            };

            var conversationIndex = 0;

            foreach (var quote in quotesWithLeadConsumption)
            {
                var conversation = conversations[conversationIndex % conversations.Length];
                var baseTime = quote.CompanyResponseDate!.Value.AddHours(2);

                for (int i = 0; i < conversation.Length; i++)
                {
                    var (senderType, message) = conversation[i];
                    
                    context.QuoteMessages.Add(new QuoteMessage
                    {
                        QuoteId = quote.QuoteId,
                        SenderId = senderType == 1 ? quote.ClientId : quote.CompanyId,
                        Message = message,
                        SentDate = baseTime.AddHours(i * 2), // 2 horas entre mensagens
                        SenderType = (MessageSenderType)senderType,
                        ReadDate = senderType == 1 || i < 4 ? DateTime.Now : null
                    });
                }

                conversationIndex++;
            }

            await context.SaveChangesAsync();
            logger.LogInformation($"Mensagens de chat criadas para {quotesWithLeadConsumption.Count} quotes com lead consumption");
        }

        // Métodos auxiliares para gerar conteúdo realista
        private static string GetRandomQuoteMessage()
        {
            var messages = new[]
            {
                "Preciso de um orçamento para instalação de energia solar em minha residência. A conta de luz está muito alta.",
                "Gostaria de saber sobre as opções de aluguel de energia solar para minha empresa.",
                "Tenho interesse em energia solar fotovoltaica. Podem fazer uma visita técnica?",
                "Preciso reduzir os custos com energia elétrica. Qual seria a melhor solução?",
                "Gostaria de um orçamento completo para sistema de energia solar residencial.",
                "Minha empresa está buscando soluções sustentáveis. Podem ajudar?",
                "Tenho um galpão industrial e gostaria de instalar painéis solares.",
                "Estou construindo uma casa nova e quero incluir energia solar no projeto.",
                "Minha padaria tem alto consumo de energia. O sistema solar compensaria?",
                "Gostaria de saber sobre financiamento para instalação de painéis solares.",
                "Tenho uma piscina aquecida e ar condicionado. Energia solar reduziria muito os custos?",
                "Meu condomínio está interessado em energia solar para áreas comuns.",
                "Preciso de energia limpa para minha fazenda. Vocês atendem zona rural?",
                "Ouvi falar sobre energia solar por assinatura. Como funciona?",
                "Minha oficina mecânica gasta muito com energia. Podem fazer um estudo?",
                "Tenho uma clínica veterinária e quero reduzir custos operacionais.",
                "Estou interessado em energia solar para meu restaurante.",
                "Minha loja de autopeças precisa de uma solução sustentável."
            };
            return messages[new Random().Next(messages.Length)];
        }

        private static string GetRandomResponseMessage(string companyName)
        {
            var responses = new[]
            {
                $"Obrigado pelo contato! A {companyName} ficará feliz em atendê-lo. Nossa equipe analisará seu consumo e enviará uma proposta personalizada.",
                $"Olá! Agradecemos o interesse em nossos serviços. A {companyName} tem as melhores soluções em energia solar da região.",
                $"Recebemos sua solicitação! Nossa equipe técnica da {companyName} está preparando um orçamento detalhado para você.",
                $"Muito obrigado pelo contato. A {companyName} tem mais de 10 anos de experiência e será um prazer atendê-lo.",
                $"Prezado cliente, agradecemos o interesse! A {companyName} oferece as mais modernas tecnologias em energia solar.",
                $"Olá! Ficamos honrados com seu interesse. A {companyName} tem as melhores condições de pagamento do mercado.",
                $"Boa tarde! Nossa equipe da {companyName} fará uma análise completa do seu perfil de consumo.",
                $"Muito obrigado! A {companyName} é referência em energia solar e teremos o maior prazer em atendê-lo.",
                $"Prezado, recebemos sua solicitação. A {companyName} enviará um consultor técnico para avaliar seu projeto.",
                $"Olá! Agradecemos a confiança na {companyName}. Nossos especialistas prepararão a melhor proposta para você."
            };
            return responses[new Random().Next(responses.Length)];
        }

        private static string GetRandomProposalDescription(string serviceType)
        {
            if (serviceType.Contains("Aluguel") || serviceType.Contains("Energia"))
            {
                var descriptions = new[]
                {
                    "Proposta de aluguel de energia solar sem investimento inicial. Sistema completo com monitoramento, manutenção incluída e economia garantida na sua conta de luz.",
                    "Solução de energia solar por assinatura. Você paga apenas pela energia consumida, sem custos de instalação ou manutenção.",
                    "Plano de energia limpa sem investimento. Inclui seguro dos equipamentos, monitoramento 24h e suporte técnico especializado.",
                    "Energia solar por locação com contrato flexível. Garantia de economia mínima de 15% na conta de luz desde o primeiro mês."
                };
                return descriptions[new Random().Next(descriptions.Length)];
            }
            else
            {
                var descriptions = new[]
                {
                    "Proposta completa para instalação de sistema fotovoltaico. Inclui projeto, equipamentos, instalação, homologação e garantia de 25 anos nos painéis.",
                    "Sistema solar completo com painéis de alta eficiência, inversor string e estrutura de fixação. Instalação profissional e garantia estendida.",
                    "Projeto personalizado de energia solar fotovoltaica. Equipamentos tier 1, instalação certificada e acompanhamento pós-venda.",
                    "Sistema de energia solar dimensionado para seu perfil. Inclui projeto elétrico, equipamentos premium e homologação junto à concessionária."
                };
                return descriptions[new Random().Next(descriptions.Length)];
            }
        }

        private static string GetRandomReviewComment(int rating)
        {
            var random = new Random();
            
            var comments5Estrelas = new[]
            {
                "Excelente empresa! A instalação foi perfeita e a equipe muito profissional. Super recomendo!",
                "Atendimento excepcional desde o primeiro contato. Os painéis estão funcionando perfeitamente!",
                "Superou todas as expectativas. Instalação rápida e sistema funcionando muito bem!",
                "Equipe técnica muito competente. Explicaram tudo detalhadamente. Estou muito satisfeito!",
                "Melhor investimento que fiz! A economia na conta de luz já é visível. Empresa séria e confiável!",
                "Processo todo muito transparente. Cumpriram todos os prazos. Recomendo de olhos fechados!",
                "Instalação impecável e suporte técnico excelente. Estou economizando muito na energia!"
            };

            var comments4Estrelas = new[]
            {
                "Muito boa empresa. Pequenos atrasos na instalação, mas resultado final excelente!",
                "Atendimento bom, preço justo. Sistema funcionando bem. Recomendo!",
                "Instalação bem feita, equipe educada. Apenas a comunicação poderia ser melhor.",
                "Boa empresa, sistema de qualidade. Alguns detalhes de acabamento poderiam ser melhores.",
                "Serviço de qualidade, mas o prazo foi um pouco maior que o prometido. No geral, satisfeito!",
                "Bom custo-benefício. A instalação foi profissional e estou economizando como esperado."
            };

            var comments3Estrelas = new[]
            {
                "Serviço ok, mas demorou mais que o esperado. Sistema funcionando normalmente.",
                "Atendimento razoável. Instalação foi feita corretamente, mas faltou proatividade.",
                "Preço bom, mas comunicação deixou a desejar. Sistema está funcionando bem.",
                "Instalação adequada, mas tiveram alguns problemas de agenda. No final deu certo."
            };

            var comments2Estrelas = new[]
            {
                "Instalação demorou muito e tivemos alguns problemas com documentação.",
                "Atendimento deixou a desejar. Sistema funcionando, mas processo foi complicado."
            };

            var comments1Estrela = new[]
            {
                "Muitos problemas durante a instalação. Demora excessiva e falta de comunicação."
            };

            return rating switch
            {
                5 => comments5Estrelas[random.Next(comments5Estrelas.Length)],
                4 => comments4Estrelas[random.Next(comments4Estrelas.Length)],
                3 => comments3Estrelas[random.Next(comments3Estrelas.Length)],
                2 => comments2Estrelas[random.Next(comments2Estrelas.Length)],
                1 => comments1Estrela[random.Next(comments1Estrela.Length)],
                _ => comments5Estrelas[random.Next(comments5Estrelas.Length)]
            };
        }
    }
}