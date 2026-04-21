using Microsoft.EntityFrameworkCore;
using RagApi.Data;
using RagApi.Services;
using System.IO;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var defaultDbPath = Path.Combine(AppContext.BaseDirectory, "rag.db");
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? $"Data Source={defaultDbPath}";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

//services
builder.Services.AddScoped<PdfService>();
builder.Services.AddScoped<ChunkService>();
builder.Services.AddScoped<UploadService>();
builder.Services.AddScoped<EmbeddingService>();
builder.Services.AddScoped<ChatService>();
builder.Services.AddScoped<LlmService>();
builder.Services.AddHttpClient(); 


//controllers
builder.Services.AddControllers();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
