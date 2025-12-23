USE [BankingDB]
GO

/****** Object:  StoredProcedure [core].[Customer_Create]    Script Date: 23/12/2025 21:38:56 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [core].[Customer_Create](
  @FullName NVARCHAR(150),
  @Email NVARCHAR(150),
  @AccountBalance DECIMAL(18,2) = 0,
  @CustomerId INT OUTPUT
)
AS
BEGIN
  SET NOCOUNT ON;

  INSERT INTO core.Customer(FullName,Email,AccountBalance)
  VALUES(@FullName,@Email,@AccountBalance);

  SET @CustomerId = SCOPE_IDENTITY()
END 
GO


