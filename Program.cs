using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using System.Data.Common;
using UTMMRKT.Core.Repositories;
using UTMMRKT.Infrastructure;
using UTMMRKT.Application;
using UTMMRKT.Core.Entities;
using UTMMRKT.Core.UseCases;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

// .NET 10 Modern CLI Entry Point
var builder = Host.CreateApplicationBuilder(args);

// --- Configuration ---
builder.Configuration.AddUserSecrets<Program>();

// --- Service Registration ---
builder.Services.AddInfrastructureServices(builder.Configuration);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string not found.");

builder.Services.AddApplicationServices(connectionString);

using IHost host = builder.Build();

await RunConsoleAppAsync(host.Services, 
    host.Services.GetRequiredService<IHostApplicationLifetime>().ApplicationStopping);

static async Task RunConsoleAppAsync(IServiceProvider services, CancellationToken ct)
{
    Console.OutputEncoding = Encoding.UTF8;
    
    await CheckDatabaseConnectionAsync(services, ct);

    Console.Clear();
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine(
        """
        =======================================
               UTM Market Product Manager
        =======================================
        """);
    Console.ResetColor();

    while (!ct.IsCancellationRequested)
    {
        DisplayMainMenu();
        Console.Write("Enter your choice: ");
        var choice = Console.ReadLine();

        try
        {
            await HandleMainMenuChoiceAsync(choice, services, ct);
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("\nOperation cancelled.");
            break;
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\nAn unexpected error occurred: {ex.Message}");
            Console.ResetColor();
        }
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
        Console.Clear();
    }

    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("\nExiting UTM Market Product Manager. Goodbye!");
    Console.ResetColor();
}

static void DisplayMainMenu()
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine(
        """
        --- Main Menu ---
        1. List All Products
        2. Get Product by ID
        3. Register New Product
        4. Check Low Stock Products
        5. Consult Sales by Date
        6. Register New Customer
        7. View All Customers
        8. Search for Customer by ID
        9. Register New Sale
        10. View All Sales
        11. Search Sale by ID
        12. Exit
        -----------------
        """);
    Console.ResetColor();
}

static async Task HandleMainMenuChoiceAsync(string? choice, IServiceProvider services, CancellationToken ct)
{
    switch (choice)
    {
        case "1": await ListAllProductsAsync(services, ct); break;
        case "2": await GetProductByIdAsync(services, ct); break;
        case "3": await RegisterNewProductAsync(services, ct); break;
        case "4": await CheckLowStockProductsAsync(services, ct); break;
        case "5": await ConsultSalesByDateAsync(services, ct); break;
        case "6": await RegisterNewCustomerAsync(services, ct); break;
        case "7": await ViewAllCustomersAsync(services, ct); break;
        case "8": await SearchCustomerByIdAsync(services, ct); break;
        case "9": await RegisterNewSaleAsync(services, ct); break;
        case "10": await ViewAllSalesAsync(services, ct); break;
        case "11": await SearchSaleByIdAsync(services, ct); break;
        case "12": throw new OperationCanceledException("User initiated exit.");
        default:
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Invalid choice. Please try again.");
            Console.ResetColor();
            break;
    }
}

static async Task RegisterNewCustomerAsync(IServiceProvider services, CancellationToken ct)
{
    Console.Clear();
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("--- Register New Customer ---");
    Console.ResetColor();

    string? fullName, email;

    while (true)
    {
        Console.Write("Full name: ");
        fullName = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(fullName)) break;
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Full name cannot be empty.");
        Console.ResetColor();
    }

    while (true)
    {
        Console.Write("Email: ");
        email = Console.ReadLine()?.Trim();
        if (!string.IsNullOrWhiteSpace(email) && Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) break;
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Invalid email format. Must contain '@' and a '.' after it.");
        Console.ResetColor();
    }

    await using var scope = services.CreateAsyncScope();
    var registerCustomerUseCase = scope.ServiceProvider.GetRequiredService<IRegisterCustomerUseCase>();

    try
    {
        var newCustomer = new Customer(0, fullName!, email!);
        var registered = await registerCustomerUseCase.ExecuteAsync(newCustomer, ct);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\n✔ Customer successfully registered. ID: {registered.CustomerID}");
        Console.ResetColor();
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"\n✘ Error: {ex.Message}");
        Console.ResetColor();
    }
}

