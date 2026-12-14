// Logo from TMDB's official logos page: https://www.themoviedb.org/about/logos-attribution
const TMDB_LOGO_URL =
  'https://www.themoviedb.org/assets/v4/logos/v2/blue_square_1-5bdc75aaebeb75dc7ae79426ddd9be3b2be1e342510f8202baf6bffa71d7f5c4.svg'

export function TmdbAttribution() {
  return (
    <p className="tmdb-attribution">
      <a href="https://www.themoviedb.org/" target="_blank" rel="noreferrer">
        <img src={TMDB_LOGO_URL} alt="The Movie Database (TMDB)" height="24" />
      </a>
      This product uses the TMDB API but is not endorsed or certified by TMDB.
    </p>
  )
}
