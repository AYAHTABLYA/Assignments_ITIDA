import { useState } from "react";
import useMovies from "../../hooks/useMovies";
import MovieFilters from "../MovieFilters/MovieFilters";
import MovieList from "../MovieList/MovieList";
import "./style.css";

function Home() {
  const { movies, deleteMovie } = useMovies();
  const [search, setSearch] = useState("");
  const [genre, setGenre] = useState("All");

  const genres = ["All", ...new Set(movies.map((movie) => movie.genre))];
  const activeGenre = genres.includes(genre) ? genre : "All";

  const filteredMovies = movies.filter((movie) => {
    const matchesTitle = movie.title
      .toLowerCase()
      .includes(search.trim().toLowerCase());
    const matchesGenre = activeGenre === "All" || movie.genre === activeGenre;
    return matchesTitle && matchesGenre;
  });

  const emptyMessage =
    movies.length === 0
      ? "You deleted every movie. Refresh the page to bring them back."
      : "No movies match your search. Try a different title or genre.";

  return (
    <main className="home_page">
      <h1>Browse movies</h1>
      <MovieFilters
        search={search}
        onSearchChange={setSearch}
        genre={activeGenre}
        onGenreChange={setGenre}
        genres={genres}
      />
      <MovieList
        movies={filteredMovies}
        onDelete={deleteMovie}
        emptyMessage={emptyMessage}
      />
    </main>
  );
}

export default Home;
