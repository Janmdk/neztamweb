using Microsoft.AspNetCore.Identity;
using NeztamWeb.Models;

namespace NeztamWeb.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            // Create default admin user
            var adminEmail = "admin@example.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = "admin",
                    Email = adminEmail,
                    FirstName = "Admin",
                    LastName = "User",
                    EmailConfirmed = true,
                    IsActive = true
                };

                var result = await userManager.CreateAsync(adminUser, "Admin@123");

                if (!result.Succeeded)
                {
                    foreach (var error in result.Errors)
                    {
                        Console.WriteLine($"Error creating admin user: {error.Description}");
                    }
                }
            }

            // Seed products if none exist
            if (!context.Products.Any())
            {
                var products = new List<Product>
                {
                    new Product
                    {
                        Name = "Laptop",
                        Description = "High-performance laptop for business and gaming",
                        Price = 1299.99m,
                        Quantity = 50,
                        SKU = "LAP-001"
                    },
                    new Product
                    {
                        Name = "Desktop Monitor",
                        Description = "27-inch 4K Ultra HD Monitor",
                        Price = 399.99m,
                        Quantity = 100,
                        SKU = "MON-001"
                    },
                    new Product
                    {
                        Name = "Wireless Keyboard",
                        Description = "Ergonomic wireless keyboard with rechargeable battery",
                        Price = 79.99m,
                        Quantity = 200,
                        SKU = "KEY-001"
                    },
                    new Product
                    {
                        Name = "Gaming Mouse",
                        Description = "High-precision gaming mouse with customizable buttons",
                        Price = 59.99m,
                        Quantity = 150,
                        SKU = "MOU-001"
                    },
                    new Product
                    {
                        Name = "USB-C Hub",
                        Description = "7-in-1 USB-C hub with multiple ports",
                        Price = 49.99m,
                        Quantity = 120,
                        SKU = "HUB-001"
                    }
                };

                context.Products.AddRange(products);
                context.SaveChanges();
            }

            // Seed sample orders if none exist
            if (!context.Orders.Any())
            {
                var orders = new List<Order>
                {
                    new Order
                    {
                        UserId = adminUser.Id,
                        OrderDate = DateTime.UtcNow.AddDays(-5),
                        TotalAmount = 1379.98m,
                        Status = "Delivered",
                        DeliveryAddress = "123 Main St, New York, NY",
                        DeliveryDate = DateTime.UtcNow.AddDays(-1)
                    },
                    new Order
                    {
                        UserId = adminUser.Id,
                        OrderDate = DateTime.UtcNow.AddDays(-2),
                        TotalAmount = 559.97m,
                        Status = "Processing",
                        DeliveryAddress = "456 Oak Ave, Los Angeles, CA"
                    },
                    new Order
                    {
                        UserId = adminUser.Id,
                        OrderDate = DateTime.UtcNow,
                        TotalAmount = 129.98m,
                        Status = "Pending",
                        DeliveryAddress = "789 Pine Rd, Chicago, IL"
                    }
                };

                context.Orders.AddRange(orders);
                context.SaveChanges();
            }
        }
    }
}
