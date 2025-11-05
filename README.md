Desafio .NET - Minimal API (CRUD de Tarefas)

Este projeto foi desenvolvido como parte do desafio de "Minimal APIs" do Bootcamp "Avanade - Back-end com .NET e IA" da DIO.

O objetivo foi construir uma API RESTful leve e moderna utilizando o padrão Minimal API do .NET 8. A API gerencia um simples CRUD (Criar, Ler, Atualizar, Apagar) para uma lista de "Tarefas".

Tecnologias Utilizadas

.NET 8 (C#)

Minimal APIs: Endpoints definidos diretamente no Program.cs usando app.MapGet(), app.MapPost(), app.MapPut() e app.MapDelete().

Entity Framework Core (EF Core) 8: Utilizado como ORM para a comunicação com o banco de dados.

SQL Server (LocalDB): Utilizado como banco de dados relacional.

Swagger/OpenAPI: Usado para documentação e teste interativo dos endpoints.

Injeção de Dependência: Usada para injetar o AppDbContext nos endpoints.

Funcionalidades Implementadas

A API expõe 5 endpoints RESTful para gerenciar Tarefas:

GET /tarefas: Lista todas as tarefas no banco de dados.

GET /tarefas/{id}: Busca uma tarefa específica pelo seu Id.

POST /tarefas: Cria uma nova tarefa.

PUT /tarefas/{id}: Atualiza uma tarefa existente (nome ou status de conclusão).

DELETE /tarefas/{id}: Apaga uma tarefa do banco de dados.

Como Executar o Projeto

Clone este repositório.

Abra um terminal na pasta raiz do projeto (DesafioMinimalAPI).

Importante: Execute o comando do Entity Framework para criar o banco de dados (MinimalApiDb) e a tabela (Tarefas):

dotnet ef database update


Execute o projeto:

dotnet run


O servidor será iniciado (ex: http://localhost:5235).

Acesse o Swagger (documentação interativa) no seu navegador para testar os endpoints:
http://localhost:5235/swagger