USE [BankingDB]
GO

/****** Object:  StoredProcedure [core].[Operation_Deposit]    Script Date: 23/12/2025 21:39:54 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE Procedure [core].[Operation_Deposit]
	@CustomerId int,
	@Amount Decimal(18,2)
as

begin
	set nocount on;
	set xact_abort on;

	begin try
		begin transaction;
			
			update core.Customer with (rowlock)
			set AccountBalance = AccountBalance + @Amount
			where CustomerId = @CustomerId;

			insert into core.Operation(CustomerId, Amount, Type)
			values (@CustomerId, @Amount, 'Deposit');
		
		commit transaction;
	end try
	begin catch
		if @@TRANCOUNT > 0
		begin
			rollback transaction;
			raiserror('Transaction has failed', 16, 1);
			return;
		end
	end catch
end
GO


