
using System.Runtime.InteropServices;

namespace Cinema_Ticket_Booking_System;

public class Program
{
    delegate bool IsAvailableDelegate(Movie movie); // check if there is avalable seats //check whether ticket price> 100
    public delegate void DisplayDelegate();

    static Func<Movie, double> TotalCost;
    static Func<Movie, bool> HasSeats;

    static Predicate<Movie> pre;
    static void Main(string[] Args)
    {
        // Console.Clear();
        CinemaManager Manager = new CinemaManager();
        #region 2.cinema info
        System.Console.WriteLine("<=======================================================>");
        System.Console.WriteLine("2.cinema info");
        Manager.CinemaInfo.Remove(false); //removed false
        Manager.CinemaInfo.Remove(70); //removed 70
        Manager.CinemaInfo.RemoveAt(2); // removed 1375.25

        Manager.CinemaInfo.Insert(2, true);
        Manager.CinemaInfo.AddRange(new int[] { 80 });
        Manager.CinemaInfo.Add(1452.50);
        int CinemaInfoCount = Manager.CinemaInfo.Count;
        System.Console.WriteLine($"Welcome to {Manager.CinemaInfo[0]} ");

        #endregion

        #region 3.Movies
        System.Console.WriteLine("<=======================================================>");
        System.Console.WriteLine("3.Movies");
        Movie[] movies = {new Movie(1,"Movie1","Action",75,30),
        new Movie(2,"Movie2","Comedy",120.75,50),
        new Movie(3,"Movie3","Drama",50,40),
        new Movie(4,"Movie4","Horror",115.75,45),
        new Movie(5,"Movie5","Action",77.77,5)};


        Manager.Movies.AddRange(movies);//Movies Adding
        Manager.Movies[2] = new Movie(3, "New Movie3", "Fantasy", 60.60, 7);//Movie updated
        Manager.Movies.RemoveAt(3);
        Movie x = Manager.Movies.Find(x => x.Genre == "Action");

        System.Console.WriteLine(x is not null ? $"Found {x.Name}." : "Not Found");
        List<Movie> highPrice = Manager.Movies.FindAll(x => x.Price > 100);

        foreach (var item in highPrice)
        {
            System.Console.WriteLine($"{item.Id} {item.Name} is higher than 100$");
        }

        bool isMovieExsist = Manager.Movies.Exists(x => x.Name == "Movie1");
        System.Console.WriteLine(isMovieExsist ? "found" : "Not Found");
        Manager.Movies.Sort((a, b) => a.Price.CompareTo(b.Price));
        #endregion

        #region 4. MoviesGenres
        System.Console.WriteLine("<=======================================================>");
        System.Console.WriteLine("4. MoviesGenres");
        Manager.MoviesGenres.Add("Horror");
        Manager.MoviesGenres.Add("Action");
        Manager.MoviesGenres.Add("Drama");
        Manager.MoviesGenres.Add("Horror"); // won't be added

        foreach (var item in Manager.MoviesGenres)
        {
            System.Console.WriteLine($"Genre: {item}");
        }

        System.Console.WriteLine(Manager.MoviesGenres.Contains("Comedy") ? "Found" : "Not Found");

        Manager.MoviesGenres.Remove("Drama");

        HashSet<String> newGenres = new HashSet<string>
        {
            "Fantasy",
            "cultural"
        };
        Manager.MoviesGenres.UnionWith(newGenres);

        foreach (var item in Manager.MoviesGenres)
        {
            System.Console.WriteLine($"Genre: {item}");
        }
        #endregion

        #region 5. Movies Dictionary
        System.Console.WriteLine("<=======================================================>");
        System.Console.WriteLine("5. Movies Dictionary");


        Manager.MoviesDict.Add(1, new Movie(1, "Movie1", "Action", 26, 100));
        Manager.MoviesDict.Add(2, new Movie(2, "Movie2", "Action", Random.Shared.Next(0, 201), Random.Shared.Next(0, 101)));
        Manager.MoviesDict.Add(3, new Movie(3, "Movie3", "Action", Random.Shared.Next(0, 201), Random.Shared.Next(0, 101)));
        Manager.MoviesDict.Add(4, new Movie(4, "Movie4", "Action", Random.Shared.Next(0, 201), Random.Shared.Next(0, 101)));
        Manager.MoviesDict.Add(5, new Movie(5, "Movie5", "Action", Random.Shared.Next(0, 201), Random.Shared.Next(0, 101)));
        Movie Z = new(1, "MyMovie", "Drama", 77.7, 30);

        System.Console.WriteLine(Manager.MoviesDict.TryAdd(Z.Id, Z) ? "Added " : "Didn't Add as it is already exist");

        System.Console.Write("Enter movie id to search in:");
        int id;
        bool v = int.TryParse(Console.ReadLine(), out id);
        bool HasKey = Manager.MoviesDict.ContainsKey(id);
        if (HasKey)
            System.Console.WriteLine($"Key {id} is found and its value: " + Manager.MoviesDict[id].Name);
        else
            System.Console.WriteLine("not Found");

        Movie value;
        bool get_value = Manager.MoviesDict.TryGetValue(1, out value);
        if (get_value)
            System.Console.WriteLine($"Found {value.Id}.{value.Name}");
        else
            System.Console.WriteLine("Not Found");

        foreach (KeyValuePair<int, Movie> Pair in Manager.MoviesDict)
        {
            System.Console.WriteLine($"Key: {Pair.Key} Value: {Pair.Value.Id} {Pair.Value.Name}");
        }

        #endregion

        #region 6.Custom Delegates
        System.Console.WriteLine("<=======================================================>");
        System.Console.WriteLine("6.Custom Delegates");
        Movie MyMovie = new(1, "MyMovie", "Horro", 105.5, 2);
        IsAvailableDelegate dlg = IsAvailable;
        if (dlg(MyMovie))

            System.Console.WriteLine($"{MyMovie.Name} has an available seats");

        else
            System.Console.WriteLine($"{MyMovie.Name} hasn't an available seats");

        System.Console.WriteLine();
        dlg = IsExspinsev;
        if (dlg(MyMovie))
            System.Console.WriteLine($"Price of the movie {MyMovie.Name} is more than 100");
        else
            System.Console.WriteLine($"Price of the movie {MyMovie.Name} is Lower than or equal 100");

        #endregion

        #region 7 Multi Cast delegates
        System.Console.WriteLine("<=======================================================>");
        System.Console.WriteLine("7 Multi Cast delegates");
        DisplayDelegate display = Dispaly1;

        // display += CinemaManager.Dispaly2; Error

        display += Dispaly3;
        display();

        // display -= CinemaManager.Dispaly2; Error
        #endregion

        #region 8 Built in delegates
        System.Console.WriteLine("<=======================================================>");
        System.Console.WriteLine("8 Built in delegates");
        Movie MyMovie2 = new(1, "MyMovie2", "Horror", 105.5, 0);
        Action<Movie> MovieInfoDlg = movieinfo;

        TotalCost = Tcost;
        Console.WriteLine($"Total Cost: {TotalCost(MyMovie2)}");


        HasSeats = hasSeats;
        System.Console.WriteLine(hasSeats(MyMovie2) ? "Movie has Avalible Seates" : "Movie hasn't Avalible Seates");

        pre = SeatsAreLessThean10;
        System.Console.WriteLine(pre(MyMovie2) ? "Movie Seats are less than 10" : "Movie seats are greater than or equal 10");
        #endregion


    }
    public static bool IsAvailable(Movie movie)
    {
        if (movie.AvailableSeats > 0)
        {
            return true;
        }
        else
            return false;
    }
    public static bool IsExspinsev(Movie movie)
    {
        if (movie.Price > 100)
        {
            return true;
        }
        else
            return false;
    }
    #region display methods  

    public static void Dispaly1()
    {
        System.Console.WriteLine("Welcome to the booking system.");
    }

    public static void Dispaly3()
    {
        System.Console.WriteLine("Booking Confirmed.");
    }

    public static void movieinfo(Movie movie)
    {
        System.Console.WriteLine($"Movie Name: {movie.Name}    Price: {movie.Price}");
    }

    public static double Tcost(Movie movie)
    {
        Console.WriteLine("How many tickets you would buy?");
        int tickets;
        bool v = int.TryParse(Console.ReadLine(), out tickets);
        return tickets * movie.Price;
    }

    public static bool hasSeats(Movie movie)
    {
        return movie.AvailableSeats > 0;
    }
    public static bool SeatsAreLessThean10(Movie movie)
    {
        return movie.AvailableSeats > 10;
    }

    #endregion
}

