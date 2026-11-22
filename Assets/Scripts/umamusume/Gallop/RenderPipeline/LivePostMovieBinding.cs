using System;
using Gallop.Live;
using Gallop.Live.Cutt;

namespace Gallop.RenderPipeline
{
    // Native movie CURSOR belongs to A's provider; camera film snapshots do not. At timeline
    // dispatch, snapshot first, then advance shared cursor, exactly Director.UpdatePostFilm0x4D3BED0.
    public sealed class LivePostMovieBinding : IDisposable
    {
        private readonly LiveMovieLibrary _library;
        private readonly bool _moviesEnabled;
        private bool _disposed;
        public LivePostMovieBinding(LiveMovieLibrary library, bool moviesEnabled)
        { _library = library ?? throw new ArgumentNullException(nameof(library)); _moviesEnabled = moviesEnabled; }
        public void Apply(LiveCameraPostState state, int layer, LivePostFilm film)
        {
            if (_disposed) throw new ObjectDisposedException(nameof(LivePostMovieBinding));
            if (state == null || state.Released) throw new ArgumentException("Camera state is released.");
            if ((uint)layer >= LiveCameraPostState.FilmCount) throw new ArgumentOutOfRangeException(nameof(layer));
            film.MovieTexture = film.MovieMask = null;
            film.MovieOffset = film.MovieScale = UnityEngine.Vector2.zero;
            if ((int)film.Value.filmMode != 0 && film.Value.layerMode != LiveTimelineKeyPostFilmData.LayerMode.Color)
            {
                // Native GetMovieController(index,true) does not use monitor slot fallback.
                if (!_moviesEnabled || !_library.TryGetExact(film.MovieResourceId, out var movie, true))
                    film.Value.filmMode = PostFilmMode.None;
                else
                {
                    film.MovieTexture = movie.Texture; film.MovieMask = movie.MaskTexture;
                    film.MovieScale = movie.Scale; film.MovieOffset = movie.Offset;
                    film.MovieNoScale = true; // Native live layer1 -> overlay UVMovieNoScale2.
                    // Stage.UpdateMovieController0x4DB9570. These are dispatcher writes, not render
                    // mutations: monitor/projector dispatch sees the advanced cursor in native order.
                    movie.SetPlayStartFrame(film.MovieFrameOffset);
                    movie.SetTime(film.MovieTime, film.MovieReverse);
                }
            }
            state.Films[layer] = film;
        }
        public void Dispose() { _disposed = true; }
    }
}
