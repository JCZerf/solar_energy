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
            var quoteId = 1;

            foreach (var client in clients)
            {
                // Criar 3-5 orçamentos por cliente
                var quotesCount = random.Next(3, 6);

                for (int i = 0; i < quotesCount; i++)
                {
                    var company = companies[random.Next(companies.Count)];
                    var requestDate = DateTime.Now.AddDays(-random.Next(1, 90));

                    var quote = new Quote
                    {
                        QuoteId = quoteId++,
                        ClientId = client.Id,
                        CompanyId = company.Id,
                        MonthlyConsumptionKwh = random.Next(200, 800),
                        ServiceType = new[] { "Venda de Painéis", "Aluguel de Energia", "Ambos" }[random.Next(3)],
                        Message = GetRandomQuoteMessage(),
                        RequestDate = requestDate,
                        CompanyResponseDate = random.NextDouble() > 0.3 ? requestDate.AddHours(random.Next(4, 48)) : null,
                        CompanyResponseMessage = random.NextDouble() > 0.3 ? GetRandomResponseMessage(company.CompanyTradeName!) : null
                    };

                    context.Quotes.Add(quote);
                    await context.SaveChangesAsync(); // Para obter o ID

                    // Criar proposta se empresa respondeu
                    if (quote.CompanyResponseDate.HasValue)
                    {
                        var proposal = new Proposal
                        {
                            QuoteId = quote.QuoteId,
                            Value = random.Next(15000, 45000),
                            InstallationTimeframe = random.Next(15, 60),
                            Description = GetRandomProposalDescription(quote.ServiceType),
                            Warranty = 25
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
                .Take(8) // Só algumas viram avaliações
                .ToList();

            foreach (var quote in quotesWithProposals)
            {
                if (random.NextDouble() > 0.4) // 60% chance de ter avaliação
                {
                    context.CompanyReviews.Add(new CompanyReview
                    {
                        CompanyId = quote.CompanyId,
                        ReviewerId = quote.ClientId,
                        Rating = random.Next(3, 6), // Notas de 3 a 5
                        Comment = GetRandomReviewComment(),
                        CreatedAt = quote.CompanyResponseDate!.Value.AddDays(random.Next(7, 30))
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
                // Criar saldo de leads
                context.CompanyLeadBalances.Add(new CompanyLeadBalance
                {
                    CompanyId = company.Id,
                    AvailableLeads = new Random().Next(5, 25),
                    ConsumedLeads = new Random().Next(30, 150),
                    TotalPurchasedLeads = new Random().Next(50, 200),
                    CreatedAt = DateTime.Now.AddDays(-new Random().Next(1, 30)),
                    UpdatedAt = DateTime.Now
                });

                // Criar histórico de compras
                for (int i = 0; i < 3; i++)
                {
                    var quantity = new Random().Next(10, 50);
                    var unitPrice = 25.00m;
                    context.LeadPurchases.Add(new LeadPurchase
                    {
                        CompanyId = company.Id,
                        LeadQuantity = quantity,
                        UnitPrice = unitPrice,
                        DiscountPercentage = 0,
                        TotalAmount = quantity * unitPrice,
                        PurchaseDate = DateTime.Now.AddDays(-new Random().Next(1, 60)),
                        PaymentStatus = "Completed",
                        TransactionId = $"TXN_{new Random().Next(100000, 999999)}"
                    });
                }
            }

            await context.SaveChangesAsync();
            logger.LogInformation("Leads e saldo criados");
        }

        private static async Task CreateChatMessages(ApplicationDbContext context, ILogger logger)
        {
            var quotesWithResponses = context.Quotes
                .Where(q => q.CompanyResponseDate.HasValue)
                .Take(5)
                .ToList();

            var random = new Random();

            foreach (var quote in quotesWithResponses)
            {
                // Mensagem inicial do cliente
                context.QuoteMessages.Add(new QuoteMessage
                {
                    QuoteId = quote.QuoteId,
                    SenderId = quote.ClientId,
                    Message = "Olá! Gostaria de mais informações sobre a proposta enviada.",
                    SentDate = quote.CompanyResponseDate!.Value.AddHours(2),
                    SenderType = MessageSenderType.Client,
                    ReadDate = DateTime.Now // Marcar como lida
                });

                // Resposta da empresa
                var companyMessage = new QuoteMessage
                {
                    QuoteId = quote.QuoteId,
                    SenderId = quote.CompanyId,
                    Message = "Olá! Claro, estou à disposição. Qual informação específica gostaria de saber?",
                    SentDate = quote.CompanyResponseDate!.Value.AddHours(3),
                    SenderType = MessageSenderType.Company,
                    ReadDate = random.NextDouble() > 0.5 ? DateTime.Now : null // 50% chance de estar lida
                };
                context.QuoteMessages.Add(companyMessage);

                // Mais algumas mensagens aleatórias
                if (random.NextDouble() > 0.5)
                {
                    context.QuoteMessages.Add(new QuoteMessage
                    {
                        QuoteId = quote.QuoteId,
                        SenderId = quote.ClientId,
                        Message = "Qual seria o prazo de instalação e as formas de pagamento disponíveis?",
                        SentDate = quote.CompanyResponseDate!.Value.AddHours(4),
                        SenderType = MessageSenderType.Client,
                        ReadDate = DateTime.Now // Cliente sempre vê as próprias mensagens
                    });
                }
            }

            await context.SaveChangesAsync();
            logger.LogInformation("Mensagens de chat criadas");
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
                "Tenho um galpão industrial e gostaria de instalar painéis solares."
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
                $"Muito obrigado pelo contato. A {companyName} tem mais de 10 anos de experiência e será um prazer atendê-lo."
            };
            return responses[new Random().Next(responses.Length)];
        }

        private static string GetRandomProposalDescription(string serviceType)
        {
            if (serviceType.Contains("Aluguel"))
            {
                return "Proposta de aluguel de energia solar sem investimento inicial. Sistema completo com monitoramento, manutenção incluída e economia garantida na sua conta de luz.";
            }
            else
            {
                return "Proposta completa para instalação de sistema fotovoltaico. Inclui projeto, equipamentos, instalação, homologação e garantia de 25 anos nos painéis.";
            }
        }

        private static string GetRandomReviewComment()
        {
            var comments = new[]
            {
                "Excelente atendimento! A instalação foi rápida e a economia na conta de luz superou as expectativas.",
                "Empresa muito profissional. Cumpriram todos os prazos e a equipe técnica é muito competente.",
                "Estou muito satisfeito com o sistema. O retorno do investimento está sendo melhor que o previsto.",
                "Atendimento nota 10! Desde o orçamento até a instalação, tudo foi perfeito.",
                "Recomendo a empresa. Profissionais qualificados e preço justo.",
                "Instalação impecável! A equipe foi muito cuidadosa e explicou todo o funcionamento.",
                "Melhor decisão que tomei! A conta de luz reduziu drasticamente."
            };
            return comments[new Random().Next(comments.Length)];
        }
    }
}