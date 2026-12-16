using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MovieList.Api.Modules.Library;

namespace MovieList.Api.Infrastructure;

public class LibraryMovieConfiguration : IEntityTypeConfiguration<LibraryMovie>
{
    public void Configure(EntityTypeBuilder<LibraryMovie> builder)
    {
        builder.ToTable("library_movies", t =>
        {
            t.HasCheckConstraint("ck_library_movies_source", "source IN ('tmdb', 'manual')");
            t.HasCheckConstraint("ck_library_movies_status", "status IN ('want_to_watch', 'watched')");
            t.HasCheckConstraint("ck_library_movies_personal_rating_range", "personal_rating IS NULL OR (personal_rating BETWEEN 1 AND 10)");
            t.HasCheckConstraint("ck_library_movies_rating_only_watched", "personal_rating IS NULL OR status = 'watched'");
            t.HasCheckConstraint("ck_library_movies_tmdb_id_matches_source", "(source = 'tmdb') = (tmdb_id IS NOT NULL)");
            t.HasCheckConstraint("ck_library_movies_manual_requires_year", "source = 'tmdb' OR release_year IS NOT NULL");
        });

        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedNever();
        builder.Property(m => m.Source).HasColumnName("source").HasColumnType("varchar(10)").IsRequired();
        builder.Property(m => m.TmdbId).HasColumnName("tmdb_id").HasColumnType("integer");
        builder.Property(m => m.Title).HasColumnName("title").HasColumnType("varchar(300)").IsRequired();
        builder.Property(m => m.OriginalTitle).HasColumnName("original_title").HasColumnType("varchar(300)");
        builder.Property(m => m.NormalizedTitle).HasColumnName("normalized_title").HasColumnType("varchar(300)").IsRequired();
        builder.Property(m => m.ReleaseYear).HasColumnName("release_year").HasColumnType("smallint");
        builder.Property(m => m.PosterPath).HasColumnName("poster_path").HasColumnType("varchar(200)");
        builder.Property(m => m.Overview).HasColumnName("overview").HasColumnType("text");
        builder.Property(m => m.Genres).HasColumnName("genres").HasColumnType("text[]");
        builder.Property(m => m.RuntimeMinutes).HasColumnName("runtime_minutes").HasColumnType("integer");
        builder.Property(m => m.TmdbRating).HasColumnName("tmdb_rating").HasColumnType("numeric(3,1)");
        builder.Property(m => m.Status).HasColumnName("status").HasColumnType("varchar(20)").IsRequired().HasDefaultValue("want_to_watch");
        builder.Property(m => m.PersonalRating).HasColumnName("personal_rating").HasColumnType("smallint");
        builder.Property(m => m.PersonalNote).HasColumnName("personal_note").HasColumnType("text");
        builder.Property(m => m.DateAdded).HasColumnName("date_added").HasColumnType("timestamptz").IsRequired();

        builder.HasIndex(m => m.TmdbId)
            .IsUnique()
            .HasDatabaseName("ux_library_movies_tmdb_id")
            .HasFilter("tmdb_id IS NOT NULL");

        builder.HasIndex(m => new { m.NormalizedTitle, m.ReleaseYear })
            .IsUnique()
            .HasDatabaseName("ux_library_movies_title_year")
            .HasFilter("release_year IS NOT NULL");

        builder.HasIndex(m => m.Status)
            .HasDatabaseName("ix_library_movies_status");
    }
}
