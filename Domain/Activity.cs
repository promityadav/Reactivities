using System;
using System.ComponentModel.DataAnnotations;

namespace Domain;

public class Activity
{
    
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required DateTime Date { get; set; }
    public required string Category { get; set; }
    public required bool IsCancelled { get; set; }

    //location prop
    public required string City { get; set; } 
    public required string Venue { get; set; }
    public required double Latitude { get; set; }
    public required double Longitude { get; set; }
}
