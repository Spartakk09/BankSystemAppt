USE [BankingDB]
GO

/****** Object:  Table [core].[Operation]    Script Date: 23/12/2025 21:37:59 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [core].[Operation](
	[OperationId] [int] IDENTITY(1,1) NOT NULL,
	[CustomerId] [int] NOT NULL,
	[CreatedAt] [datetime2](3) NOT NULL,
	[Amount] [decimal](18, 2) NOT NULL,
	[Type] [nvarchar](50) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[OperationId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [core].[Operation] ADD  CONSTRAINT [DF_Operation_CreatedAt]  DEFAULT (sysutcdatetime()) FOR [CreatedAt]
GO

ALTER TABLE [core].[Operation]  WITH CHECK ADD FOREIGN KEY([CustomerId])
REFERENCES [core].[Customer] ([CustomerId])
GO

ALTER TABLE [core].[Operation]  WITH CHECK ADD  CONSTRAINT [CK_Operation_Type] CHECK  (([Type]='Withdrawal' OR [Type]='Deposit'))
GO

ALTER TABLE [core].[Operation] CHECK CONSTRAINT [CK_Operation_Type]
GO


