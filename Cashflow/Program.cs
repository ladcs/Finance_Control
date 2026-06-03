using Cashflow.Core.Config;
using Cashflow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<Config>();

builder.Services.AddDbContext<CashflowDbContext>((sp, options) =>
{
    var config = sp.GetRequiredService<Config>();

    options.UseSqlServer(config.ConnectionString);
});

builder.Services.AddOpenApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<CashflowDbContext>();

    db.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.Run();