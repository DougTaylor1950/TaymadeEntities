using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using TaymadeEntities.DAL.Classes;
using TaymadeEntities.DAL.Interfaces;
using TaymadeEntities.Models;

namespace TaymadeEntities.Controllers
{
    /// <summary>
    /// </summary>
    /// <seealso cref="System.IDisposable" />
    /// <author>
    /// Doug Taylor - Taymade Software Services
    /// </author>
    /// <remarks>
    ///   <created> 08/06/2026 10:51 </created>
    /// </remarks>
    public class MovieController : IDisposable
    {

        #region Private Fields

        /// <summary>
        /// The disposed value
        /// </summary>
        private bool disposedValue;

        /// <summary>
        /// The movie repository
        /// </summary>
        private IMovieRepository movieRepository;

        public bool InUse { get; private set; }



        #endregion Private Fields

        #region Public Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="MovieController"/> class.
        /// </summary>
        public MovieController()
        {
            this.movieRepository = new MovieRepository(new DBContext.SandboxEntities());
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MovieController"/> class.
        /// </summary>
        /// <param name="movieRepository">The movie repository.</param>
        public MovieController(IMovieRepository movieRepository)
        {
            this.movieRepository = movieRepository;
        }

        #endregion Public Constructors

        #region Public Methods

        public Movies? CreateMovie(string filmName)
        {
            return movieRepository.CreateMovie(filmName);
        }

        public MovieGenre? CreateMovieGenre(int movieId, string? genreCompKey, string? subGenreCompKey)
        {
            return movieRepository.CreateMovieGenre(movieId, genreCompKey, subGenreCompKey);
        }

        //public Series? CreateSeries(string newSeriesName)
        //{
        //    return movieRepository.CreateSeries(newSeriesName);
        //}

        /// <summary>
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <author>
        /// Doug Taylor - Taymade Software Services
        /// </author>
        /// <remarks>
        ///   <created> 08/06/2026 08/06/2026 </created>
        /// </remarks>
        public bool DeleteMovie(int id)
        {
            return movieRepository.DeleteMovie(id);
        }

        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        public void Dispose()
        {
            // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

        public List<MovieIntResult> GetActorMovieIds(string actorName)
        {
            List<MovieIntResult> intResults = new List<MovieIntResult>();
            if (!string.IsNullOrEmpty(actorName))
            {
                intResults = movieRepository.GetActorMovieIds(actorName);
            }
            return intResults;
        }

        public FrameSet? GetFrameSetById(int Id)
        {
            return movieRepository.GetFrameSetById(Id);
        }

        public FrameSetHeader? GetFrameSetHeaderByMovieImageId(int movieImageId)
        {
            return movieRepository.GetFrameSetHeaderByMovieImageId(movieImageId);
        }

        public FrameSetCollection? GetFrameSetsByHeaderId(int frameSetHeaderId)
        {
            FrameSetCollection? returnedSet = null;
            List<FrameSet>? temp = movieRepository.GetFrameSetsByHeaderId(frameSetHeaderId)?
                .OrderBy(f => f.Index).ToList();
            if (temp != null)
            {
                returnedSet = new FrameSetCollection(temp);
            }
            return returnedSet;
        }
        /// <summary>
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        /// <author>
        /// Doug Taylor - Taymade Software Services
        /// </author>
        /// <remarks>
        ///   <created> 08/06/2026 08/06/2026 </created>
        /// </remarks>
        public List<Movies>? GetMoviesByActor(int id)
        {
            return movieRepository.GetMoviesByActor(id)?.ToList();
        }

        public List<Movies>? GetMoviesbyBookmarkName(string bookmarkText)
        {
            if (!string.IsNullOrEmpty(bookmarkText))
            {
                IEnumerable<Movies>? tempList = movieRepository.GetMoviesbyBookmarkName(bookmarkText);
                return tempList.ToList();
            }
            else return null;
        }

        /// <summary>
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        /// <author>
        /// Doug Taylor - Taymade Software Services
        /// </author>
        /// <remarks>
        ///   <created> 08/06/2026 08/06/2026 </created>
        /// </remarks>
        public List<Movies>? GetMoviesByDirector(int id)
        {
            List<Movies>? tempList = movieRepository.GetMoviesByDirector(id)?.ToList();
            if (tempList != null)
                foreach (Movies movie in tempList)
                {
                    movie.Loaded = true;
                }
            return tempList;
        }

        // // TODO: override finalizer only if 'Dispose(bool disposing)' has code to free unmanaged resources
        // ~MovieController()
        // {
        //     // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
        //     Dispose(disposing: false);
        // }
        /// <summary>
        /// </summary>
        /// <param name="genre">The genre.</param>
        /// <param name="subGenre">The sub genre.</param>
        /// <returns></returns>
        /// <author>
        /// Doug Taylor - Taymade Software Services
        /// </author>
        /// <remarks>
        ///   <created> 08/06/2026 08/06/2026 </created>
        /// </remarks>
        public List<Movies>? GetMoviesByGenre(string? genre,
            string? subGenre = "")

        {
            List<Movies>? tempList = movieRepository.GetMoviesByGenre(genre, subGenre)?.ToList();
            if (tempList != null)
                foreach (Movies movie in tempList)
                {
                    movie.Loaded = true;
                }
            return tempList;
        }

        public async Task <PagedResult<Movies>>? GetMoviesByGenrePagedAsync(string? genre,
            string? subGenre = "",
            int lastMovieId = 0,
            int pageNumber = 1, 
            int pageSize = 50,
            int totalCount = 0)

        {
            if (InUse)
            {
                while (InUse)
                {
                    System.Threading.Thread.Sleep(1000);
                }
            }
            InUse = true;
            IEnumerable<Movies>? tempList = await movieRepository.GetMoviesByGenreAsync(genre, subGenre, lastMovieId, pageNumber, pageSize);
            InUse = false;

            //if (tempList != null)
            //foreach (Movies movie in tempList.ToList())
            //{
            //    movie.Loaded = true;
            //}
            InUse = false;
            PagedResult<Movies> pagedResult = new PagedResult<Movies>
            {
                Items = tempList?.ToList() ?? new List<Movies>(),
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalRecords = totalCount
            };
            return pagedResult;
        }

        public async Task<int> GetMovieCountByGenreAsync(string? genre, string? subGenre = "")
        {
            InUse = true;
            int count = await movieRepository.GetMovieCountByGenreAsync(genre, subGenre);
            InUse = false;
            return count;
        }

        public int GetMovieCountByGenre(string? genre, string? subGenre = "")
        {
            
            int count =  movieRepository.GetMovieCountByGenre(genre, subGenre);
            
            return count;
        }

        /// <summary>
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        /// <author>
        /// Doug Taylor - Taymade Software Services
        /// </author>
        /// <remarks>
        ///   <created> 08/06/2026 08/06/2026 </created>
        /// </remarks>
        public Movies? GetMoviesById(int id)
        {
            return movieRepository.GetMoviesById(id);
        }

        /// <summary>
        /// </summary>
        /// <param name="stub">The stub.</param>
        /// <returns></returns>
        /// <author>
        /// Doug Taylor - Taymade Software Services
        /// </author>
        /// <remarks>
        ///   <created> 08/06/2026 08/06/2026 </created>
        /// </remarks>
        public List<Movies>? GetMoviesByInfo(string? stub)
        {
            if (!string.IsNullOrEmpty(stub))
            {
                List<Movies>? tempList = movieRepository.GetMoviesByInfo(stub)?.ToList();
                if (tempList != null)
                    foreach (Movies movie in tempList)
                    {
                        movie.Loaded = true;
                    }
                return tempList;
            }
            else return null;
        }

        /// <summary>
        /// </summary>
        /// <param name="title">The title.</param>
        /// <returns></returns>
        /// <author>
        /// Doug Taylor - Taymade Software Services
        /// </author>
        /// <remarks>
        ///   <created> 08/06/2026 08/06/2026 </created>
        /// </remarks>
        public List<Movies>? GetMoviesByTitle(string? title, bool loadMovies = true)
        {
            if (!string.IsNullOrEmpty(title))
                return movieRepository.GetMoviesByTitle(title, loadMovies)?.ToList();
            else return null;
        }

        /// <summary>
        /// </summary>
        /// <param name="title">The title.</param>
        /// <returns></returns>
        /// <author>
        /// Doug Taylor - Taymade Software Services
        /// </author>
        /// <remarks>
        ///   <created> 08/06/2026 08/06/2026 </created>
        /// </remarks>
        public async Task<List<Movies>>? GetMoviesByTitleAsync(string? title)
        {
            if (!string.IsNullOrEmpty(title))
            {
                List<Movies>? tempList = await movieRepository.GetMoviesByTitleAsync(title);
                if (tempList != null)
                    foreach (Movies movie in tempList)
                    {
                        movie.Loaded = true;
                    }
                return tempList;
                
            }
            else return null;
        }

        public bool InsertFrameSetHeader(FrameSetHeader frameSetHeader)
        {
            return movieRepository.InsertFrameSetHeader(frameSetHeader);
        }

        /// <summary>
        /// Saves this instance.
        /// </summary>
        /// <returns></returns>
        public bool SaveContext()
        {
            return movieRepository.Save();
        }

        /// <summary>
        /// Saves the specified movie.
        /// </summary>
        /// <param name="movie">The movie.</param>
        /// <returns></returns>
        public bool Save(Models.Movies movie)
        {
            return movieRepository.Save(movie);
        }

        public bool UpdateFrameSet(FrameSet frameSet)
        {
            if (frameSet.Id == 0)
            {
                return movieRepository.AddFrameSet(frameSet);
            }
            else
                return movieRepository.UpdateFrameSet(frameSet);
        }
        public bool UpdateFrameSetHeader(FrameSetHeader frameSetHeader)
        {
            return movieRepository.UpdateFrameSetHeader(frameSetHeader);
        }

        /// <summary>
        /// </summary>
        /// <param name="movie">The movie.</param>
        /// <returns></returns>
        /// <author>
        /// Doug Taylor - Taymade Software Services
        /// </author>
        /// <remarks>
        ///   <created> 08/06/2026 08/06/2026 </created>
        /// </remarks>
        public bool UpdateMovie(Models.Movies movie)
        {
            return movieRepository.UpdateMovie(movie);
        }
        /// <summary>
        /// </summary>
        /// <param name="movie">The movie.</param>
        /// <returns></returns>
        /// <author>
        /// Doug Taylor - Taymade Software Services
        /// </author>
        /// <remarks>
        ///   <created> 08/06/2026 08/06/2026 </created>
        /// </remarks>
        public async Task<bool> UpdateMovieAsync(Models.Movies movie)
        {
            return await movieRepository.UpdateMovieAsync(movie);
        }

        /// <summary>
        /// </summary>
        /// <param name="series">The series.</param>
        /// <returns></returns>
        /// <author>
        /// Doug Taylor - Taymade Software Services
        /// </author>
        /// <remarks>
        ///   <created> 02/10/2026 02/10/2026 </created>
        /// </remarks>
        //public bool UpdateSeries(Series series)
        //{
        //    return movieRepository.UpdateSeries(series);
        //}

        #endregion Public Methods

        #region Internal Methods

        /// <summary>
        /// Adds the specified movies.
        /// </summary>
        /// <param name="movies">The movies.</param>
        /// <returns></returns>
        internal bool Add(Movies movies)
        {
            return movieRepository.Add(movies);
        }
        internal bool AddMovieImage(MovieImage movieImage)
        {
            return movieRepository.AddMovieImage(movieImage);
        }

        internal Movies? CreateMovie(string filmName, int year = 0, string path = "", string filmGroup = "")
        {
            return movieRepository.CreateMovie(filmName, year, path, filmGroup);
        }

        public bool DeleteFrameSet(FrameSet frameSet)
        {
            return movieRepository.DeleteFrameSet(frameSet);
        }

        public bool DeleteMovieImage(MovieImage movieImage)
        {
            return movieRepository.DeleteMovieImage(movieImage);
        }

        public MovieImage? GetMovieImageById(int? lastId)
        {
            return movieRepository.GetMovieImageById(lastId);
        }

        public List<MovieImage>? GetMovieImagesByFolder(string v)
        {
            return movieRepository.GetMovieImagesByFolder(v);
        }

        public List<MovieImage>? GetMovieImagesById(int id)
        {
            return movieRepository.GetMovieImagesById(id).ToList();
        }

        //public List<Series> GetSeriesList()
        //{
        //    return movieRepository.GetSeriesList();
        //}

        public bool SaveMovieImage(MovieImage movieImage)
        {
            return movieRepository.SaveMovieImage(movieImage);
        }

        #endregion Internal Methods

        #region Protected Methods

        /// <summary>
        /// Releases unmanaged and - optionally - managed resources.
        /// </summary>
        /// <param name="disposing"><c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    // TODO: dispose managed state (managed objects)
                }

                // TODO: free unmanaged resources (unmanaged objects) and override finalizer
                // TODO: set large fields to null
                disposedValue = true;
            }
        }

        

        

        

        

        

        

        public List<Movies>? GetMoviesBySeason(int id)
        {
            List<Movies>? tempList = movieRepository.GetMoviesBySeason(id).ToList();
            if (tempList != null)
                foreach (Movies movie in tempList)
                {
                    movie.Loaded = true;
                }
            return tempList;
        }

        

       

        
        #endregion Protected Methods
    }
}