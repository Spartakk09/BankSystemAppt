USE [BankingDB]
GO

/****** Object:  StoredProcedure [core].[OperationHistory_GetByCustomerId]    Script Date: 23/12/2025 21:40:52 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [core].[OperationHistory_GetByCustomerId](
   @CustomerId INT,
   @Skip INT,
   @Take INT
)
AS
BEGIN
  SET NOCOUNT ON;

  SELECT * FROM core.Operation
  WHERE CustomerId = @CustomerId
  ORDER BY CreatedAt DESC
  OFFSET @Skip ROWS
  FETCH NEXT @Take ROWS ONLY;
END
GO


