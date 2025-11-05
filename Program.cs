using Microsoft.EntityFrameworkCore;
using DesafioMinimalAPI.Data;
using Microsoft.AspNetCore.Mvc; // Necessário para [FromBody] e [FromRoute]

var builder = WebApplication.CreateBuilder(args);

// --- Registra o AppDbContext ---
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));
// --- FIM ---

// --- Serviços do Swagger ---
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// --- ENDPOINTS DA API DE TAREFAS (CRUD) ---

// 1. GET /tarefas (Listar todas as tarefas)
app.MapGet("/tarefas", async (AppDbContext context) =>
{
    // Busca todas as tarefas no banco de dados de forma assíncrona
    var tarefas = await context.Tarefas.ToListAsync();
    return Results.Ok(tarefas);
})
.WithName("GetTodasTarefas") // Nome para o Swagger
.WithTags("Tarefas"); // Agrupa no Swagger

// 2. GET /tarefas/{id} (Buscar tarefa por ID)
app.MapGet("/tarefas/{id}", async (int id, AppDbContext context) =>
{
    // Busca a tarefa pelo ID. Se não encontrar, retorna null.
    var tarefa = await context.Tarefas.FindAsync(id);

    // Se a tarefa for encontrada, retorna 200 OK com a tarefa.
    // Se for null, retorna 404 Not Found.
    return tarefa is not null ? Results.Ok(tarefa) : Results.NotFound();
})
.WithName("GetTarefaPorId")
.WithTags("Tarefas");

// 3. POST /tarefas (Criar uma nova tarefa)
app.MapPost("/tarefas", async ([FromBody] Tarefa novaTarefa, AppDbContext context) =>
{
    // Adiciona a nova tarefa ao DbContext
    context.Tarefas.Add(novaTarefa);
    
    // Salva as mudanças no banco de dados
    await context.SaveChangesAsync();

    // Retorna 201 Created com a tarefa criada e o link para ela
    return Results.CreatedAtRoute("GetTarefaPorId", new { id = novaTarefa.Id }, novaTarefa);
})
.WithName("CriarTarefa")
.WithTags("Tarefas");

// 4. PUT /tarefas/{id} (Atualizar uma tarefa)
app.MapPut("/tarefas/{id}", async (int id, [FromBody] Tarefa tarefaAtualizada, AppDbContext context) =>
{
    // Busca a tarefa existente pelo ID
    var tarefaExistente = await context.Tarefas.FindAsync(id);

    if (tarefaExistente is null)
    {
        // Se não encontrar, retorna 404 Not Found
        return Results.NotFound();
    }

    // Atualiza os campos da tarefa existente com os novos valores
    tarefaExistente.Nome = tarefaAtualizada.Nome;
    tarefaExistente.EstaCompleta = tarefaAtualizada.EstaCompleta;

    // Salva as mudanças no banco
    await context.SaveChangesAsync();

    // Retorna 204 No Content (sucesso, sem conteúdo para retornar)
    return Results.NoContent();
})
.WithName("AtualizarTarefa")
.WithTags("Tarefas");

// 5. DELETE /tarefas/{id} (Apagar uma tarefa)
app.MapDelete("/tarefas/{id}", async (int id, AppDbContext context) =>
{
    // Busca a tarefa pelo ID
    var tarefaParaApagar = await context.Tarefas.FindAsync(id);

    if (tarefaParaApagar is null)
    {
        // Se não encontrar, retorna 404 Not Found
        return Results.NotFound();
    }

    // Remove a tarefa do DbContext
    context.Tarefas.Remove(tarefaParaApagar);
    
    // Salva as mudanças (confirma a exclusão) no banco
    await context.SaveChangesAsync();

    // Retorna 204 No Content
    return Results.NoContent();
})
.WithName("ApagarTarefa")
.WithTags("Tarefas");

// --- FIM DOS ENDPOINTS ---

app.Run();