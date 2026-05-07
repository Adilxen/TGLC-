USE [db_aa0177_glamloftstage]
GO

/* 
   Update script for AdminInsertServiceSaleMaster to include Discount functionality.
   This script:
   1. Adds 'Discount' column to ServiceSale_Master if it doesn't exist.
   2. Updates the stored procedure to accept @Discount parameter and save it.
*/

-- 1. Ensure the Discount column exists in ServiceSale_Master
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.ServiceSale_Master') AND name = 'Discount')
BEGIN
    ALTER TABLE dbo.ServiceSale_Master ADD Discount decimal(18,2) DEFAULT 0;
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO



ALTER PROCEDURE [dbo].[AdminInsertServiceSaleMaster]
@CustomerType int,
@CustomerId int,
@CustomerName varchar(50),
@AccountNo varchar(12),
@BranchId int,
@Total decimal(18,2),
@Discount decimal(18,2), -- 🔹 Added Discount parameter
@InsertUser int,
@RecAmount decimal(18,2),
@SaleDate datetime,
@PaymentMethodId int,
@ReferenceNo varchar(50),
@CashAmount decimal(18,2),
@BankAmount decimal(18,2),
@CreditAmount decimal(18,2),
@AccountNoBank varchar(12) = '',
@StartTime datetime,
@EndTime datetime,
@AppointmentNo varchar(12),
@AdvanceAmount decimal(18,2),
@Isemployee int,
@Points int,
@TipinBank decimal(18,2),
@auto int,
@BookingNo VARCHAR(20) = ''
AS
BEGIN
Declare @NextCode varchar(6)
select @NextCode = RIGHT('000000' + CAST(ISNULL(MAX(Service_No), 0) + 1 AS VARCHAR(6)), 6) FROM ServiceSale_Master

DECLARE @SaleDateInPST DATETIME;
SET @SaleDateInPST = DATEADD(HOUR, 8, @SaleDate);

 DECLARE @BookingId INT;
    SELECT TOP 1 @BookingId = Id
    FROM Booking_Master
    WHERE BookingNo = @BookingNo
      AND Active = 1
      AND Booking_status_Id = 2;

	DECLARE  @SalesAccountId INT;
	 Declare @SalesAccountNo varchar(15)

DECLARE @NextJVCode VARCHAR(20);

	 Declare @AppointmentId int = (Select Appointment_Id from Appointment_Master where Appointment_No = @AppointmentNo)
	Declare @AdvPayAccountId int = (Select Subsidiary_Account_Id from Subsidiary_Account where Subsidiary_Account_Title = 'Advance Payment')
    Declare @AdvPayAccountNo varchar(15) = (Select Account_No from Subsidiary_Account where Subsidiary_Account_Title = 'Advance Payment')
	
	SET NOCOUNT ON;
IF (@CustomerType = 1)
	insert into ServiceSale_Master(
		Service_No,
		Customer_Type,
		Customer_Id,
		Customer_Name,
		Account_No,
		Branch,
		Total_Amount,
		Discount, -- 🔹 Added column
		Active,
		Service_Person_Id,
		Sale_Date,
		PaymentMethod_Id,
		Reference_No,
		Cash_Amount,
		Bank_Amount,
		Credit_Amount,
		Start_Time,
		End_Time,
		AppointmentNo,
		Advance_Amount,
		Insert_User,
		Insert_Date,
		Update_User,
		Update_Date,
		Receive_Amount,
		IsEmployee,
		Redeem_Points,
		TipInBank,
		Auto_Manual,
	BookingNo
	)
		values
		(
		@NextCode,
		1,
		NULL,
		@CustomerName,
		@AccountNo,
		@BranchId,
		@Total,
		@Discount, -- 🔹 Added value
		1,
		0,
		@SaleDate,
		@PaymentMethodId,
		@ReferenceNo,
		@CashAmount,
		@BankAmount,
		@CreditAmount,
		@StartTime,
		@EndTime,
		@AppointmentNo,
		@AdvanceAmount,
		@InsertUser,
		SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time',
		NULL,
		NULL,
		@RecAmount,
		@Isemployee,
		0,
		@TipinBank,
		@auto,
		@BookingNo
	)
	ELSE IF (@CustomerType = 3)
	insert into ServiceSale_Master(
		Service_No,
		Customer_Type,
		Customer_Id,
		Customer_Name,
		Account_No,
		Branch,
		Total_Amount,
		Discount, -- 🔹 Added column
		Active,
		Service_Person_Id,
		Sale_Date,
		PaymentMethod_Id,
		Reference_No,
		Cash_Amount,
		Bank_Amount,
		Credit_Amount,
		Start_Time,
		End_Time,
		AppointmentNo,
		Advance_Amount,
		Insert_User,
		Insert_Date,
		Update_User,
		Update_Date,
		Receive_Amount,
		IsEmployee,
		Redeem_Points,
		TipInBank,
		Auto_Manual,
		 BookingNo
	)
		values
		(
		@NextCode,
		3,
		@CustomerId,
		@CustomerName,
		@AccountNo,
		@BranchId,
		@Total,
		@Discount, -- 🔹 Added value
		1,
		0,
		@SaleDate,
		@PaymentMethodId,
		@ReferenceNo,
		@CashAmount,
		@BankAmount,
		@CreditAmount,
		@StartTime,
		@EndTime,
		@AppointmentNo,
		@AdvanceAmount,
		@InsertUser,
		SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time',
		NULL,
		NULL,
		@RecAmount,
		@Isemployee,
		@Points,
		@TipinBank,
		@auto,
		@BookingNo
	)

