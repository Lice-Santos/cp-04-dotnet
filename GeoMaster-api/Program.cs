using Microsoft.OpenApi.Models;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(configutionSwagger => {

    configutionSwagger.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Api de Formas",
        Version = "v1",
        Description = "Uma API para calculos com formas geométricas.",

        Contact = new OpenApiContact
        {
            Name = "Alice DEV",
            Email = "rm559052@fiap.com"
        }
    });

    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    configutionSwagger.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(configutionSwagger => {
        configutionSwagger.SwaggerEndpoint("/swagger/v1/swagger.json", "API de Formas Geometricas v1");
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
