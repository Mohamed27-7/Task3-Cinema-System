using System;

namespace Cinema_Ticket_Booking_System;

public class Movie
{
    public Movie(int id,string name,string genre,double Tprice,int seats)
    {
        Id = id;
        Name = name;
        Genre = genre;
        Price = Tprice;
        AvailableSeats = seats;
    }
    public int Id { get; set; }
    public string Name { get; set; }
    public string Genre { get; set; }
    public double Price { get; set; }
    public int AvailableSeats { get; set; }

}
