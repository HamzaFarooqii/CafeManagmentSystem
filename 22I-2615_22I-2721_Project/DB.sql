
CREATE TABLE Customer(
    customer_id INT identity(1,1)PRIMARY KEY,
    name VARCHAR(100),
    contact VARCHAR(20),
    password VARCHAR(255)
);

CREATE TABLE Employee (
    employee_id INT identity(1,1) PRIMARY KEY,
    name VARCHAR(100),
    password VARCHAR(255),
    salary DECIMAL(10, 2), 
    hire_date DATE,
);

CREATE TABLE Orders (
    order_id INT PRIMARY KEY IDENTITY(1,1),
    delivery_time TIME,
    order_date DATE,
    order_time TIME,
	customer_id int,
	employee_id int,
	FOREIGN KEY (customer_id) REFERENCES Customer(customer_id),
	FOREIGN KEY (employee_id) REFERENCES Employee(employee_id)
);

CREATE TABLE Category (
    category_id INT PRIMARY KEY IDENTITY(1,1),
    name VARCHAR(100)
);



CREATE TABLE Product (
    product_id INT PRIMARY KEY IDENTITY(1,1),
    name VARCHAR(100),
    description VARCHAR(255),
    price DECIMAL(10, 2), -- Assuming price is stored as a decimal value
	category_id int,
		FOREIGN KEY (category_id) REFERENCES Category(category_id)
);

CREATE TABLE Menu (
    menu_id INT PRIMARY KEY IDENTITY(1,1),
    availability varchar(20),
);

CREATE TABLE Product_Menu (
    product_id INT,
    menu_id INT,
    FOREIGN KEY (product_id) REFERENCES Product(product_id),
    FOREIGN KEY (menu_id) REFERENCES Menu(menu_id)
);

CREATE TABLE Order_Items (
    order_id INT,
    product_id INT,
    quantity INT,
    FOREIGN KEY (order_id) REFERENCES Orders(order_id),
    FOREIGN KEY (product_id) REFERENCES Product(product_id)
);




CREATE TABLE [Admin] (
    admin_id INT PRIMARY KEY IDENTITY(1,1),
    name VARCHAR(100),
    password VARCHAR(255),
);


CREATE TABLE Feedback (
    feedback_id INT identity(1,1) PRIMARY KEY,
    date DATE,
    comments VARCHAR(255),
    rating INT,
    customer_id INT,
	order_id INT,
	employee_id int,
    FOREIGN KEY (customer_id) REFERENCES Customer(customer_id),
    FOREIGN KEY (order_id) REFERENCES Orders(order_id),
	FOREIGN KEY (employee_id) REFERENCES Employee(employee_id)
);




CREATE TABLE Discounts (
    discount_id INT PRIMARY KEY IDENTITY(1,1),
    disc_percentage DECIMAL(5, 2), -- Assuming discount percentage is stored as a decimal value
    description VARCHAR(255),
	product_id INT,
    FOREIGN KEY (product_id) REFERENCES Product(product_id)
);


CREATE TABLE Cart (
    cart_id INT PRIMARY KEY IDENTITY(1,1),
    customer_id INT,
    cart_date DATE,
    FOREIGN KEY (customer_id) REFERENCES Customer(customer_id)
);
CREATE TABLE Cart_Items (
    cart_id INT,
    product_id INT,
    quantity INT,
    FOREIGN KEY (cart_id) REFERENCES Cart(cart_id),
    FOREIGN KEY (product_id) REFERENCES Product(product_id)
);
CREATE TABLE Stock (
stock_id INT PRIMARY KEY,
    product_id INT ,
    quantity INT,
    low_stock_threshold INT,
    FOREIGN KEY (product_id) REFERENCES Product(product_id)
);

CREATE TABLE Employee_Stock (
    stock_id INT,
    employee_id INT,
    FOREIGN KEY (stock_id) REFERENCES Stock(stock_id),
    FOREIGN KEY (employee_id) REFERENCES Employee(employee_id)
);


CREATE TABLE Supplier (
    supplier_id INT PRIMARY KEY IDENTITY(1,1),
    name VARCHAR(100),
    contact VARCHAR(20),
	product_id int ,
	  FOREIGN KEY (product_id) REFERENCES Product(product_id),
);

CREATE TABLE Purchase (
    purchase_id INT PRIMARY KEY IDENTITY(1,1),
    unit_price DECIMAL(10, 2), -- Assuming unit price is stored as a decimal value
    quantity INT,
    total_price DECIMAL(10, 2), -- Assuming total price is stored as a decimal value
    purchase_date DATE,
	supplier_id int,
	employee_id int,
	FOREIGN KEY (supplier_id) REFERENCES Supplier(supplier_id),
	FOREIGN KEY (employee_id) REFERENCES Employee(employee_id),
);
CREATE TABLE Product_Purchase (
    product_id INT,
    purchase_id INT,
    FOREIGN KEY (product_id) REFERENCES Product(product_id),
    FOREIGN KEY (purchase_id) REFERENCES Purchase(purchase_id)
);


CREATE TABLE Payment (
    payment_id INT PRIMARY KEY IDENTITY(1,1),
    amount DECIMAL(10, 2), -- Assuming amount is stored as a decimal value
    payment_date DATE,
	order_id int,
	    FOREIGN KEY (order_id) REFERENCES Orders(order_id)
);


CREATE TABLE Employee_Schedule (
    schedule_id INT PRIMARY KEY IDENTITY(1,1),
    employee_id INT,
    admin_id INT,
    start_time TIME,
    end_time TIME,
    FOREIGN KEY (employee_id) REFERENCES Employee(employee_id),
    FOREIGN KEY (admin_id) REFERENCES Admin(admin_id)
);

CREATE TABLE Admin_Manages (
    admin_id INT,
    product_id INT,
    schedule_id INT,
    FOREIGN KEY (admin_id) REFERENCES Admin(admin_id),
    FOREIGN KEY (product_id) REFERENCES Product(product_id),
    FOREIGN KEY (schedule_id) REFERENCES Employee_Schedule(schedule_id)
);


CREATE TABLE [Days] (
    schedule_id INT,
    day VARCHAR(20),
    FOREIGN KEY (schedule_id) REFERENCES Employee_Schedule(schedule_id)
);


CREATE TABLE menu_customer (
    menu_id INT,
    customer_id INT,
    FOREIGN KEY (menu_id) REFERENCES Menu(menu_id),
    FOREIGN KEY (customer_id) REFERENCES Customer(customer_id)
);