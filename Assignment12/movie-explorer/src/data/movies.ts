import type { Movie } from "../types/movie";
import movie1 from "../assets/movie1.jpg";
import movie2 from "../assets/movie2.jpg";
import movie3 from "../assets/movie3.jpg";
import movie4 from "../assets/movie4.jpg";

let movies: Movie[] = [
  {
    id: 1,
    title: "The Shawshank Redemption",
    genre: "Drama",
    description:
      "A banker sentenced to life in prison forms an unlikely friendship and quietly plans his way back to freedom.",
    poster: movie1,
    releaseYear: 1994,
    rating: 9.3,
  },
  {
    id: 2,
    title: "The Dark Knight",
    genre: "Action",
    description:
      "Batman faces the Joker, a criminal mastermind who pushes Gotham City to the edge of chaos.",
    poster: movie2,
    releaseYear: 2008,
    rating: 9.0,
  },
  {
    id: 3,
    title: "Inception",
    genre: "Sci-Fi",
    description:
      "A thief who steals secrets through dreams is offered a chance to plant an idea inside someone's mind instead.",
    poster: movie3,
    releaseYear: 2010,
    rating: 8.8,
  },
  {
    id: 4,
    title: "Interstellar",
    genre: "Sci-Fi",
    description:
      "As Earth runs out of resources, a team of explorers travels through a wormhole to search for a new home for humanity.",
    poster: movie4,
    releaseYear: 2014,
    rating: 8.7,
  },
];

function getMovies(): Movie[] {
  return movies;
}

function removeMovie(id: number): void {
  movies = movies.filter((movie) => movie.id !== id);
}

function getMovieById(id: number): Promise<Movie | null> {
  return new Promise((resolve) => {
    setTimeout(() => {
      resolve(movies.find((movie) => movie.id === id) ?? null);
    }, 300);
  });
}

export { getMovies, removeMovie, getMovieById };
