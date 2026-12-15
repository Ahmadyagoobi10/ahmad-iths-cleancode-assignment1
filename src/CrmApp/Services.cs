namespace CrmApp;

public interface ICustomerStatsService
{
    double GetTotalValue(IEnumerable<Customer> customers);
    string GetSummary(IEnumerable<Customer> customers);
}

public class CustomerStatsService : ICustomerStatsService
{
    public double GetTotalValue(IEnumerable<Customer> customers) => customers.Sum(c => c.DealValue);

    public string GetSummary(IEnumerable<Customer> customers)
    {
        int a = 0, b = 0, d = 0;
        double sa = 0, sb = 0, sd = 0;
        foreach (var x in customers)
        {
            if (x.Status == "Active") { a++; sa += x.DealValue; }
            else if (x.Status == "Lead") { b++; sb += x.DealValue; }
            else if (x.Status == "Lost") { d++; sd += x.DealValue; }
        }
        string r = "";
        if (a > 0) r += "Active: " + a + " st, snitt " + sa / a + "\n";
        if (b > 0) r += "Lead: " + b + " st, snitt " + sb / b + "\n";
        if (d > 0) r += "Lost: " + d + " st, snitt " + sd / d + "\n";
        return r;
    }
}

public interface ICustomerExporter
{
    string ExportCsv(IEnumerable<Customer> customers);
}

public class CsvCustomerExporter : ICustomerExporter
{
    public string ExportCsv(IEnumerable<Customer> customers)
    {
        var s = "id;namn;epost\n";
        foreach (var c in customers)
            s += c.Id + ";" + c.Name + ";" + c.Email + "\n";
        return s;
    }
}

public interface IMailService
{
    void SendWelcomeMail(Customer customer);
}

public class ConsoleMailService : IMailService
{
    public void SendWelcomeMail(Customer customer)
    {
        Console.WriteLine("Skickar mejl till " + customer.Email + ": Välkommen " + customer.Name);
    }
}
