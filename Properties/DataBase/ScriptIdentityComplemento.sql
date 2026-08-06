USE CASO_PRACTICO_RESERVACIONES
GO

ALTER TABLE dbo.AspNetUsers ADD NormalizedUserName nvarchar(256) NULL;
GO
ALTER TABLE dbo.AspNetUsers ADD NormalizedEmail nvarchar(256) NULL;
GO
ALTER TABLE dbo.AspNetUsers ADD ConcurrencyStamp nvarchar(max) NULL;
GO

ALTER TABLE dbo.AspNetRoles ADD NormalizedName nvarchar(256) NULL;
GO
ALTER TABLE dbo.AspNetRoles ADD ConcurrencyStamp nvarchar(max) NULL;
GO

CREATE UNIQUE INDEX IX_AspNetUsers_NormalizedUserName ON dbo.AspNetUsers (NormalizedUserName) WHERE NormalizedUserName IS NOT NULL;
GO
CREATE UNIQUE INDEX IX_AspNetRoles_NormalizedName ON dbo.AspNetRoles (NormalizedName) WHERE NormalizedName IS NOT NULL;
GO

CREATE TABLE [dbo].[AspNetRoleClaims] (
    [Id] int identity (1,1) NOT NULL,
    [RoleId] nvarchar(128) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_dbo.AspNetRoleClaims] PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO

ALTER TABLE [dbo].[AspNetRoleClaims] WITH CHECK ADD CONSTRAINT [FK_dbo.AspNetRoleClaims_dbo.AspNetRoles_RoleId] FOREIGN KEY ([RoleId])
REFERENCES [dbo].[AspNetRoles] ([Id])
ON DELETE CASCADE;
GO
ALTER TABLE [dbo].[AspNetRoleClaims] CHECK CONSTRAINT [FK_dbo.AspNetRoleClaims_dbo.AspNetRoles_RoleId];
GO
