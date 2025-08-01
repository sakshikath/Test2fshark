// Section A
// Section A 1.Define a genre using discriminated union
//  This is a Discriminated Union called Genre.
// It defines all possible categories/genres that a movie can belong to.
// Discriminated unions are used when a value can be one of a few named cases.
type Genre =
    | Horror
    | Drama
    | Thriller
    | Comedy
    | Fantasy
    | Sport

// Section A 2. Director record type
//A record groups related data together. Each director has a name and total movies directed.

type Director = {
    Name: string    // Name of the director (e.g., "Sian Heder")
    Movies: int     //// Total number of movies they have directed
}

// Section A 3. Movie record type
// It combines all the necessary info about a movie including its genre, director, rating, and run time.
type Movie = {
    Name: string               // Movie name/title
    RunLength: int        // Duration of the movie in minutes
    Genre: Genre          //Genre of the movie (from the discriminated union above)
    Director: Director     //A nested record representing the director of the movie
    IMDBRating: float      // IMDB rating score out of 10
}

// Section B & C
//  This is a list of movie records. Each one is created with its details.
// I am storing all of them in one list called movieList, which i will use later.
let movieList = [
    {
        Name = "CODA"
        RunLength = 111
        Genre = Drama
        Director = { Name = "Sian Heder"; Movies = 9 }
        IMDBRating = 8.1
    }
    {
        Name = "Belfast"
        RunLength = 98
        Genre = Comedy
        Director = { Name = "Kenneth Branagh"; Movies = 23 }
        IMDBRating = 7.3
    }
    {
        Name = "Don't Look Up"
        RunLength = 138
        Genre = Comedy
        Director = { Name = "Adam McKay"; Movies = 27 }
        IMDBRating = 7.2
    }
    {
        Name = "Drive My Car"
        RunLength = 179
        Genre = Drama
        Director = { Name = "Ryusuke Hamaguchi"; Movies = 16 }
        IMDBRating = 7.6
    }
    {
        Name = "Dune"
        RunLength = 155
        Genre = Fantasy
        Director = { Name = "Denis Villeneuve"; Movies = 24 }
        IMDBRating = 8.1
    }
    {
        Name = "King Richard"
        RunLength = 144
        Genre = Sport
        Director = { Name = "Reinaldo Marcus Green"; Movies = 15 }
        IMDBRating = 7.5
    }
    {
        Name = "Licorice Pizza"
        RunLength = 133
        Genre = Comedy
        Director = { Name = "Paul Thomas Anderson"; Movies = 49 }
        IMDBRating = 7.4
    }
    {
        Name = "Nightmare Alley"
        RunLength = 150
        Genre = Thriller
        Director = { Name = "Guillermo Del Toro"; Movies = 22 }
        IMDBRating = 7.1
    }
]

// Section D
//I use the List.filter function here to find all movies with an IMDB rating greater than 7.4.
// filter takes a condition and keeps only the elements that match it.
// 1. Filter: Probable Oscar winners (IMDB > 7.4)
let oscarWinners =
    movieList
    |> List.filter (fun movie -> movie.IMDBRating > 7.4) // The result will be a new list with only those movies likely to win an Oscar.


// Section E
// Now i use the List.map function to transform each movie’s run length.
// i converted minutes into a more readable format: "1h 51min" instead of 111.
let runLengthInHours =
    movieList
    |> List.map (fun movie ->
        let hours = movie.RunLength / 60  // Divide by 60 to get the hour part
        let minutes = movie.RunLength % 60  // Get the remaining minutes
        $"{movie.Name}: {hours}h {minutes}min"   // Combine the movie name with the new formatted string , this part of code i did with the assistance of chatgpt because i was making mistakes here
    )

// Output Results
printfn " Probable Oscar Winners (IMDB > 7.4):\n"
oscarWinners
|> List.iter (fun m -> printfn "- %s (%.1f)" m.Name m.IMDBRating)// List.iter is used here to print each movie in the oscarWinners list.


printfn "\n Movie Run Lengths:\n"
runLengthInHours
|> List.iter (printfn "%s")// List.iter is used here to print each formatted string from runLengthInHours.