static async Task RegisterNewSaleAsync(IServiceProvider services, CancellationToken ct)
{
    Console.Clear();
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("--- Register New Sale ---");
    Console.ResetColor();

    await using var scope = services.CreateAsyncScope();
    var createSaleUseCase = scope.ServiceProvider.GetRequiredService<ICreateSaleUseCase>();
    var productRepo = scope.ServiceProvider.GetRequiredService<IProductRepository>();
    var customerRepo = scope.ServiceProvider.GetRequiredService<ICustomerRepository>();

    int customerId = 0;
    while (true)
    {
        Console.Write("Enter Customer ID (or 0 for Anonymous): ");
        if (int.TryParse(Console.ReadLine(), out customerId))
        {
            if (customerId < 0)
            {
                Console.WriteLine("ID cannot be negative.");
                continue;
            }
            if (customerId > 0)
            {
                var customer = await customerRepo.GetByIdAsync(customerId, ct);
                if (customer == null)
                {
                    Console.WriteLine("Customer not found.");
                    continue;
                }
                Console.WriteLine($"Customer: {customer.FullName}");
            }
            break;
        }
        Console.WriteLine("Invalid input. Please enter a positive integer.");
    }

    // Folio is auto-generated in the Sale constructor
    var sale = new Sale(0) { ClienteID = customerId > 0 ? customerId : null };
    
    while (true)
    {
        Console.WriteLine("\n--- Add Products to Sale ---");
        Console.Write("Enter Product ID (or 0 to finish): ");
        if (!int.TryParse(Console.ReadLine(), out int productId) || productId < 0)
        {
            Console.WriteLine("Invalid ID.");
            continue;
        }

        if (productId == 0)
        {
            if (sale.Details.Count == 0)
            {
                Console.WriteLine("You must add at least one product.");
                continue;
            }
            break;
        }

        var product = await productRepo.GetByIdAsync(productId, ct);
        if (product == null)
        {
            Console.WriteLine("Product not found.");
            continue;
        }

        Console.WriteLine($"Product: {product.Name} | Price: {product.Price:C} | Stock: {product.Stock}");
        Console.Write("Quantity: ");
        if (!int.TryParse(Console.ReadLine(), out int qty) || qty <= 0)
        {
            Console.WriteLine("Quantity must be greater than 0.");
            continue;
        }

        if (qty > product.Stock)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Error: Not enough stock. Available: {product.Stock}");
            Console.ResetColor();
            continue;
        }

        sale.Details.Add(new SaleDetail(product, qty));
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Product added to sale.");
        Console.ResetColor();
    }

    try
    {
        Console.WriteLine("\nProcessing sale...");
        var created = await createSaleUseCase.ExecuteAsync(sale, ct);
        
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\n✔ Sale successfully registered!");
        Console.WriteLine($"Folio: {created.Folio}");
        Console.WriteLine($"ID: {created.SaleID}");
        Console.WriteLine($"Total Items: {created.TotalItems}");
        Console.WriteLine($"Total Sale: {created.TotalSale:C}");
        Console.ResetColor();
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"\n✘ Error recording the sale: {ex.Message}");
        Console.ResetColor();
    }
}

