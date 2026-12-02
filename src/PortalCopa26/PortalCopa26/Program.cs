using PortalCopa26.Components;
using PortalCopa26.Extensions;
using PortalCopa26.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddPortalCopaData(builder.Configuration, builder.Environment);
builder.Services.AddPortalCopaServices(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Carrega os títulos mundiais já no início: sem o arquivo, a aplicação não sobe (em vez de falhar só em /final).
app.Services.GetRequiredService<TitulosMundiais>();

await app.InitializeDatabaseAsync();

app.Run();
