using MCPPlayground.Models;

namespace MCPPlayground.Data;

public class BookRepo
{
    private readonly List<Book> _books =
    [
        new(1, "Clean Code", "Robert C. Martin", 2008, true),
        new(2, "The Pragmatic Programmer", "Andrew Hunt", 1999, false),
        new(3, "Design Patterns", "Erich Gamma", 1994, true),
        new(4, "Domain-Driven Design", "Eric Evans", 2003, true),
        new(5, "Refactoring", "Martin Fowler", 2018, false)
    ];

    public List<Book> GetAll() => _books;

    public Book? GetById(int id)
        => _books.FirstOrDefault(x => x.Id == id);

    public List<Book> Search(string keyword)
        => _books.Where(x =>
            x.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
            x.Author.Contains(keyword, StringComparison.OrdinalIgnoreCase)
            )
            .ToList();
}