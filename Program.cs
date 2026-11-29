using GerenciamentoDeTarefasApi.Interface;
using GerenciamentoDeTarefasApi.Repository;
using GerenciamentoDeTarefasApi.Service;
using static GerenciamentoDeTarefasApi.Repository.TarefaRepository;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<ITarefaRepository, TarefaRepository>();
builder.Services.AddSingleton<TarefaService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();