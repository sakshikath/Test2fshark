Readme.
A program that creates and processes a list of Oscar movies using concepts such as records, discriminated unions, filter, and map. 

Overview of the Program
The app is broken into the following sections:

Section A – Define types for genre, director, and movie

Section B & C – Create a list of movie records

Section D – Filter movies with high IMDB ratings

Section E – Format and display movie durations in hours and minutes

Final Output – Print the filtered and formatted results

Section A – Define Movie Structure
This section sets up the basic building blocks to represent our data.

 1. Genre - Discriminated Union

type Genre =
    | Horror
    | Drama
    | Thriller
    | Comedy
    | Fantasy
    | Sport
A discriminated union is used here to define a list of possible genres that a movie can belong to.

Each genre is a unique case (like an option from a dropdown).

 2. Director - Record Type

type Director = {
    Name: string
    Movies: int
}
A record type used to store a director's name and number of movies they've directed.

3. Movie - Record Type

type Movie = {
    Name: string
    RunLength: int
    Genre: Genre
    Director: Director
    IMDBRating: float
}
Another record type that holds complete information about a movie:

Name, duration in minutes, genre (from Genre), director (from Director), and rating.

 Section B & C – Create the Movie List
let movieList = [ ... ]
This is a list of movie records created using the types above.

Each movie has detailed info such as:

Runtime, genre, director details, and IMDB rating.

 Section D – Filter for Probable Oscar Winners

let oscarWinners =
    movieList
    |> List.filter (fun movie -> movie.IMDBRating > 7.4)
The function List.filter is used to select only those movies whose IMDBRating is greater than 7.4.

These movies are considered potential Oscar winners in this app.

 Section E – Convert Runtime to Hours and Minutes

let runLengthInHours =
    movieList
    |> List.map (fun movie ->
        let hours = movie.RunLength / 60
        let minutes = movie.RunLength % 60
        $"{movie.Name}: {hours}h {minutes}min"
    )
The List.map function is used to transform each movie’s runtime into a human-readable format.

It splits the runtime in minutes into hours and minutes using basic math.

Final Output

printfn " Probable Oscar Winners (IMDB rating above 7.4):\n"
oscarWinners
|> List.iter (fun m -> printfn "- %s (Rating: %.1f)" m.Name m.IMDBRating)

printfn "\n Movie Durations:\n"
runLengthInhours
|> List.iter (printfn "%s")
List.iter is used here to print each item in the list one by one.

First, i printed the list of filtered Oscar winners.

Then i printed  the formatted movie durations.