ELSE
	insert into ServiceSale_Master(
		Service_No,
		Customer_Type,
		Customer_Id,
		Customer_Name,
		Account_No,
		Branch,
		Total_Amount,
		Discount, -- 🔹 Added column
		Active,
		Service_Person_Id,
		Sale_Date,
		PaymentMethod_Id,
		Reference_No,
		Cash_Amount,
		Bank_Amount,
		Credit_Amount,
		Start_Time,
		End_Time,
		AppointmentNo,
		Advance_Amount,
		Insert_User,
		Insert_Date,
		Update_User,
		Update_Date,
		Receive_Amount,
		IsEmployee,
		Redeem_Points,
		TipInBank,
		Auto_Manual,
		 BookingNo
	)
		values
		(
		@NextCode,
		2,
		@CustomerId,
		@CustomerName,
		@AccountNo,
		@BranchId,
		@Total,
		@Discount, -- 🔹 Added value
		1,
		0,
		@SaleDate,
		@PaymentMethodId,
		@ReferenceNo,
		@CashAmount,
		@BankAmount,
		@CreditAmount,
		@StartTime,
		@EndTime,
		@AppointmentNo,
		@AdvanceAmount,
		@InsertUser,
		SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time',
		NULL,
		NULL,
		@RecAmount,
		@Isemployee,
		@Points,
		@TipinBank,
		@auto,
		@BookingNo
	)
