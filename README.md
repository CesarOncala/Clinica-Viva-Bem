# Clínica Viva Bem (ASP.NET Core MVC)

[![CI](https://github.com/CesarOncala/Clinica-Viva-Bem/actions/workflows/ci.yml/badge.svg)](https://github.com/CesarOncala/Clinica-Viva-Bem/actions/workflows/ci.yml)

Sistema web de agendamento de consultas para uma clínica, feito em **ASP.NET Core MVC (.NET 10)** com **Entity Framework Core 10** e **MySQL**. Tem cadastro de médicos e pacientes e agenda de consultas com filtros.

> 🇺🇸 English version below.

É a evolução do [Sistema-Clinica-Viva-Bem](https://github.com/CesarOncala/Sistema-Clinica-Viva-Bem), a versão de console original, agora como aplicação web com banco de dados.

## Funcionalidades

- **Médicos:** cadastro, edição e exclusão, com nome, telefone e especialidade (cardiologia, urologia, endocrinologia, ginecologia e psiquiatria).
- **Pacientes:** cadastro, edição e exclusão, com nome, endereço, telefone e data de nascimento.
- **Consultas:** agendamento ligando paciente e médico, com listagem filtrável por período, paciente e médico.
- Edição em modais, busca de médico e paciente com autocompletar (Select2), tabelas com DataTables e notificações com Toastr.
- Validação dos campos com Data Annotations e mensagens em português.

## Regras de negócio (agendamento)

Implementadas em `Services/AppointmentService.cs` e cobertas por testes:

1. Médico e paciente precisam existir.
2. Não é possível agendar no passado (nem mover uma consulta para o passado). Uma consulta antiga ainda pode ser editada se a data não mudar.
3. Cada consulta ocupa um horário de **30 minutos**: o mesmo médico não pode ter duas consultas sobrepostas.
4. O mesmo paciente também não pode ter duas consultas sobrepostas.
5. Cada médico atende no máximo **2 consultas por dia**.

Ao excluir um médico ou paciente, as consultas ligadas a ele também são excluídas (cascade).

## Arquitetura

```mermaid
flowchart LR
    Browser["Views Razor + jQuery<br/>DataTables · Select2 · Toastr"] -- "AJAX (JSON / partial views)" --> Controllers
    Controllers --> Service["AppointmentService<br/>(regras de agendamento)"]
    Controllers --> Repos["Repositórios<br/>Consulta · Doctor · Patient"]
    Service --> Repos
    Repos --> Base["Repository&lt;T&gt; genérico"]
    Base --> EF["EF Core 10<br/>DataBaseContext"]
    EF --> MySQL[("MySQL 8")]
```

- **Controllers** finos, que devolvem views, partial views (modais) e JSON para as chamadas AJAX.
- **Service** com as regras de agendamento (`AppointmentService`), usando `TimeProvider` para poder ser testado.
- **Repository pattern** com um repositório genérico (`Repositories/Base`), filtros por expressão traduzidos para SQL (`GetByFilter`) e repositórios específicos para consulta (filtros da listagem), médico e paciente (busca por nome).
- **EF Core Code First** com migrations e o provedor oficial `MySql.EntityFrameworkCore`; as migrations podem ser aplicadas no startup (`Database:MigrateOnStartup`).

```
src/ClinicaVivaBem/          aplicação web (Controllers, Services, Repositories, Data, Models, Views, wwwroot)
tests/ClinicaVivaBem.Tests/  testes xUnit (regras, repositórios e smoke tests HTTP)
```

## Tecnologias

C# · .NET 10 · ASP.NET Core MVC · Entity Framework Core 10 · MySQL 8 (`MySql.EntityFrameworkCore`) · jQuery · DataTables · Select2 · Toastr · Bootstrap · xUnit · Docker · GitHub Actions

## Como rodar

### Com Docker Compose (recomendado)

Sobe o MySQL 8 e a aplicação; as migrations são aplicadas quando o container da aplicação inicia.

```bash
cp .env.example .env      # troque as senhas
docker compose up --build
```

Acesse http://localhost:8080. As senhas ficam só no `.env`, que não vai para o git.

### Com o .NET SDK e um MySQL

Pré-requisitos: [.NET 10 SDK](https://dotnet.microsoft.com/download) e um MySQL 8 (pode ser só o banco do compose: `docker compose up db`).

O `appsettings.json` traz uma connection string de exemplo (`User=clinica;Password=change-me`), igual aos valores do `.env.example`. Para usar outra, não edite o arquivo: use user-secrets ou variável de ambiente.

```bash
# user-secrets (fica fora do repositório)
dotnet user-secrets set "ConnectionStrings:Default" "Server=localhost;Port=3306;Database=clinicavivabem;User=<usuario>;Password=<senha>" --project src/ClinicaVivaBem

# ou variável de ambiente
export ConnectionStrings__Default="Server=localhost;Port=3306;Database=clinicavivabem;User=<usuario>;Password=<senha>"
```

Crie o banco pelas migrations e rode:

```bash
dotnet tool restore
dotnet ef database update --project src/ClinicaVivaBem
dotnet run --project src/ClinicaVivaBem
```

Ou rode com `Database__MigrateOnStartup=true` para aplicar as migrations ao iniciar.

> As migrations foram recriadas na migração para o .NET 10 e o novo provedor MySQL. Um banco criado pelas migrations antigas (Pomelo) precisa ser recriado.

## Testes

```bash
dotnet test
```

Os testes usam **SQLite em memória** no lugar do MySQL, então não precisam de banco nem de Docker:

- regras de agendamento (`AppointmentService`) com relógio fixo;
- filtros da listagem de consultas e o repositório genérico;
- smoke tests com `WebApplicationFactory` (página inicial, telas e endpoints de listagem em JSON).

O CI (GitHub Actions) compila em Release, roda os testes, gera a imagem Docker e faz um smoke test do `docker compose` com MySQL de verdade.

## Licença

[MIT](LICENSE) © César Henrique Alves Oncala

---

## 🇺🇸 English

A clinic appointment web app built with **ASP.NET Core MVC (.NET 10)**, **EF Core 10** and **MySQL**. It manages doctors (with specialty), patients and appointments, with modal editing, Select2 autocomplete, DataTables listings filtered by date range, patient and doctor, and a generic repository pattern. It evolved from the console version, [Sistema-Clinica-Viva-Bem](https://github.com/CesarOncala/Sistema-Clinica-Viva-Bem).

### Features

- **Doctors:** create, edit and delete, with name, phone and specialty (cardiology, urology, endocrinology, gynecology and psychiatry).
- **Patients:** create, edit and delete, with name, address, phone and birth date.
- **Appointments:** schedule a patient with a doctor; the listing can be filtered by date range, patient and doctor.
- Modal forms, Select2 autocomplete, DataTables listings, Toastr notifications and Data Annotations validation.

### Scheduling rules

Implemented in `Services/AppointmentService.cs` and covered by tests:

1. The doctor and the patient must exist.
2. No appointments in the past (and an appointment cannot be moved into the past). A past appointment can still be edited as long as its date does not change.
3. Each appointment takes a **30-minute** slot: a doctor cannot have overlapping appointments.
4. A patient cannot have overlapping appointments either.
5. A doctor takes at most **2 appointments per day**.

Deleting a doctor or a patient also deletes their appointments (cascade).

### Architecture

Thin MVC controllers return views, partial views (modals) and JSON for the AJAX calls. Scheduling rules live in `AppointmentService` (using `TimeProvider`, so they are testable). Data access goes through a generic `Repository<T>` with expression filters translated to SQL, plus specific repositories for appointments (listing filters), doctors and patients (name search). EF Core Code First with migrations on Oracle's `MySql.EntityFrameworkCore` provider. See the Mermaid diagram above.

### Running

**Docker Compose (recommended)** starts MySQL 8 and the app, and applies the migrations when the app starts:

```bash
cp .env.example .env      # change the passwords
docker compose up --build
```

Then open http://localhost:8080. Passwords live only in `.env`, which is git-ignored.

**.NET SDK + MySQL:** you need the .NET 10 SDK and MySQL 8 (`docker compose up db` works). `appsettings.json` has a sample connection string (`User=clinica;Password=change-me`) that matches `.env.example`. To use other credentials, set them with user-secrets (`dotnet user-secrets set "ConnectionStrings:Default" "..." --project src/ClinicaVivaBem`) or the `ConnectionStrings__Default` environment variable instead of editing the file. Then:

```bash
dotnet tool restore
dotnet ef database update --project src/ClinicaVivaBem
dotnet run --project src/ClinicaVivaBem
```

Or set `Database__MigrateOnStartup=true` to apply migrations on startup.

> The migrations were recreated when moving to .NET 10 and the new MySQL provider, so a database created by the old (Pomelo) migrations has to be recreated.

### Tests

`dotnet test` runs the xUnit suite against **SQLite in-memory** instead of MySQL (no database or Docker needed): scheduling rules with a fixed clock, appointment listing filters and the generic repository, and `WebApplicationFactory` smoke tests (home page, screens and JSON list endpoints). CI (GitHub Actions) builds in Release, runs the tests, builds the Docker image and smoke-tests `docker compose` against a real MySQL.

### License

[MIT](LICENSE) © César Henrique Alves Oncala
