# Customer API - Melaine

Projeto desenvolvido como parte de avaliação técnica para uma vaga em backend .NET.

## Como rodar o projeto

Primeiro, restaure as dependências com o comando `dotnet restore`. Em seguida, aplique as migrations utilizando `dotnet ef database update --project Melaine.Infra --startup-project Melaine.Api`. Após isso, execute a aplicação com `dotnet run --project Melaine.Api`.

## Swagger

Com a aplicação em execução, verifique no terminal a URL exibida (ex: http://localhost:{porta}) e acesse /swagger.

Exemplo:
http://localhost:{porta}/swagger

## Exemplos de requests

Para criar um cliente, utilize o endpoint POST /api/customers com o seguinte JSON:

{
  "name": "Usuario Teste",
  "email": "usuario@email.com",
  "phone": "21999999999",
  "zipCode": "01001000",
  "number": "123",
  "complement": "Apto 1"
}

Para buscar um cliente específico, utilize GET /api/customers/{id}, substituindo {id} pelo identificador do cliente.

Para atualizar um cliente, utilize PUT /api/customers/{id} com o seguinte exemplo:

{
  "name": "Usuario Atualizado",
  "email": "usuario@email.com",
  "phone": "21988888888",
  "zipCode": "01001000",
  "number": "456",
  "complement": null
}

Para listar clientes com paginação:

GET /api/customers?page=1&pageSize=10

Para buscar clientes por nome ou email:

GET /api/customers?page=1&pageSize=10&query=usuario

Para utilizar filtros por estado ou cidade (dependendo do CEP cadastrado):

GET /api/customers?page=1&pageSize=10&state=SP&city=sao

Para remover um cliente, utilize DELETE /api/customers/{id}