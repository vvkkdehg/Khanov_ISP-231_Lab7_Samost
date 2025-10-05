internal class Book
{
    public string Title;
    public string Author;
    public int Year;
    public bool IsAvailable;

    public void PrintInfo()
    {
        string available;
        if (IsAvailable == true)
        {
            available = "Да";
        }
        else
        {
            available = "Нет";
        }
            Console.WriteLine($"Название: \"{Title}\", Автор: {Author}, Год: {Year}, Доступна: {available}");
    }

    public Book()
    {
        Title = "Неизвестно";
        Author = "Неизвестен";
        Year = 0;
        IsAvailable = false;
    }
    public Book(string Title, string Author, int Year, bool IsAvailable)
    {
        this.Title = Title;
        this.Author = Author;
        this.Year = Year;
        this.IsAvailable = IsAvailable;
    }
}
