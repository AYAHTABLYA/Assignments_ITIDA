import "./style.css";

type MovieFiltersProps = {
  search: string;
  onSearchChange: (value: string) => void;
  genre: string;
  onGenreChange: (value: string) => void;
  genres: string[];
};

function MovieFilters({
  search,
  onSearchChange,
  genre,
  onGenreChange,
  genres,
}: MovieFiltersProps) {
  return (
    <div className="movie_filters">
      <label className="movie_filters_field">
        <span>Search by title</span>
        <input
          type="search"
          value={search}
          onChange={(e) => onSearchChange(e.target.value)}
          placeholder="e.g. Inception"
        />
      </label>

      <label className="movie_filters_field">
        <span>Genre</span>
        <select value={genre} onChange={(e) => onGenreChange(e.target.value)}>
          {genres.map((g) => (
            <option key={g} value={g}>
              {g}
            </option>
          ))}
        </select>
      </label>
    </div>
  );
}

export default MovieFilters;
