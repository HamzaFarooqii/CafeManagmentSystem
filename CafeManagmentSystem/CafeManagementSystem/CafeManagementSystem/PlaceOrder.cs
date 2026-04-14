using System;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CafeManagementSystem
{
    public partial class PlaceOrder : Form
    {
        private string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ProjectDB;Integrated Security=True;Encrypt=False";
        private int customerId;


        public PlaceOrder(int customerId)// getting customer id from when customer logins for use in orders
        {
            InitializeComponent();
            this.customerId = customerId;
            btnRemove.Click += btnRemove_Click;

            numericUpDownQuantity.ValueChanged += numericUpDownQuantity_ValueChanged;
        }

        private void btnAddToCart_Click(object sender, EventArgs e)// adding products to cart 
        {

            string productName = textBoxProductName.Text.Trim();
            int quantity = (int)numericUpDownQuantity.Value;


            int productId = GetProductIdByName(productName);
            if (productId != -1)
            {
                //if oroduct available add to cart
                AddToCart(productId, quantity);

                //total price
                decimal totalPrice = CalculateTotalPrice(productId, quantity);

                //pop-up message with product details and total price
                MessageBox.Show($"Product '{productName}' (Quantity: {quantity}) added to cart.\nTotal Price: ${totalPrice}");
            }
            else
            {
                MessageBox.Show("Incorrect Product Details. Please enter a valid product name.");
            }
        }

        // get product ID by name from the database
        private int GetProductIdByName(string productName)
        {

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT product_id FROM Product WHERE name = @ProductName";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ProductName", productName);
                    object result = command.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : -1;
                }
            }
        }

        //add product to cart
        private void AddToCart(int productId, int quantity)
        {
            int cartId = GetCartIdByCustomerId(customerId); // Retrieve cart ID for the current customer

            if (cartId == -1)
            {
                // create a new cart if one doesn't exist for the user
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string insertCartQuery = "INSERT INTO Cart (customer_id, cart_date) VALUES (@CustomerId, @CartDate); SELECT SCOPE_IDENTITY();";
                    using (SqlCommand command = new SqlCommand(insertCartQuery, connection))
                    {
                        command.Parameters.AddWithValue("@CustomerId", customerId);
                        command.Parameters.AddWithValue("@CartDate", DateTime.Today);
                        cartId = Convert.ToInt32(command.ExecuteScalar()); // get the cart_id
                    }
                }
            }

            //insert  item into the Cart_Items table using  cartId
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string insertCartItemQuery = "INSERT INTO Cart_Items (cart_id, product_id, quantity) VALUES (@CartId, @ProductId, @Quantity)";
                Console.WriteLine($"Cart ID: {cartId}, Product ID: {productId}, Quantity: {quantity}");

                using (SqlCommand command = new SqlCommand(insertCartItemQuery, connection))
                {
                    command.Parameters.AddWithValue("@CartId", cartId);
                    command.Parameters.AddWithValue("@ProductId", productId);
                    command.Parameters.AddWithValue("@Quantity", quantity);
                    command.ExecuteNonQuery();
                }
            }
        }

        // calculate total price based on product price and quantity
        private decimal CalculateTotalPrice(int productId, int quantity)
        {
            decimal productPrice;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT price FROM Product WHERE product_id = @ProductId";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ProductId", productId);
                    productPrice = Convert.ToDecimal(command.ExecuteScalar());
                }
            }
            // Calculate total price
            return productPrice * quantity;
        }

        // retrieve cart ID using customer ID from the database
        private int GetCartIdByCustomerId(int customerId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT cart_id FROM Cart WHERE customer_id = @CustomerId";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CustomerId", customerId);
                    object result = command.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : -1;
                }
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            // clearing text boxes
            textBoxProductName.Text = string.Empty;
            numericUpDownQuantity.Value = 1;
        }
        private void numericUpDownQuantity_ValueChanged(object sender, EventArgs e)
        {
            // quanitity cannot be zero 
            if (numericUpDownQuantity.Value <= 0)
            {
                MessageBox.Show("Quantity cannot be zero or negative. Please enter a valid quantity.", "Invalid Quantity", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numericUpDownQuantity.Value = 1;
            }
        }
        private void btnViewCart_Click(object sender, EventArgs e)
        {
            int cartId = GetCartIdByCustomerId(customerId);

            if (cartId != -1)
            {
                DataTable cartItems = GetCartItems(cartId);

                if (cartItems.Rows.Count > 0)
                {
                    string cartDetails = "Cart Items:\n\n";
                    decimal totalPrice = 0;

                    foreach (DataRow row in cartItems.Rows)
                    {
                        string productName = row["product_name"].ToString();
                        int quantity = Convert.ToInt32(row["quantity"]);
                        decimal unitPrice = Convert.ToDecimal(row["price"]);
                        decimal totalItemPrice = unitPrice * quantity;

                        cartDetails += $"{productName} (Quantity: {quantity}) - Unit Price: ${unitPrice} - Total Price: ${totalItemPrice}\n";

                        totalPrice += totalItemPrice;
                    }

                    cartDetails += $"\nTotal Cart Price: ${totalPrice}";

                    MessageBox.Show(cartDetails, "Cart Items", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Your cart is empty.", "Empty Cart", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("No cart found for this customer.", "No Cart", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private DataTable GetCartItems(int cartId)
        {
            DataTable cartItems = new DataTable();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"
                    SELECT Product.name AS product_name, CI.quantity, Product.price 
                    FROM Cart_Items CI
                    INNER JOIN (
                        SELECT product_id, name, price
                        FROM Product
                    ) Product ON CI.product_id = Product.product_id
                    WHERE CI.cart_id = @CartId";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@CartId", cartId);
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        adapter.Fill(cartItems);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while fetching cart items: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return cartItems;
        }

        private void btnClearCart_Click(object sender, EventArgs e)
        {
            int cartId = GetCartIdByCustomerId(customerId);

            if (cartId != -1)
            {
                if (MessageBox.Show("Are you sure you want to clear your cart?", "Clear Cart", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    ClearCartItems(cartId);
                    MessageBox.Show("Cart cleared successfully.", "Cart Cleared", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("No cart found for this customer.", "No Cart", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ClearCartItems(int cartId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string deleteQuery = "DELETE FROM Cart_Items WHERE cart_id = @CartId";

                using (SqlCommand command = new SqlCommand(deleteQuery, connection))
                {
                    command.Parameters.AddWithValue("@CartId", cartId);
                    command.ExecuteNonQuery();
                }
            }
        }
        private DataTable GetCartItems2(int cartId)
        {
            DataTable cartItems = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = @"SELECT product_id, quantity
                        FROM Cart_Items
                        WHERE cart_id = @CartId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CartId", cartId);
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(cartItems);
                }
            }

            return cartItems;
        }

        private DataTable GetCartItemsAndPrice(int cartId)
        {
            DataTable cartItems = new DataTable();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"
                    SELECT CI.product_id, CI.quantity, P.price 
                    FROM Cart_Items CI
                    INNER JOIN (
                        SELECT product_id, price
                        FROM Product
                    ) P ON CI.product_id = P.product_id
                    WHERE CI.cart_id = @CartId";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@CartId", cartId);
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        adapter.Fill(cartItems);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while fetching cart items and prices: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return cartItems;
        }



        private decimal CalculateTotalPrice(DataTable cartItems)
        {
            decimal totalPrice = 0;

            foreach (DataRow row in cartItems.Rows)
            {
                int quantity = Convert.ToInt32(row["quantity"]);
                decimal unitPrice = Convert.ToDecimal(row["price"]);
                totalPrice += unitPrice * quantity;
            }

            return totalPrice;
        }


        private void btnConfirmOrder_Click(object sender, EventArgs e)
        {
            //get date and time 
            DateTime orderDate = DateTime.Today;
            DateTime orderTime = DateTime.Now;

            //get employee id 
            int employeeId = GetRandomEmployeeId();

            //insert record into orders table
            int orderId = InsertOrder(orderDate, orderTime, customerId, employeeId);

            // get cart items of current customer
            DataTable cartItems = GetCartItems2(GetCartIdByCustomerId(customerId));

            //insert records into the Order_Items table for each cart item
            foreach (DataRow row in cartItems.Rows)
            {
                int productId = Convert.ToInt32(row["product_id"]);
                int quantity = Convert.ToInt32(row["quantity"]);


                if (IsProductValid(productId))
                {
                    InsertOrderItem(orderId, productId, quantity);
                }
                else
                {
                    MessageBox.Show($"Product with ID {productId} does not exist.", "Invalid Product", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            DataTable cartItems2 = GetCartItemsAndPrice(GetCartIdByCustomerId(customerId));

            //total price
            decimal totalPrice = CalculateTotalPrice(cartItems2);

            // total price dialog box
            MessageBox.Show($"Total Price: ${totalPrice}", "Total Price", MessageBoxButtons.OK, MessageBoxIcon.Information);

            //  paymentForm 
            Payment paymentForm = new Payment(totalPrice, orderId);
            paymentForm.ShowDialog();

            //clearing cart after order confirmation
            ClearCartItems(GetCartIdByCustomerId(customerId));

            MessageBox.Show("Order confirmed successfully.", "Order Confirmed", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        //check if productId exists in the Product table
        private bool IsProductValid(int productId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT COUNT(*) FROM Product WHERE product_id = @ProductId";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ProductId", productId);
                    int count = Convert.ToInt32(command.ExecuteScalar());
                    return count > 0;
                }
            }
        }


        private int GetRandomEmployeeId()
        {

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT TOP 1 employee_id FROM Employee ORDER BY NEWID()";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        //insert a record into the Orders table
        private int InsertOrder(DateTime orderDate, DateTime orderTime, int customerId, int employeeId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string insertOrderQuery = "INSERT INTO Orders (order_date, order_time, customer_id, employee_id) VALUES (@OrderDate, @OrderTime, @CustomerId, @EmployeeId); SELECT SCOPE_IDENTITY();";
                using (SqlCommand command = new SqlCommand(insertOrderQuery, connection))
                {
                    command.Parameters.AddWithValue("@OrderDate", orderDate);
                    command.Parameters.AddWithValue("@OrderTime", orderTime.TimeOfDay);
                    command.Parameters.AddWithValue("@CustomerId", customerId);
                    command.Parameters.AddWithValue("@EmployeeId", employeeId);
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        //insert a record into the Order_Items table
        private void InsertOrderItem(int orderId, int productId, int quantity)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string insertOrderItemQuery = "INSERT INTO Order_Items (order_id, product_id, quantity) VALUES (@OrderId, @ProductId, @Quantity)";
                using (SqlCommand command = new SqlCommand(insertOrderItemQuery, connection))
                {
                    command.Parameters.AddWithValue("@OrderId", orderId);
                    command.Parameters.AddWithValue("@ProductId", productId);
                    command.Parameters.AddWithValue("@Quantity", quantity);
                    command.ExecuteNonQuery();
                }
            }
        }

    }

}
