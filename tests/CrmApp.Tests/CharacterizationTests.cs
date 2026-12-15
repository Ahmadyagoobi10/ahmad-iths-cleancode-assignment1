using CrmApp;

namespace CrmApp.Tests;

[Collection("Store")]
public class CharacterizationTests
{
    private readonly CrmService _svc = new();

    public CharacterizationTests()
    {
        Store.Customers = new List<Customer>
        {
            new Customer { Id = 1, Name = "Anna Exempel", Email = "anna@example.test", Company = "Exempel AB", Type = "Standard", Status = "Active", DealValue = 1000 },
            new Customer { Id = 2, Name = "Bo Testsson", Email = "bo@example.test", Company = "Testbolaget", Type = "VIP", Status = "Lead", DealValue = 500 },
            new Customer { Id = 3, Name = "Cecilia Lost", Email = "cecilia@example.test", Company = "Lost AB", Type = "Standard", Status = "Lost", DealValue = 200 }
        };
        Store.Notes = new List<Note>();
    }

    [Fact]
    public void Archive_sets_status_to_Arkiverad_for_standard_customer()
    {
        _svc.Archive(1);

        var customer = _svc.GetById(1);
        Assert.Equal("Arkiverad", customer?.Status);
    }

    [Fact]
    public void Update_modifies_existing_customer_fields()
    {
        var updated = new Customer
        {
            Id = 1,
            Name = "Anna Ny",
            Email = "ny@example.test",
            Company = "Nytt AB",
            DealValue = 2500
        };

        _svc.Update(updated);

        var customer = _svc.GetById(1);
        Assert.Equal("Anna Ny", customer?.Name);
        Assert.Equal("ny@example.test", customer?.Email);
        Assert.Equal("Nytt AB", customer?.Company);
        Assert.Equal(2500, customer?.DealValue);
    }

    [Fact]
    public void Update_throws_when_name_is_empty()
    {
        var invalid = new Customer { Id = 1, Name = "", Email = "anna@example.test" };

        Assert.Throws<InvalidOperationException>(() => _svc.Update(invalid));
    }

    [Fact]
    public void Add_throws_when_email_already_exists()
    {
        var duplicate = new Customer { Name = "Kopia", Email = "anna@example.test" };

        Assert.Throws<InvalidOperationException>(() => _svc.Add(duplicate));
    }

    [Fact]
    public void Notes_can_be_added_and_deleted()
    {
        _svc.AddNote(new Note { CustomerId = 1, Text = "Ring kund" });
        Assert.Single(_svc.GetNotes());

        _svc.DeleteNote(1);
        Assert.Empty(_svc.GetNotes());
    }

    [Fact]
    public void Stats_formats_active_lead_and_lost_averages()
    {
        var stats = _svc.Stats();

        Assert.Contains("Active: 1 st, snitt 1000", stats);
        Assert.Contains("Lead: 1 st, snitt 500", stats);
        Assert.Contains("Lost: 1 st, snitt 200", stats);
    }

    [Fact]
    public void ExportCsv_returns_semicolon_separated_header_and_rows()
    {
        var csv = _svc.ExportCsv();

        Assert.StartsWith("id;namn;epost\n1;Anna Exempel;anna@example.test\n", csv);
    }

    [Fact]
    public void Helpers_Fmt_adds_stars_based_on_customer_type()
    {
        Assert.Equal("Anna (AB)", Helpers.Fmt(new Customer { Name = "Anna", Company = "AB", Type = "Standard" }));
        Assert.Equal("* Bo (AB)", Helpers.Fmt(new Customer { Name = "Bo", Company = "AB", Type = "Premium" }));
        Assert.Equal("** Cecilia (AB)", Helpers.Fmt(new Customer { Name = "Cecilia", Company = "AB", Type = "VIP" }));
    }
}
