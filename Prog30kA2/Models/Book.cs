namespace Prog30kA2.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
    public string Genre { get; set; }
    public decimal Price { get; set; }
    public bool IsPremium { get; set; }
    public decimal DisplayPrice => IsPremium ? Price + 15 : Price;
}
