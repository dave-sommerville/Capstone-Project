using FinanceMarketSimulator.BLL.Services;
using FinanceMarketSimulator.DAL.Data;
using Microsoft.EntityFrameworkCore;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

string connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "DefaultConnection is missing."); 

// Connect to MySQL database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString)
    ));

// Register Personal Finance Services
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ITransactionService, TransactionService>();
builder.Services.AddScoped<IBudgetService, BudgetService>();
builder.Services.AddScoped<IReportService, ReportService>();

// Add authorization
builder.Services.AddAuthorization();

// Add controllers
builder.Services.AddControllers();
builder.Services.AddScoped<TradingService>();
builder.Services.AddScoped<PortfolioService>();
builder.Services.AddScoped<WalletService>();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

WebApplication app = builder.Build();

// Database connection test
app.MapGet("/api/database-test", async (ApplicationDbContext db) =>
{
    try
    {
       bool canConnect = await db.Database.CanConnectAsync();
        return Results.Ok(new
        {
            DatabaseConnected = canConnect,
            Message = canConnect
                ? "Successfully connected to MySQL!"
                : "Could not connect to MySQL."
        });
    }
    catch (Exception ex)
    {
        return Results.Problem(ex.Message);
    }
});

// Configure HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
