using Microsoft.EntityFrameworkCore;
using TireManagement.DAL.Database;
using TireManagement.DAL.Entities;
using TireManagement.DAL.Entities.Inventory;
using TireManagement.DAL.Entities.Products;
using TireManagement.DAL.Entities.Suppliers;
using TireManagement.DAL.Entities.Customers;
using TireManagement.DAL.Repos.Implementation;

// Intentionally fixed to a separate local demo database; never targets business data.
var options = new DbContextOptionsBuilder<ApplicationDbContext>()
    .UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=TireManagementPortfolioDemo;Trusted_Connection=True;TrustServerCertificate=True;")
    .Options;
await using var db = new ApplicationDbContext(options, null!);
await db.Database.EnsureCreatedAsync();
if (await db.Companies.AnyAsync() || await db.Products.AnyAsync())
{
    Console.WriteLine("Demo database already contains data. No records changed.");
    return;
}
var unit = new UnitOfWork(db);
var currency = new Currency { Code = "SAR", NameEn = "Saudi Riyal", IsActive = true };
var company = new Company { NameEn = "Demo Tire Trading", NameAr = "شركة الإطارات التجريبية", BaseCurrencyId = currency.Id };
var warehouse = unit.Warehouses.CreateWarehouse(new WarehouseDetails { Code = "DEMO-MAIN", NameEn = "Demo Main Warehouse", NameAr = "المستودع التجريبي", IsActive = true });
var category = Category.Create("PASSENGER", "Passenger tires", "إطارات سيارات", null, true);
var pcs = new Unit { Code = "PCS", NameEn = "Piece", NameAr = "قطعة", IsActive = true };
var supplier = unit.Suppliers.CreateSupplier(new SupplierDetails { NameEn = "Demo Tire Supplier", CurrencyId = currency.Id, IsActive = true });
var customer = unit.Customers.CreateCustomer(new CustomerDetails { Code = "DEMO-001", NameEn = "Demo Fleet Customer", IsActive = true });
db.AddRange(currency, company, warehouse, category, pcs, supplier, customer);
var names = new[] { "Touring Tire 205/55 R16", "City Tire 195/65 R15", "SUV Tire 265/65 R17", "All-season Tire 225/45 R18" };
for (var i = 0; i < names.Length; i++)
{
    var product = Product.Create($"DEMO-T{i + 1:00}", names[i], category.Id, null, pcs.Id, true);
    db.Add(product);
    db.Add(new WarehouseStock { WarehouseId = warehouse.Id, ProductId = product.Id, Quantity = 40 + i * 12, AverageCost = 180 + i * 35, LastCost = 180 + i * 35 });
}
await db.SaveChangesAsync();
Console.WriteLine("Fictional portfolio demo records created.");

