namespace CrmApp;

public interface ICrmService
{
    List<Customer> GetAll();
    Customer? GetById(int id);
    void Add(Customer c);
    void Update(Customer c);
    void Delete(int id);
    void Archive(int id);
    List<Customer> Search(string q);
    List<Note> GetNotes();
    void AddNote(Note n);
    void DeleteNote(int id);
    double GetTotalValue();
    void SendWelcomeMail(Customer c);
    string Stats();
    string ExportCsv();
}

public class CrmService : ICrmService
{
    private readonly ICustomerRepository _customers;
    private readonly INoteRepository _notes;
    private readonly ICustomerStatsService _stats;
    private readonly ICustomerExporter _exporter;
    private readonly IMailService _mail;

    public CrmService() : this(
        new InMemoryCustomerRepository(),
        new InMemoryNoteRepository(),
        new CustomerStatsService(),
        new CsvCustomerExporter(),
        new ConsoleMailService())
    {
    }

    public CrmService(
        ICustomerRepository customers,
        INoteRepository notes,
        ICustomerStatsService stats,
        ICustomerExporter exporter,
        IMailService mail)
    {
        _customers = customers;
        _notes = notes;
        _stats = stats;
        _exporter = exporter;
        _mail = mail;
    }

    public List<Customer> GetAll() => _customers.GetAll();

    public Customer? GetById(int id) => _customers.GetById(id);

    public void Add(Customer c)
    {
        if (_customers.GetAll().Any(x => x.Email == c.Email))
            throw new InvalidOperationException("E-post finns redan");
        c.Id = _customers.GetAll().Count + 1;
        _customers.Add(c);
    }

    public void Update(Customer c)
    {
        var old = GetById(c.Id);
        if (old == null) return;
        if (c.Email.Contains("@") == false)
            throw new InvalidOperationException("Ogiltig e-post");
        if (c.Name == "")
            throw new InvalidOperationException("Namn saknas");
        old.Name = c.Name;
        old.Email = c.Email;
        old.Company = c.Company;
        old.DealValue = c.DealValue;
    }

    public void Delete(int id) => _customers.Delete(id);

    public void Archive(int id) => GetById(id)?.Archive();

    public List<Customer> Search(string q)
    {
        return _customers.GetAll()
            .Where(c => c.Name.Contains(q) || c.Company.ToLower().Contains(q.ToLower()))
            .ToList();
    }

    public List<Note> GetNotes() => _notes.GetAll();

    public void AddNote(Note n)
    {
        n.Id = _notes.GetAll().Count + 1;
        _notes.Add(n);
    }

    public void DeleteNote(int id) => _notes.Delete(id);

    public double GetTotalValue() => _stats.GetTotalValue(_customers.GetAll());

    public void SendWelcomeMail(Customer c) => _mail.SendWelcomeMail(c);

    public string Stats() => _stats.GetSummary(_customers.GetAll());

    public string ExportCsv() => _exporter.ExportCsv(_customers.GetAll());
}
