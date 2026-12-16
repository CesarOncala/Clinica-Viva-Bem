# Clínica Viva Bem (ASP.NET Core MVC)

Sistema web de agendamento de consultas para uma clínica, feito em **ASP.NET Core MVC (.NET 5)** com **Entity Framework Core** e **MySQL**. Tem cadastro de médicos e pacientes e agenda de consultas com filtros.

> 🇺🇸 English version below.

É a evolução do [Sistema-Clinica-Viva-Bem](https://github.com/CesarOncala/Sistema-Clinica-Viva-Bem), a versão de console original, agora como aplicação web com banco de dados.

## Funcionalidades

- **Médicos:** cadastro, edição e exclusão, com nome, telefone e especialidade (cardiologia, urologia, endocrinologia, ginecologia e psiquiatria).
- **Pacientes:** cadastro, edição e exclusão, com nome, endereço, telefone e data de nascimento.
- **Consultas:** agendamento ligando paciente e médico, com listagem filtrável por período, paciente e médico.
- Edição em modais, busca de médico e paciente com autocompletar (Select2), tabelas com DataTables e notificações com Toastr.
- Validação dos campos com Data Annotations e mensagens em português.

## Arquitetura

- **Controllers** finos, que devolvem views e JSON para as chamadas AJAX.
- **Repository pattern** com um repositório genérico (`Repository/Base`), que busca por expressão (`GetByFilter`), e repositórios específicos para consulta, médico e paciente.
- **EF Core Code First** com migrations e o provedor Pomelo para MySQL.

## Tecnologias

C# · ASP.NET Core MVC 5 · Entity Framework Core 5 · MySQL (Pomelo) · jQuery · DataTables · Select2 · Toastr · Bootstrap

## Como rodar

Pré-requisitos: .NET 5 SDK e um MySQL local.

1. Ajuste a connection string `Default` em `appsettings.json` com o seu usuário e senha do MySQL.
2. Crie o banco pelas migrations e rode:

```powershell
dotnet tool install --global dotnet-ef
dotnet ef database update
dotnet run
```

---

## 🇺🇸 English

A clinic appointment web app in **ASP.NET Core MVC (.NET 5)** with **EF Core + MySQL**. It manages doctors (with specialty), patients and appointments, with modal editing, Select2 autocomplete, DataTables listings filtered by date range, patient and doctor, and a generic repository pattern. Set the `Default` connection string in `appsettings.json`, run `dotnet ef database update`, then `dotnet run`. It evolved from the console version, [Sistema-Clinica-Viva-Bem](https://github.com/CesarOncala/Sistema-Clinica-Viva-Bem).
