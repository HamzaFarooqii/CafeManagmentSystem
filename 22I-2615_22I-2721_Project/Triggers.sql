CREATE TRIGGER Prevent_MenuItem_Deletion
ON Product
INSTEAD OF DELETE
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @ProductId INT;
    SELECT @ProductId = deleted.product_id FROM deleted;

    IF EXISTS (SELECT 1 FROM Order_Items WHERE product_id = @ProductId)
    BEGIN
        RAISERROR('Cannot delete menu item because it is associated with active orders.', 16, 1);
    END
    ELSE
    BEGIN
        DELETE FROM Product WHERE product_id = @ProductId;
    END
END;
GO
CREATE TRIGGER Log_User_Signup
ON Customer
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CustomerId INT, @SignupDate DATETIME;
    SELECT @CustomerId = customer_id, @SignupDate = GETDATE() FROM inserted;

    -- Insert the signup details into the audit table
    INSERT INTO UserSignupAudit (customer_id, signup_date)
    VALUES (@CustomerId, @SignupDate);
END;
GO
CREATE TRIGGER PreventOrderDeletion
ON Orders
INSTEAD OF DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM deleted d JOIN Feedback f ON d.order_id = f.order_id)
    BEGIN
        RAISERROR ('Cannot delete orders with submitted feedback.', 16, 1);
    END
    ELSE
    BEGIN
        DELETE FROM Orders WHERE order_id IN (SELECT order_id FROM deleted);
    END
END;

