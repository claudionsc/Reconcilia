var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Serve static files from wwwroot (Angular build output)
app.UseStaticFiles();
app.UseRouting();

app.UseAuthorization();

app.MapControllers();

// Fallback to index.html for SPA routing (client-side routes)
app.MapFallbackToFile("index.html");

app.Run();
