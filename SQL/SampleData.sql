-- Sample Data Insert Script
USE [NeztamDb];
GO

-- Insert Sample Products
INSERT INTO [dbo].[Products] ([Name], [Description], [Price], [Quantity], [SKU])
VALUES
    ('Laptop Computer', 'High-performance laptop for business and gaming', 1299.99, 50, 'LAP-001'),
    ('Desktop Monitor', '27-inch 4K Ultra HD Monitor with HDR support', 399.99, 100, 'MON-001'),
    ('Wireless Keyboard', 'Ergonomic wireless keyboard with rechargeable battery', 79.99, 200, 'KEY-001'),
    ('Gaming Mouse', 'High-precision gaming mouse with customizable buttons', 59.99, 150, 'MOU-001'),
    ('USB-C Hub', '7-in-1 USB-C hub with multiple ports and charging', 49.99, 120, 'HUB-001'),
    ('Mechanical Keyboard', 'RGB mechanical keyboard with Cherry MX switches', 129.99, 80, 'KEY-002'),
    ('Wireless Headphones', 'Noise-cancelling wireless headphones with 30-hour battery', 199.99, 60, 'HEAD-001'),
    ('Laptop Stand', 'Adjustable aluminum laptop stand for desk', 39.99, 150, 'STAND-001');
GO

-- Verify inserts
SELECT * FROM [dbo].[Products];
GO
