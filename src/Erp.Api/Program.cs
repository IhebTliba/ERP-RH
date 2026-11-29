using Erp.Modules.RH;
//using Erp.Modules.Projets;

var builder = WebApplication.CreateBuilder(args);

// Ajout des services des modules
builder.Services.AddRhModule();
//builder.Services.AddProjetsModule();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Mapping des endpoints des modules
app.MapRhEndpoints();
//app.MapProjetsEndpoints();

app.Run();