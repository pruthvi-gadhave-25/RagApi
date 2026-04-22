using Microsoft.EntityFrameworkCore;
using Qdrant.Client.Grpc;
using RagApi.Data;
using RagApi.Services;
using RagApi.Services.Interface;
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
builder.Services.AddScoped<QdrantService>();
builder.Services.AddHttpClient();

builder.Services.Configure<QdrantOptions>(builder.Configuration.GetSection("Qdrant"));

builder.Services.AddSingleton<IQdrantService, QdrantService>();


//controllers
builder.Services.AddControllers();

var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var qdrant = scope.ServiceProvider.GetRequiredService<QdrantService>();

    //try
    //{
    //    var exists = await qdrant.Client.CollectionExistsAsync("rag_collection");
    //    if (!exists)
    //    {
    //        await qdrant.Client.CreateCollectionAsync("rag_collection", new VectorParams
    //        {
    //            Size = 1536,
    //            Distance = Distance.Cosine
    //        });
    //        Console.WriteLine("rag_collection created.");
    //    }
    //    else
    //    {
    //        Console.WriteLine("rag_collection already exists.");
    //    }
    //}
    //catch (Exception ex)
    //{
    //    Console.WriteLine($"Qdrant not available: {ex.Message}");
    //}
    try
    {
        await qdrant.EnsureCollectionAsync();
        Console.WriteLine("Qdrant collection ready.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Qdrant init failed: {ex.Message}");
    }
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
