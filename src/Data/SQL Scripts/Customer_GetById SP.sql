USE [BankingDB]
GO

/****** Object:  StoredProcedure [core].[Customer_GetById]    Script Date: 23/12/2025 21:39:27 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [core].[Customer_GetById](
   @CustomerId INT 
)
AS
BEGIN
   SET NOCOUNT ON;

   SELECT * FROM core.Customer
   WHERE CustomerId = @CustomerId
END
GO


