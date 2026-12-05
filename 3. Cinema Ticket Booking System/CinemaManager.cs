using System;
using System.Collections;

namespace Cinema_Ticket_Booking_System;

public class CinemaManager
{


    public ArrayList CinemaInfo = new ArrayList()
    {
        "Cinema Abo Lahab", //Cinema Name
        "40 Alkoffar Street, Alm3ady , Cairo", // Cinema Address
        false, //Is open?
        70, // Daily Coustmers
        1375.25, // Daily income
    };



    public List<Movie> Movies = new List<Movie>();

    
    
    public HashSet<String> MoviesGenres = new HashSet<string>();

    public Dictionary<int, Movie> MoviesDict = new Dictionary<int, Movie>();



    // public static void Dispaly2()
    // {
    //     System.Console.WriteLine($"Total number of movies: {Movies.Count()}"); // Not Working
    // }



}
