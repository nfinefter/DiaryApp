using System;
using System.Security.Cryptography.X509Certificates;


public class DiaryEntry
{
    public int Id { get; private set; }
    public DateOnly Date { get; set; }
    public string Title { get; set; } = "";
    public string Content { get; set; } = "";
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; }

}
