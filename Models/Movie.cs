using System;
namespace oop_mvc_with_id.Models;

public class Movie
{
    public int Id { get; set; }
    public string Title { get; set; } =  string.Empty;
    public string Description { get; set; }  = string.Empty;
    public DateTime ReleaseDate { get; set; }
    public string Genre { get; set; }  = string.Empty;
}

