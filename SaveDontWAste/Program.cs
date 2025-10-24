using ceo.infra.DB;
using ceo.infra.repos;
using ECO.CORE.INTERFACE;
using ECOKHAERAPP.INTERFACE;
using ECOKHAERAPP.SERVICE;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrEmpty(connectionString))
{
    // Fallback connection string
    connectionString = "Data Source=ALI;Initial Catalog=SAVEdontwaste;Integrated Security=True;Trust Server Certificate=True";
}

builder.Services.AddDbContext<APPDB>(options =>
    options.UseSqlServer(connectionString));

// Add services to the container.
builder.Services.AddScoped<ICustommerRepo, CUstommerREPO>();
builder.Services.AddScoped<IOrderItem_REPo, OrderITemREPO>();
builder.Services.AddScoped<IProductRepo, ProductRepo>();
builder.Services.AddScoped<ICategoryREPO, CateGoryREPO>();
builder.Services.AddScoped<IOrderRepo, OrderRepo>();
builder.Services.AddScoped<IUserEComercerrepo, USERECOmercerREPO>();
builder.Services.AddScoped<ICartREPO, CartRepo>();
builder.Services.AddScoped<IShippingREPO, ShippingREpo>();
//builder.Services.AddScoped<IUserEcomercerSERV, UserEcomercerSERV>();
//builder.Services.AddScoped<IProductService, ProductService>();
//builder.Services.AddScoped<ICategeryService, CategoryService>();




// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
 
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseDeveloperExceptionPage();
 }

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
