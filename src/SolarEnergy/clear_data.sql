CREATE TABLE [AspNetRoles] (
    [Id] nvarchar(450) NOT NULL,
    [Name] nvarchar(256) NULL,
    [NormalizedName] nvarchar(256) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [AspNetUsers] (
    [Id] nvarchar(450) NOT NULL,
    [FullName] nvarchar(100) NOT NULL,
    [CPF] nvarchar(14) NULL,
    [CNPJ] nvarchar(18) NULL,
    [Phone] nvarchar(20) NULL,
    [CompanyLegalName] nvarchar(120) NULL,
    [CompanyTradeName] nvarchar(120) NULL,
    [StateRegistration] nvarchar(30) NULL,
    [CompanyPhone] nvarchar(20) NULL,
    [CompanyWebsite] nvarchar(200) NULL,
    [CompanyDescription] nvarchar(500) NULL,
    [ResponsibleName] nvarchar(100) NULL,
    [ResponsibleCPF] nvarchar(14) NULL,
    [Location] nvarchar(120) NULL,
    [ProfileImagePath] nvarchar(260) NULL,
    [DateOfBirth] datetime2 NULL,
    [UserType] int NOT NULL,
    [ServiceType] int NULL,
    [CreatedAt] datetime2 NOT NULL,
    [IsActive] bit NOT NULL,
    [UserName] nvarchar(256) NULL,
    [NormalizedUserName] nvarchar(256) NULL,
    [Email] nvarchar(256) NULL,
    [NormalizedEmail] nvarchar(256) NULL,
    [EmailConfirmed] bit NOT NULL,
    [PasswordHash] nvarchar(max) NULL,
    [SecurityStamp] nvarchar(max) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    [PhoneNumber] nvarchar(max) NULL,
    [PhoneNumberConfirmed] bit NOT NULL,
    [TwoFactorEnabled] bit NOT NULL,
    [LockoutEnd] datetimeoffset NULL,
    [LockoutEnabled] bit NOT NULL,
    [AccessFailedCount] int NOT NULL,
    CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [AspNetRoleClaims] (
    [Id] int NOT NULL IDENTITY,
    [RoleId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [AspNetUserClaims] (
    [Id] int NOT NULL IDENTITY,
    [UserId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [AspNetUserLogins] (
    [LoginProvider] nvarchar(450) NOT NULL,
    [ProviderKey] nvarchar(450) NOT NULL,
    [ProviderDisplayName] nvarchar(max) NULL,
    [UserId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
    CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [AspNetUserRoles] (
    [UserId] nvarchar(450) NOT NULL,
    [RoleId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
    CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [AspNetUserTokens] (
    [UserId] nvarchar(450) NOT NULL,
    [LoginProvider] nvarchar(450) NOT NULL,
    [Name] nvarchar(450) NOT NULL,
    [Value] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
    CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [CompanyReviews] (
    [Id] int NOT NULL IDENTITY,
    [CompanyId] nvarchar(450) NOT NULL,
    [ReviewerId] nvarchar(450) NOT NULL,
    [Rating] int NULL,
    [Comment] nvarchar(1000) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_CompanyReviews] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_CompanyReviews_AspNetUsers_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_CompanyReviews_AspNetUsers_ReviewerId] FOREIGN KEY ([ReviewerId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION
);
GO


CREATE TABLE [Quotes] (
    [QuoteId] int NOT NULL IDENTITY,
    [ClientId] nvarchar(450) NOT NULL,
    [CompanyId] nvarchar(450) NOT NULL,
    [MonthlyConsumptionKwh] int NOT NULL,
    [ServiceType] nvarchar(50) NOT NULL,
    [Message] nvarchar(1000) NULL,
    [RequestDate] datetime2 NOT NULL,
    [Status] nvarchar(50) NOT NULL,
    [CompanyResponseMessage] nvarchar(2000) NULL,
    [CompanyResponseDate] datetime2 NULL,
    CONSTRAINT [PK_Quotes] PRIMARY KEY ([QuoteId]),
    CONSTRAINT [FK_Quotes_AspNetUsers_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Quotes_AspNetUsers_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION
);
GO


CREATE TABLE [Proposals] (
    [ProposalId] int NOT NULL IDENTITY,
    [QuoteId] int NOT NULL,
    [Value] decimal(18,2) NOT NULL,
    [Description] nvarchar(2000) NULL,
    [InstallationTimeframe] int NULL,
    [Warranty] int NULL,
    [EstimatedMonthlySavings] decimal(18,2) NULL,
    [ProposalDate] datetime2 NOT NULL,
    [ValidUntil] datetime2 NULL,
    [Status] nvarchar(50) NOT NULL,
    CONSTRAINT [PK_Proposals] PRIMARY KEY ([ProposalId]),
    CONSTRAINT [FK_Proposals_Quotes_QuoteId] FOREIGN KEY ([QuoteId]) REFERENCES [Quotes] ([QuoteId]) ON DELETE CASCADE
);
GO


CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
GO


CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL;
GO


CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
GO


CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
GO


CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
GO


CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
GO


CREATE UNIQUE INDEX [IX_AspNetUsers_CNPJ] ON [AspNetUsers] ([CNPJ]) WHERE [CNPJ] IS NOT NULL;
GO


CREATE UNIQUE INDEX [IX_AspNetUsers_CPF] ON [AspNetUsers] ([CPF]) WHERE [CPF] IS NOT NULL;
GO


CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL;
GO


CREATE UNIQUE INDEX [IX_CompanyReviews_CompanyId_ReviewerId] ON [CompanyReviews] ([CompanyId], [ReviewerId]);
GO


CREATE INDEX [IX_CompanyReviews_ReviewerId] ON [CompanyReviews] ([ReviewerId]);
GO


CREATE INDEX [IX_Proposals_QuoteId] ON [Proposals] ([QuoteId]);
GO


CREATE UNIQUE INDEX [IX_Quotes_ClientId_CompanyId] ON [Quotes] ([ClientId], [CompanyId]);
GO


CREATE INDEX [IX_Quotes_CompanyId] ON [Quotes] ([CompanyId]);
GO


