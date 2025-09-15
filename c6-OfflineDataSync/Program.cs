using c6_OfflineDataSync;
using CommunityToolkit.Datasync.Server;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//https://learn.microsoft.com/en-za/sql/linux/sql-server-linux-docker-container-configure?view=sql-server-ver16&pivots=cs1-bash&culture=en-za&country=za
//docker run -e 'ACCEPT_EULA=Y' -e 'MSSQL_SA_PASSWORD=<password>' \
// -p 1433:1433 \
// -v sqlvolume:/var/opt/mssql \
// -d mcr.microsoft.com/mssql/server:2022-latest

// This error is caused by SQL Server enforcing SSL/TLS encryption, 
// but your client does not trust the server certificate. 
// To fix this for local development, you can disable encryption 
// in your connection string:
// Key change:
// Add Encrypt= False to your connection string.

var connectionString = @"Server=localhost,1433;Database=MyDatabase76;User Id=sa;Password=123Password;Trusted_Connection=False;MultipleActiveResultSets=true;Encrypt=False";
// var connectionString = @"Server=localhost,1433;Database=MyDatabase76;User Id=sa;Password=123Password;Trusted_Connection=False;MultipleActiveResultSets=true";
// var connectionString = @"Server=(localdb)\mssqllocaldb;Database=MyDatabase76;Trusted_Connection=True;MultipleActiveResultSets=true";
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddDatasyncServices();
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await context.InitializeDatabaseAsync().ConfigureAwait(false);
}

app.MapControllers();

app.Use(async (context, next) =>
{
    Console.WriteLine($"Request: {context.Request.Method} {context.Request.Path}");
    await next.Invoke();
});


app.Run();

