import type { Movie } from "../../types/movie";
import MovieCard from "../MovieCard/MovieCard";
import "./style.css";

type MovieListProps = {
  movies: Movie[];
  onDelete: (id: number) => void;
  emptyMessage: string;
};

function MovieList({ movies, onDelete, emptyMessage }: MovieListProps) {
  if (movies.length === 0) {
    return <p className="movie_list_empty">{emptyMessage}</p>;
  }

  return (
    <div className="movie_list">
      {movies.map((movie) => (
        <MovieCard key={movie.id} movie={movie} onDelete={onDelete} />
      ))}
    </div>
  );
}

export default MovieList;
