CREATE VIEW OrderDetailsView AS
SELECT 
    oi.order_id,
    p.name AS ProductName,
    oi.quantity, 
    o.delivery_time, 
    o.order_time, 
    o.customer_id
FROM 
    Order_Items oi
INNER JOIN 
    Orders o ON oi.order_id = o.order_id
INNER JOIN 
    Product p ON oi.product_id = p.product_id;
GO

	CREATE VIEW OrderReportView AS
SELECT 
    Orders.order_id,
    Orders.delivery_time,
    Orders.order_date,
    Orders.order_time,
    Customer.name AS customer_name,
    Employee.name AS employee_name,
    Product.name AS product_name,
    Order_Items.quantity,
    Payment.amount AS total_amount
    Payment.amount AS total_amount
FROM 
    Orders
INNER JOIN 
    Customer ON Orders.customer_id = Customer.customer_id
INNER JOIN 
    Employee ON Orders.employee_id = Employee.employee_id
INNER JOIN 
    Order_Items ON Orders.order_id = Order_Items.order_id
INNER JOIN 
    Product ON Order_Items.product_id = Product.product_id
LEFT JOIN 
    Payment ON Orders.order_id = Payment.order_id;
GO

	CREATE VIEW View_Feedback AS
SELECT 
    f.feedback_id,
    f.date AS feedback_date,
    f.comments,
    f.rating,
    c.name AS customer_name,
    e.name AS employee_name,
    o.delivery_time AS order_delivery_time,
    o.order_date AS order_date,
    o.order_time AS order_time
FROM 
    Feedback f
LEFT JOIN 
    Customer c ON f.customer_id = c.customer_id
LEFT JOIN 
    Employee e ON f.employee_id = e.employee_id
LEFT JOIN 
    Orders o ON f.order_id = o.order_id;
