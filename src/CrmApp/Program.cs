using CrmApp;
using CrmApp.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSingleton<ICustomerRepository, InMemoryCustomerRepository>();
builder.Services.AddSingleton<INoteRepository, InMemoryNoteRepository>();
builder.Services.AddSingleton<IPricingStrategy, StandardPricingStrategy>();
builder.Services.AddSingleton<IPricingStrategy, PremiumPricingStrategy>();
builder.Services.AddSingleton<IPricingStrategy, VipPricingStrategy>();
builder.Services.AddSingleton<PricingCalculator>();
builder.Services.AddScoped<ICustomerStatsService, CustomerStatsService>();
builder.Services.AddScoped<ICustomerExporter, CsvCustomerExporter>();
builder.Services.AddScoped<IMailService, ConsoleMailService>();
builder.Services.AddScoped<ICrmService, CrmService>();
builder.Services.AddSingleton<IPricingStrategy, PartnerPricingStrategy>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