Declare @Lastid int
set @Lastid = SCOPE_IDENTITY()
Declare @AccountId int
set @AccountId = (select Subsidiary_Account_Id from Subsidiary_Account where Account_No = @AccountNo)
IF (@AdvanceAmount > 0 AND @RecAmount = 0)
BEGIN
    IF (@PaymentMethodId = 0 OR @PaymentMethodId IS NULL)
    BEGIN
        SELECT TOP 1 @PaymentMethodId = ISNULL(PaymentMethod_Id, 0)
        FROM Booking_Master
        WHERE BookingNo = @BookingNo;
    END

    IF (@PaymentMethodId = 3)
    BEGIN
        SELECT @CashAmount = ISNULL(SUM(Amount), 0)
        FROM CashReceipt_Voucher
        WHERE Booking_Id = @BookingId AND Is_Advance = 1;

        SELECT @BankAmount = ISNULL(SUM(Amount), 0)
        FROM BankReceipt_Voucher
        WHERE Booking_Id = @BookingId AND Is_Advance = 1;

        IF (@CashAmount > 0)
        BEGIN
            SELECT @SalesAccountId = Subsidiary_Account_Id,
                   @SalesAccountNo = Account_No
            FROM Subsidiary_Account
            WHERE Subsidiary_Account_Title = 'Cash';

            SELECT @NextJVCode = 'JV-' + RIGHT('000000' + CAST(ISNULL(MAX(JournalVoucher_Id), 0) + 1 AS VARCHAR(6)), 6)
            FROM Journal_Voucher;

            INSERT INTO Journal_Voucher (
                JV_Code, DebitAccount_Id, CreditAccount_Id, Amount, Description,
                VoucherDate, Branch_Id, Active, Insert_User, Insert_Date
            )
            VALUES (
                @NextJVCode, @SalesAccountId, @AdvPayAccountId, @CashAmount,
                CONCAT('Advance adjusted (Cash) for booking #', @BookingNo),
                SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time', @BranchId, 1, @InsertUser, SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time'
            );
        END

        IF (@BankAmount > 0)
        BEGIN
            SELECT @SalesAccountId = Subsidiary_Account_Id,
                   @SalesAccountNo = Account_No
            FROM Subsidiary_Account
            WHERE Subsidiary_Account_Title = 'Bank';

            SELECT @NextJVCode = 'JV-' + RIGHT('000000' + CAST(ISNULL(MAX(JournalVoucher_Id), 0) + 1 AS VARCHAR(6)), 6)
            FROM Journal_Voucher;

            INSERT INTO Journal_Voucher (
                JV_Code, DebitAccount_Id, CreditAccount_Id, Amount, Description,
                VoucherDate, Branch_Id, Active, Insert_User, Insert_Date
            )
            VALUES (
                @NextJVCode, @SalesAccountId, @AdvPayAccountId, @BankAmount,
                CONCAT('Advance adjusted (Bank) for booking #', @BookingNo),
                SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time', @BranchId, 1, @InsertUser, SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time'
            );
        END

		 INSERT INTO General_Ledger (
                ServiceSale_Id, Booking_Id, Appointment_Id, Appointment_No,
                Account_No, Account_Id, Debit, Credit, Active,
                Insert_User, Insert_Date, Description, IsEmployee
            )
            VALUES
            (@LastId, @BookingId, @AppointmentId, @AppointmentNo,
             @AdvPayAccountNo, @AdvPayAccountId, (@BankAmount+@CashAmount), 0, 1,
             @InsertUser, SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time', CONCAT('Advance adjusted as income for Booking #', @BookingNo), @Isemployee)
            
    END
    ELSE
    BEGIN
        SELECT @SalesAccountId = Subsidiary_Account_Id,
               @SalesAccountNo = Account_No
        FROM Subsidiary_Account
        WHERE Subsidiary_Account_Title =
            CASE WHEN @PaymentMethodId = 1 THEN 'Cash'
                 WHEN @PaymentMethodId = 2 THEN 'Bank'
                 ELSE 'Service Income' END;

        SELECT @NextJVCode = 'JV-' + RIGHT('000000' + CAST(ISNULL(MAX(JournalVoucher_Id), 0) + 1 AS VARCHAR(6)), 6)
        FROM Journal_Voucher;

        INSERT INTO Journal_Voucher (
            JV_Code, DebitAccount_Id, CreditAccount_Id, Amount, Description,
            VoucherDate, Branch_Id, Active, Insert_User, Insert_Date
        )
        VALUES (
            @NextJVCode, @SalesAccountId, @AdvPayAccountId, @AdvanceAmount,
            CONCAT('Advance adjusted for fully paid booking #', @BookingNo),
            SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time', @BranchId, 1, @InsertUser, SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time'
        );

        INSERT INTO General_Ledger (
            ServiceSale_Id, Booking_Id, Appointment_Id, Appointment_No,
            Account_No, Account_Id, Debit, Credit, Active,
            Insert_User, Insert_Date, Description, IsEmployee
        )
        VALUES
        (@LastId, @BookingId, @AppointmentId, @AppointmentNo,
         @AdvPayAccountNo, @AdvPayAccountId, @AdvanceAmount, 0, 1,
         @InsertUser, SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time', CONCAT('Advance adjusted as income for Booking #', @BookingNo), @Isemployee)
    END
	 UPDATE Booking_Master
    SET Advance_Adjusted = 1
    WHERE Id = @BookingId
      AND BookingNo = @BookingNo
      AND Booking_status_Id = 2;
END

ELSE IF (@AdvanceAmount > 0)
    BEGIN
	
	IF (@PaymentMethodId = 3 )
		begin
			Declare @AccountIdBank int
			set @AccountIdBank = (select Subsidiary_Account_Id from Subsidiary_Account where Account_No = @AccountNoBank)
			insert into General_Ledger
		(
		Receiving_Id,
		ServiceSale_Id,
		Appointment_Id,
		Appointment_No,
		Account_No,
		Account_Id,
		Debit,
		Credit,
		Active,
		Insert_User,
		Insert_Date,
		Update_User,
		Update_Date,
		IsEmployee
		)
		values
		(
		NULL,
		@Lastid,
		@AppointmentId,
		@AppointmentNo,
		@AccountNo,
		@AccountId,
		@CashAmount,
		0,
		1,
		@InsertUser,
		SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time',
		NULL,
		NULL,
		@Isemployee
		)
			insert into General_Ledger
		(
		Receiving_Id,
		ServiceSale_Id,
		Appointment_Id,
		Appointment_No,
		Account_No,
		Account_Id,
		Debit,
		Credit,
		Active,
		Insert_User,
		Insert_Date,
		Update_User,
		Update_Date,
		IsEmployee
		)
		values
		(
		NULL,
		@Lastid,
		@AppointmentId,
		@AppointmentNo,
		@AccountNoBank,
		@AccountIdBank,
		@BankAmount,
		0,
		1,
		@InsertUser,
		SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time',
		NULL,
		NULL,
		@Isemployee
		)
			insert into General_Ledger
		(
		Receiving_Id,
		ServiceSale_Id,
		Appointment_Id,
		Appointment_No,
		Account_No,
		Account_Id,
		Debit,
		Credit,
		Active,
		Insert_User,
		Insert_Date,
		Update_User,
		Update_Date,
		IsEmployee
		)
		values
		(
		NULL,
		@Lastid,
		@AppointmentId,
		@AppointmentNo,
		@AdvPayAccountNo,
		@AdvPayAccountId,
		@AdvanceAmount,
		0,
		1,
		@InsertUser,
		SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time',
		NULL,
		NULL,
		@Isemployee
		)
		end
	ELSE
	BEGIN
		insert into General_Ledger
		(
		Receiving_Id,
		ServiceSale_Id,
		Appointment_Id,
		Appointment_No,
		Account_No,
		Account_Id,
		Debit,
		Credit,
		Active,
		Insert_User,
		Insert_Date,
		Update_User,
		Update_Date,
		IsEmployee
		)
		values
		(
		NULL,
		@Lastid,
		@AppointmentId,
		@AppointmentNo,
		@AccountNo,
		@AccountId,
		@RecAmount,
		0,
		1,
		@InsertUser,
		SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time',
		NULL,
		NULL,
		@Isemployee
		)
		insert into General_Ledger
		(
		Receiving_Id,
		ServiceSale_Id,
		Appointment_Id,
		Appointment_No,
		Account_No,
		Account_Id,
		Debit,
		Credit,
		Active,
		Insert_User,
		Insert_Date,
		Update_User,
		Update_Date,
		IsEmployee
		)
		values
		(
		NULL,
		@Lastid,
		@AppointmentId,
		@AppointmentNo,
		@AdvPayAccountNo,
		@AdvPayAccountId,
		@AdvanceAmount,
		0,
		1,
		@InsertUser,
		SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time',
		NULL,
		NULL,
		@Isemployee
		)
	END
	 UPDATE Booking_Master
    SET Advance_Adjusted = 1
    WHERE Id = @BookingId
      AND BookingNo = @BookingNo
      AND Booking_status_Id = 2;
END

ELSE
	BEGIN
	IF (@PaymentMethodId = 3)
	begin
	Declare @AccountIdBankk int
	set @AccountIdBankk = (select Subsidiary_Account_Id from Subsidiary_Account where Account_No = @AccountNoBank)
	insert into General_Ledger
	(
	Receiving_Id,
	ServiceSale_Id,
	Account_No,
	Account_Id,
	Debit,
	Credit,
	Active,
	Insert_User,
	Insert_Date,
	Update_User,
	Update_Date,
	IsEmployee
	)
	values
	(
	NULL,
	@Lastid,
	@AccountNo,
	@AccountId,
	@CashAmount,
	0,
	1,
	@InsertUser,
	SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time',
	NULL,
	NULL,
	@Isemployee
	)
	insert into General_Ledger
	(
	Receiving_Id,
	ServiceSale_Id,
	Account_No,
	Account_Id,
	Debit,
	Credit,
	Active,
	Insert_User,
	Insert_Date,
	Update_User,
	Update_Date,
	IsEmployee
	)
	values
	(
	NULL,
	@Lastid,
	@AccountNoBank,
	@AccountIdBankk,
	@BankAmount,
	0,
	1,
	@InsertUser,
	SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time',
	NULL,
	NULL,
	@Isemployee
	)
	end
ELSE IF (@PaymentMethodId = 5)
	begin
	Declare @AccountIdBankk1 int
	set @AccountIdBankk1 = (select Subsidiary_Account_Id from Subsidiary_Account where Account_No = @AccountNoBank)
	insert into General_Ledger
	(
	Receiving_Id,
	ServiceSale_Id,
	Account_No,
	Account_Id,
	Debit,
	Credit,
	Active,
	Insert_User,
	Insert_Date,
	Update_User,
	Update_Date,
	IsEmployee
	)
	values
	(
	NULL,
	@Lastid,
	@AccountNo,
	@AccountId,
	@CashAmount,
	0,
	1,
	@InsertUser,
	SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time',
	NULL,
	NULL,
	@Isemployee
	)
	insert into General_Ledger
	(
	Receiving_Id,
	ServiceSale_Id,
	Account_No,
	Account_Id,
	Debit,
	Credit,
	Active,
	Insert_User,
	Insert_Date,
	Update_User,
	Update_Date,
	IsEmployee
	)
	values
	(
	NULL,
	@Lastid,
	@AccountNoBank,
	@AccountIdBankk1,
	@CreditAmount,
	0,
	1,
	@InsertUser,
	SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time',
	NULL,
	NULL,
	@Isemployee
	)
	end
ELSE IF (@PaymentMethodId = 6)
	begin
	Declare @AccountIdBankk2 int
	set @AccountIdBankk2 = (select Subsidiary_Account_Id from Subsidiary_Account where Account_No = @AccountNoBank)
	insert into General_Ledger
	(
	Receiving_Id,
	ServiceSale_Id,
	Account_No,
	Account_Id,
	Debit,
	Credit,
	Active,
	Insert_User,
	Insert_Date,
	Update_User,
	Update_Date,
	IsEmployee
	)
	values
	(
	NULL,
	@Lastid,
	@AccountNo,
	@AccountId,
	@BankAmount,
	0,
	1,
	@InsertUser,
	SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time',
	NULL,
	NULL,
	@Isemployee
	)
	insert into General_Ledger
	(
	Receiving_Id,
	ServiceSale_Id,
	Account_No,
	Account_Id,
	Debit,
	Credit,
	Active,
	Insert_User,
	Insert_Date,
	Update_User,
	Update_Date,
	IsEmployee
	)
	values
	(
	NULL,
	@Lastid,
	@AccountNoBank,
	@AccountIdBankk2,
	@CreditAmount,
	0,
	1,
	@InsertUser,
	SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time',
	NULL,
	NULL,
	@Isemployee
	)
	end
ELSE IF (@PaymentMethodId = 7)
	begin
	Declare @AccountIdBankk3 int
	set @AccountIdBankk3 = (select Subsidiary_Account_Id from Subsidiary_Account where Account_No = @AccountNoBank)
	insert into General_Ledger
	(
	Receiving_Id,
	ServiceSale_Id,
	Account_No,
	Account_Id,
	Debit,
	Credit,
	Active,
	Insert_User,
	Insert_Date,
	Update_User,
	Update_Date,
	IsEmployee
	)
	values
	(
	NULL,
	@Lastid,
	@AccountNo,
	@AccountId,
	@BankAmount,
	0,
	1,
	@InsertUser,
	SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time',
	NULL,
	NULL,
	@Isemployee
	)
	insert into General_Ledger
	(
	Receiving_Id,
	ServiceSale_Id,
	Account_No,
	Account_Id,
	Debit,
	Credit,
	Active,
	Insert_User,
	Insert_Date,
	Update_User,
	Update_Date,
	IsEmployee
	)
	values
	(
	NULL,
	@Lastid,
	@AccountNoBank,
	@AccountIdBankk3,
	@CreditAmount,
	0,
	1,
	@InsertUser,
	SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time',
	NULL,
	NULL,
	@Isemployee
	)
	insert into General_Ledger
	(
	Receiving_Id,
	ServiceSale_Id,
	Account_No,
	Account_Id,
	Debit,
	Credit,
	Active,
	Insert_User,
	Insert_Date,
	Update_User,
	Update_Date,
	IsEmployee
	)
	values
	(
	NULL,
	@Lastid,
	(Select Account_No from Subsidiary_Account where Subsidiary_Account_Title = 'Cash'),
	1076,
	@CashAmount,
	0,
	1,
	@InsertUser,
	SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time',
	NULL,
	NULL,
	@Isemployee
	)
	end
ELSE
BEGIN
	insert into General_Ledger
	(
	Receiving_Id,
	ServiceSale_Id,
	Account_No,
	Account_Id,
	Debit,
	Credit,
	Active,
	Insert_User,
	Insert_Date,
	Update_User,
	Update_Date,
	IsEmployee
	)
	values
	(
	NULL,
	@Lastid,
	@AccountNo,
	@AccountId,
	@RecAmount,
	0,
	1,
	@InsertUser,
	SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time',
	NULL,
	NULL,
	@Isemployee
	)
	End
END	

-- Handle Discount General Ledger Entry using the existing SaleDiscount subsidiary account.
IF (@Discount > 0)
BEGIN
    DECLARE @SaleDiscountAccountId INT;
    DECLARE @SaleDiscountAccountNo VARCHAR(15);
    
    SELECT TOP (1)
           @SaleDiscountAccountId = Subsidiary_Account_Id,
           @SaleDiscountAccountNo = Account_No
    FROM Subsidiary_Account 
    WHERE Subsidiary_Account_Title = 'SaleDiscount'
      AND Active = 1
    ORDER BY Subsidiary_Account_Id;

    IF (@SaleDiscountAccountId IS NOT NULL)
    BEGIN
        INSERT INTO General_Ledger (
            ServiceSale_Id, Account_Id, Account_No, Debit, Credit, Active, 
            Insert_User, Insert_Date, IsEmployee, Description
        )
        VALUES (
            @Lastid, @SaleDiscountAccountId, @SaleDiscountAccountNo, @Discount, 0, 1,
            @InsertUser, SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time', @Isemployee, 'SaleDiscount'
        );
    END
    ELSE
    BEGIN
        RAISERROR('SaleDiscount subsidiary account is missing or inactive.', 16, 1);
        RETURN;
    END
END

Declare @TipAccountid int
Set @TipAccountid = (Select Subsidiary_Account_Id from Subsidiary_Account where Subsidiary_Account_Title = 'Tip In Bank')
Declare @TipAccountNo nvarchar(50)
Set @TipAccountNo = (Select Account_No from Subsidiary_Account where Subsidiary_Account_Title = 'Tip In Bank')
IF (@TipinBank > 0)  
BEGIN
Insert into General_Ledger (
Receiving_Id,
ServiceSale_Id,
ProductSale_Id,
Voucher_Id,
Voucher_No,
Appointment_Id,
Appointment_No,
Account_Id,
Account_No,
Description,
Debit,
Credit,
Active,
Insert_User,
Insert_Date,
Update_User,
Update_Date,
IsEmployee,
IsCBRV
)
Values
(
NULL,
@Lastid,
NULL,
NULL,
NULL,
NULL,
NULL,
@TipAccountid,
@TipAccountNo,
'Tip Received In Bank',
0,
@TipinBank,
1,
@InsertUser,
SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time',
NULL,
NULL,
0,
NULL
)
END
	
IF (@AppointmentNo <> '')
    BEGIN
        UPDATE Appointment_Master
        SET IsCompleted = 1
        WHERE Appointment_No = @AppointmentNo;
		Declare @recc int
		Set @recc =  (Select Reccuring_Days from Appointment_master where Appointment_No = @AppointmentNo)
		if (@recc > 0)
		begin
		EXEC RecurringAppointments @AppointmentNo
		end
    END
    UPDATE Booking_Master
    SET Booking_status_Id = 4
    WHERE Id = @BookingId
      AND BookingNo = @BookingNo
      AND Booking_status_Id = 2;
END
GO