static async Task ListAllProductsAsync(IServiceProvider services, CancellationToken ct)
{
    Console.Clear();
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("--- All Products ---");
    Console.ResetColor();

    await using var scope = services.CreateAsyncScope();
    var getAllProductsUseCase = scope.ServiceProvider.GetRequiredService<IGetAllProductsUseCase>();

    var anyProducts = false;
    await foreach (var product in getAllProductsUseCase.ExecuteAsync(ct).WithCancellation(ct))
    {
        anyProducts = true;
        Console.WriteLine($"ID: {product.ProductID} | Name: {product.Name} | SKU: {product.SKU} | Stock: {product.Stock} | Price: {product.Price:C}");
    }

    if (!anyProducts) Console.WriteLine("No products found.");
}

static async Task GetProductByIdAsync(IServiceProvider services, CancellationToken ct)
{
    Console.Clear();
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("--- Get Product by ID ---");
    Console.ResetColor();

    Console.Write("Enter Product ID: ");
    if (!int.TryParse(Console.ReadLine(), out var id) || id <= 0)
    {
        Console.WriteLine("Invalid ID.");
        return;
    }

    await using var scope = services.CreateAsyncScope();
    var getProductByIdUseCase = scope.ServiceProvider.GetRequiredService<IGetProductByIdUseCase>();

    var product = await getProductByIdUseCase.ExecuteAsync(id, ct);
    if (product != null)
    {
        Console.WriteLine($"ID: {product.ProductID}\nName: {product.Name}\nStock: {product.Stock}\nPrice: {product.Price:C}");
    }
    else
    {
        Console.WriteLine("Product not found.");
    }
}

static async Task RegisterNewProductAsync(IServiceProvider services, CancellationToken ct)
{
    Console.Clear();
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("--- Register New Product ---");
    Console.ResetColor();

    Console.Write("Name: "); string? name = Console.ReadLine();
    Console.Write("SKU: "); string? sku = Console.ReadLine();
    Console.Write("Price: "); decimal.TryParse(Console.ReadLine(), out decimal price);
    Console.Write("Stock: "); int.TryParse(Console.ReadLine(), out int stock);

    if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(sku)) return;

    var newProduct = new Product(0, name, sku, "") { Price = price, Stock = stock };

    await using var scope = services.CreateAsyncScope();
    var createProductUseCase = scope.ServiceProvider.GetRequiredService<ICreateProductUseCase>();

    try
    {
        var created = await createProductUseCase.ExecuteAsync(newProduct, ct);
        Console.WriteLine($"Product created with ID: {created.ProductID}");
    }
    catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); }
}

static async Task CheckLowStockProductsAsync(IServiceProvider services, CancellationToken ct)
{
    Console.Clear();
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("--- Low Stock Alert ---");
    Console.ResetColor();

    Console.Write("Threshold (default 10): ");
    if (!int.TryParse(Console.ReadLine(), out int threshold)) threshold = 10;

    await using var scope = services.CreateAsyncScope();
    var lowStockUseCase = scope.ServiceProvider.GetRequiredService<ILowStockAlertUseCase>();

    await foreach (var product in lowStockUseCase.ExecuteAsync(threshold, ct).WithCancellation(ct))
    {
        Console.WriteLine($"ID: {product.ProductID} | Name: {product.Name} | Stock: {product.Stock}");
    }
}

static async Task ConsultSalesByDateAsync(IServiceProvider services, CancellationToken ct)
{
    Console.Clear();
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("--- Sales by Date ---");
    Console.ResetColor();

    Console.Write("Start Date (dd/MM/yyyy): ");
    DateTime.TryParseExact(Console.ReadLine(), "dd/MM/yyyy", null, DateTimeStyles.None, out DateTime start);
    Console.Write("End Date (dd/MM/yyyy): ");
    DateTime.TryParseExact(Console.ReadLine(), "dd/MM/yyyy", null, DateTimeStyles.None, out DateTime end);

    await using var scope = services.CreateAsyncScope();
    var fetchSalesUseCase = scope.ServiceProvider.GetRequiredService<IFetchSalesByFilterUseCase>();

    var filter = new SaleFilter(StartDate: start, EndDate: end.AddDays(1).AddTicks(-1));
    await foreach (var sale in fetchSalesUseCase.ExecuteAsync(filter, ct).WithCancellation(ct))
    {
        Console.WriteLine($"ID: {sale.SaleID} | Folio: {sale.Folio} | Date: {sale.SaleDate:dd/MM/yyyy} | Total: {sale.TotalSale:C}");
    }
}

