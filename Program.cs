using blazorapp.Components;
using blazorapp.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient<MovimientoService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(15);
});

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();