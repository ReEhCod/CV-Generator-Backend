using CvGenerator.Data;
using CvGenerator.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Microsoft.Extensions.Azure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Cv Generator API", Version = "v1" });
});

builder.Services.AddRouting(options => options.LowercaseUrls = true);

// Retrieving the connection string from the configuration
//var cvConstring = builder.Configuration.GetConnectionString("ConnectionString")
//    ?? throw new InvalidOperationException("Connection string 'ConnectionString' not found");

var dbConstring = builder.Configuration.GetConnectionString("SqlConString")
    ?? throw new InvalidOperationException("Connection string 'SqlConString' not found");

var blobConnectionString= builder.Configuration.GetConnectionString("BlobStorageConnection")
    ?? throw new InvalidOperationException("Connection string 'BlobStorageConnection' not found");

// Adding the DbContext service to the service collection
//builder.Services.AddDbContext<CvDbContext>(option =>
//{
//    option.UseSqlServer(cvConstring);
//});
builder.Services.AddDbContext<CvDbContext>(option =>
{
    option.UseSqlServer(dbConstring);
});


// Adding an exception filter to provide developer-friendly information for database exceptions
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddScoped<IResumeRepo, ResumeRepo>();
builder.Services.AddAzureClients(clientBuilder =>
{
    clientBuilder.AddBlobServiceClient(builder.Configuration["ConnectionStrings:BlobStorageConnection:blob"]!, preferMsi: true);
    clientBuilder.AddQueueServiceClient(builder.Configuration["ConnectionStrings:BlobStorageConnection:queue"]!, preferMsi: true);
});

var app = builder.Build();

app.UseCors(builder => builder
.AllowAnyOrigin()
.AllowAnyHeader()
.AllowAnyMethod());

// Configure the HTTP request pipeline.

    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Cv Generator API v1");
    });


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
