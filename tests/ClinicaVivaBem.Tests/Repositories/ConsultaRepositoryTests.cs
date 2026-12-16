using ClinicaVivaBem.Models;
using ClinicaVivaBem.Repositories;
using ClinicaVivaBem.Tests.Infrastructure;

namespace ClinicaVivaBem.Tests.Repositories;

public sealed class ConsultaRepositoryTests : IDisposable
{
    private readonly SqliteDatabase _db = new();
    private readonly Consulta _houseMaria;
    private readonly Consulta _houseJoao;
    private readonly Consulta _greyMaria;

    public ConsultaRepositoryTests()
    {
        var house = _db.AddDoctor("Gregory House");
        var grey = _db.AddDoctor("Meredith Grey");
        var maria = _db.AddPatient("Maria da Silva");
        var joao = _db.AddPatient("João Pereira");

        // Inserted out of order on purpose: Search must sort by date.
        _greyMaria = _db.AddConsulta(grey, maria, new DateTime(2026, 3, 20, 9, 0, 0));
        _houseMaria = _db.AddConsulta(house, maria, new DateTime(2026, 3, 10, 14, 0, 0));
        _houseJoao = _db.AddConsulta(house, joao, new DateTime(2026, 3, 15, 23, 30, 0));
    }

    private async Task<int[]> SearchIds(ConsultationTableFilters filters)
    {
        await using var context = _db.NewContext();
        var result = await new ConsultaRepository(context).Search(filters);
        return result.Select(o => o.Id).ToArray();
    }

    [Fact]
    public async Task Search_without_filters_returns_everything_ordered_by_date()
    {
        var ids = await SearchIds(new ConsultationTableFilters());

        Assert.Equal([_houseMaria.Id, _houseJoao.Id, _greyMaria.Id], ids);
    }

    [Fact]
    public async Task Search_loads_doctor_and_patient()
    {
        await using var context = _db.NewContext();
        var result = await new ConsultaRepository(context).Search(new ConsultationTableFilters());

        Assert.All(result, o =>
        {
            Assert.NotNull(o.Doctor);
            Assert.NotNull(o.Patient);
        });
    }

    [Fact]
    public async Task Search_by_doctor_name_is_partial_and_case_insensitive()
    {
        var ids = await SearchIds(new ConsultationTableFilters { Doctor = "  HOUSE " });

        Assert.Equal([_houseMaria.Id, _houseJoao.Id], ids);
    }

    [Fact]
    public async Task Search_by_doctor_and_patient_combines_both_filters()
    {
        var ids = await SearchIds(new ConsultationTableFilters { Doctor = "house", Patient = "maria" });

        Assert.Equal([_houseMaria.Id], ids);
    }

    [Fact]
    public async Task Search_by_patient_only()
    {
        var ids = await SearchIds(new ConsultationTableFilters { Patient = "maria" });

        Assert.Equal([_houseMaria.Id, _greyMaria.Id], ids);
    }

    [Fact]
    public async Task Search_by_date_range_includes_the_whole_end_day()
    {
        var ids = await SearchIds(new ConsultationTableFilters
        {
            DateStart = new DateTime(2026, 3, 10),
            DateEnd = new DateTime(2026, 3, 15),
        });

        // 15/03 23:30 is inside a range that ends on 15/03.
        Assert.Equal([_houseMaria.Id, _houseJoao.Id], ids);
    }

    [Fact]
    public async Task Search_with_only_start_or_only_end_date()
    {
        Assert.Equal([_houseJoao.Id, _greyMaria.Id], await SearchIds(new ConsultationTableFilters { DateStart = new DateTime(2026, 3, 11) }));
        Assert.Equal([_houseMaria.Id], await SearchIds(new ConsultationTableFilters { DateEnd = new DateTime(2026, 3, 10) }));
    }

    [Fact]
    public async Task Search_with_same_start_and_end_returns_that_day()
    {
        var day = new DateTime(2026, 3, 20);

        Assert.Equal([_greyMaria.Id], await SearchIds(new ConsultationTableFilters { DateStart = day, DateEnd = day }));
    }

    public void Dispose() => _db.Dispose();
}
