import { useState } from "react";
import type { Movie } from "../types/movie";
import { getMovies, removeMovie } from "../data/movies";

function useMovies() {
  const [movies, setMovies] = useState<Movie[]>(getMovies);

  const deleteMovie = (id: number) => {
    removeMovie(id);
    setMovies((prev) => prev.filter((movie) => movie.id !== id));
  };

  return { movies, deleteMovie };
}

export default useMovies;
