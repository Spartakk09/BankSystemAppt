USE [BankingDB]
GO

/****** Object:  StoredProcedure [core].[Operation_WithDraw]    Script Date: 23/12/2025 21:40:22 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [core].[Operation_WithDraw]
(
    @CustomerId INT,
    @Amount DECIMAL(18,2)
)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRAN;

        UPDATE core.Customer WITH (ROWLOCK)
        SET AccountBalance = AccountBalance - @Amount
        WHERE CustomerId = @CustomerId
          AND AccountBalance >= @Amount;

        IF @@ROWCOUNT = 0
        BEGIN
            RAISERROR('Insufficient funds or customer not found.',16, 1);
            RETURN
        END

        INSERT INTO core.Operation(CustomerId, Amount, Type)
        VALUES (@CustomerId, @Amount, 'Withdrawal');

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
		IF @@TRANCOUNT > 0
		BEGIN
			rollback transaction;
			raiserror('Transaction has failed', 16, 1);
			return
		END
	END CATCH
END
GO


