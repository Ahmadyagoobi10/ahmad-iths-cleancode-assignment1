namespace CrmApp;

public interface ICustomerRepository
{
    List<Customer> GetAll();
    Customer? GetById(int id);
    void Add(Customer customer);
    void Delete(int id);
}

public interface INoteRepository
{
    List<Note> GetAll();
    void Add(Note note);
    void Delete(int id);
}

public class InMemoryCustomerRepository : ICustomerRepository
{
    public List<Customer> GetAll() => Store.Customers;

    public Customer? GetById(int id) => Store.Customers.FirstOrDefault(c => c.Id == id);

    public void Add(Customer customer) => Store.Customers.Add(customer);

    public void Delete(int id) => Store.Customers.RemoveAll(c => c.Id == id);
}

public class InMemoryNoteRepository : INoteRepository
{
    public List<Note> GetAll() => Store.Notes;

    public void Add(Note note) => Store.Notes.Add(note);

    public void Delete(int id) => Store.Notes.RemoveAll(n => n.Id == id);
}
