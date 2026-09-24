import { Link } from "react-router-dom";
import type { Movie } from "../../types/movie";
import "./style.css";

type MovieCardProps = {
  movie: Movie;
  onDelete: (id: number) => void;
};

function MovieCard({ movie, onDelete }: MovieCardProps) {
  return (
    <article className="movie_card">
      <img
        className="movie_card_poster"
        src={movie.poster}
        alt={`${movie.title} poster`}
      />
      <div className="movie_card_body">
        <h2>{movie.title}</h2>
        <p className="movie_card_meta">
          {movie.genre}, {movie.releaseYear}
        </p>
        <p className="movie_card_rating">★ {movie.rating.toFixed(1)}</p>

        <div className="movie_card_actions">
          <Link to={`/movies/${movie.id}`} className="button">
            View Details
          </Link>
          <button
            type="button"
            className="button button_danger"
            onClick={() => onDelete(movie.id)}
            aria-label={`Delete ${movie.title}`}
          >
            Delete
          </button>
        </div>
      </div>
    </article>
  );
}

export default MovieCard;
