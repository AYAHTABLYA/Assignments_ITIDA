import { useEffect, useState } from "react";
import { useNavigate, useParams } from "react-router-dom";
import { getMovieById } from "../../data/movies";
import type { Movie } from "../../types/movie";
import "./style.css";

function MovieDetails() {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();

  const [movie, setMovie] = useState<Movie | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    let ignore = false;

    getMovieById(Number(id))
      .then((foundMovie) => {
        if (!ignore) setMovie(foundMovie);
      })
      .catch(() => {
        if (!ignore) setError("Something went wrong while loading this movie.");
      })
      .finally(() => {
        if (!ignore) setLoading(false);
      });

    return () => {
      ignore = true;
    };
  }, [id]);

  return (
    <main className="movie_details">
      <button type="button" className="button" onClick={() => navigate("/")}>
        Back to Movies
      </button>

      {loading && <p className="movie_details_status">Loading movie…</p>}

      {!loading && error && (
        <p className="movie_details_status movie_details_error" role="alert">
          {error}
        </p>
      )}

      {!loading && !error && !movie && (
        <div className="movie_details_status">
          <h1>Movie not found</h1>
          <p>There is no movie with the ID “{id}”. It may have been deleted.</p>
        </div>
      )}

      {!loading && !error && movie && (
        <div className="movie_details_content">
          <img
            className="movie_details_poster"
            src={movie.poster}
            alt={`${movie.title} poster`}
          />
          <div className="movie_details_info">
            <h1>{movie.title}</h1>
            <dl className="movie_details_facts">
              <div>
                <dt>Genre</dt>
                <dd>{movie.genre}</dd>
              </div>
              <div>
                <dt>Release year</dt>
                <dd>{movie.releaseYear}</dd>
              </div>
              <div>
                <dt>Rating</dt>
                <dd className="movie_details_rating">
                  ★ {movie.rating.toFixed(1)} / 10
                </dd>
              </div>
            </dl>
            <p className="movie_details_description">{movie.description}</p>
          </div>
        </div>
      )}
    </main>
  );
}

export default MovieDetails;
