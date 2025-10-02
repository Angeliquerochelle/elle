CREATE PROCEDURE [dbo].[InsertOrder]
    @CustomerName NVARCHAR(100),
    @OrderNumber INT,
    @ProductType NVARCHAR(100),
    @ProductVariant NVARCHAR(100),
    @BatchCode NVARCHAR(100),
    @ProductUnit NVARCHAR(100),
    @ProductUnitValue NVARCHAR(100),
    @ProductQuantity INT,
    @Additional NVARCHAR(100),
    @AdditionalBatchCode NVARCHAR(100),
    @AdditionalUnit NVARCHAR(100),
    @AdditionalUnitValue NVARCHAR(100),
    @AdditionalQuantity INT,
    @ProductPrice DECIMAL(10, 2),
    @AdditionalProductPrice DECIMAL(10, 2),
    @ModePayment NVARCHAR(50)
AS
BEGIN
    DECLARE @AdditionalProductType NVARCHAR(100);
    DECLARE @ProductExpenses DECIMAL(18, 2);
    DECLARE @AdditionalExpenses DECIMAL(18, 2) = 0;
    DECLARE @TotalProductExpenses DECIMAL(18, 2);
    DECLARE @TotalAdditionalExpenses DECIMAL(18, 2);
    DECLARE @CurrentDateTime DATETIME;

    SET @CurrentDateTime = DATEADD(HOUR, 8, SYSUTCDATETIME());

    BEGIN TRANSACTION;

    BEGIN TRY
        SELECT @ProductExpenses = Expenses
        FROM Products
        WHERE [Name] = @ProductVariant
          AND [BatchCode] = @BatchCode
          AND [Type] = @ProductType
          AND [Unit] = @ProductUnit
          AND [UnitValue] = @ProductUnitValue;

        IF @ProductExpenses IS NULL
            THROW 50002, 'Product expenses not found for main product.', 1;

        IF @Additional IS NOT NULL AND @Additional != 'none'
        BEGIN
            SELECT @AdditionalExpenses = Expenses, @AdditionalProductType = [Type]
            FROM Products
            WHERE [Name] = @Additional
              AND [BatchCode] = @AdditionalBatchCode
              AND [Unit] = @AdditionalUnit
              AND [UnitValue] = @AdditionalUnitValue;

            IF @AdditionalExpenses IS NULL
                THROW 50003, 'Product expenses not found for additional product.', 1;
        END

        SET @TotalProductExpenses = @ProductExpenses * @ProductQuantity;

        IF @Additional IS NOT NULL AND @Additional != 'none'
        BEGIN
            SET @TotalAdditionalExpenses = @AdditionalExpenses * @AdditionalQuantity;
        END

        INSERT INTO Sales (CustomerName, OrderNumber, ProductType, BatchCode, Unit, UnitValue, 
                           ProductExpenses, Quantity, PaymentType, SaleDate, 
                           TotalAmount, ProductName)
        VALUES (@CustomerName, @OrderNumber, @ProductType, @BatchCode, @ProductUnit, @ProductUnitValue, 
                @TotalProductExpenses, @ProductQuantity, @ModePayment, 
                @CurrentDateTime, @ProductPrice * @ProductQuantity, @ProductVariant);

        IF @Additional IS NOT NULL AND @Additional != 'none'
        BEGIN
            INSERT INTO Sales (CustomerName, OrderNumber, ProductType, BatchCode, Unit, UnitValue, 
                               ProductExpenses, Quantity, PaymentType, SaleDate, 
                               TotalAmount, ProductName)
            VALUES (@CustomerName, @OrderNumber, @AdditionalProductType, @AdditionalBatchCode, @AdditionalUnit, @AdditionalUnitValue, 
                    @TotalAdditionalExpenses, @AdditionalQuantity, @ModePayment, 
                    @CurrentDateTime, @AdditionalProductPrice * @AdditionalQuantity, @Additional);
        END

        UPDATE Products
        SET Quantity = Quantity - @ProductQuantity,
            SoldProducts = SoldProducts + @ProductQuantity
        WHERE [Name] = @ProductVariant
          AND [Type] = @ProductType
          AND [BatchCode] = @BatchCode
          AND [Unit] = @ProductUnit
          AND [UnitValue] = @ProductUnitValue
          AND Quantity >= @ProductQuantity;

        IF @Additional IS NOT NULL AND @Additional != 'none'
        BEGIN
            UPDATE Products
            SET Quantity = Quantity - @AdditionalQuantity,
                SoldProducts = SoldProducts + @AdditionalQuantity
            WHERE [Name] = @Additional
              AND [BatchCode] = @AdditionalBatchCode
              AND [Unit] = @AdditionalUnit
              AND [UnitValue] = @AdditionalUnitValue
              AND Quantity >= @AdditionalQuantity;
        END

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