static async Task ViewAllCustomersAsync(IServiceProvider services, CancellationToken ct)
{
    Console.Clear();
    await using var scope = services.CreateAsyncScope();
    var useCase = scope.ServiceProvider.GetRequiredService<IFetchAllCustomersUseCase>();
    await foreach (var c in useCase.ExecuteAsync(ct).WithCancellation(ct))
    {
        Console.WriteLine($"ID: {c.CustomerID} | Name: {c.FullName} | Email: {c.Email}");
    }
}

static async Task SearchCustomerByIdAsync(IServiceProvider services, CancellationToken ct)
{
    Console.Clear();
    Console.Write("Customer ID: ");
    int.TryParse(Console.ReadLine(), out int id);
    await using var scope = services.CreateAsyncScope();
    var useCase = scope.ServiceProvider.GetRequiredService<IFetchCustomerByIdUseCase>();
    try
    {
        var c = await useCase.ExecuteAsync(id, ct);
        if (c != null) Console.WriteLine($"ID: {c.CustomerID}\nName: {c.FullName}\nEmail: {c.Email}");
    }
    catch { Console.WriteLine("Not found."); }
}

static async Task ViewAllSalesAsync(IServiceProvider services, CancellationToken ct)
{
    Console.Clear();
    await using var scope = services.CreateAsyncScope();
    var useCase = scope.ServiceProvider.GetRequiredService<IFetchAllSalesUseCase>();
    await foreach (var s in useCase.ExecuteAsync(ct).WithCancellation(ct))
    {
        var customerInfo = s.Customer != null ? $" | Customer: {s.Customer.FullName}" : " | Customer: Anonymous";
        Console.WriteLine($"ID: {s.SaleID} | Folio: {s.Folio} | Total: {s.TotalSale:C}{customerInfo}");
    }
}

static async Task SearchSaleByIdAsync(IServiceProvider services, CancellationToken ct)
{
    Console.Clear();
    Console.Write("Sale ID: ");
    int.TryParse(Console.ReadLine(), out int id);
    await using var scope = services.CreateAsyncScope();
    var useCase = scope.ServiceProvider.GetRequiredService<IFetchSaleByIdUseCase>();
    try
    {
        var s = await useCase.ExecuteAsync(id, ct);
        if (s != null)
        {
            var customerInfo = s.Customer != null ? $"{s.Customer.FullName} ({s.Customer.Email})" : "Anonymous";
            Console.WriteLine($"ID: {s.SaleID}\nFolio: {s.Folio}\nCustomer: {customerInfo}\nTotal: {s.TotalSale:C}");
            foreach (var d in s.Details) Console.WriteLine($"  - {d.Product.Name} x {d.Quantity}");
        }
    }
    catch { Console.WriteLine("Not found."); }
}

static async Task CheckDatabaseConnectionAsync(IServiceProvider services, CancellationToken ct)
{
    try
    {
        await using var scope = services.CreateAsyncScope();
        var factory = scope.ServiceProvider.GetRequiredService<IDbConnectionFactory>();
        using var conn = factory.CreateConnection();
        if (conn is DbConnection dbConn) await dbConn.OpenAsync(ct);
        else conn.Open();
        Console.WriteLine("Connection successful!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Connection failed: {ex.Message}");
        Environment.Exit(1);
    }
}

public class ApplicationInfo
{
    public string Version
    {
        get => field ?? "Unknown";
        set => field = value?.Trim() ?? "0.0.0";
    }
}
