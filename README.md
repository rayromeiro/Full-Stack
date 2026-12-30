# Sistema de gerenciamento de biblioteca

Aplicação ASP.NET Core MVC com Entity Framework Core, SQL Server, AutoMapper e arquitetura em camadas.

## Estrutura

- `Biblioteca.Dados`: entidades, contexto do EF Core, migrations e repositórios.
- `Full Stack 2`: aplicação MVC, ViewModels, mapeamentos, serviços, controllers e views.
- `Aluno`, `Livro` e `Emprestimo`: empréstimo vincula um aluno e um livro por chaves estrangeiras.

## Requisitos e execução

1. Instale o .NET SDK 10 e o SQL Server LocalDB (ou configure outra instância SQL Server).
2. Ajuste `ConnectionStrings:DefaultConnection` em `Full Stack 2/appsettings.json` se necessário.
3. Abra `Full Stack 2.slnx` no Visual Studio ou execute `dotnet run --project "Full Stack 2/Full Stack 2.csproj"`.
4. As migrations existentes são aplicadas automaticamente ao iniciar a aplicação.

## Funcionalidades

- Cadastro, consulta, edição e exclusão de alunos e livros.
- Cadastro, consulta, edição de empréstimos ativos, registro de devolução e exclusão de empréstimos.
- Ao emprestar, o estoque é reservado por uma atualização atômica que só ocorre se houver exemplares disponíveis. Devoluções e exclusões de empréstimos ativos repõem o estoque.
- Data Annotations validam os dados recebidos pelas telas; serviços aplicam regras de negócio e repositórios acessam o banco.
