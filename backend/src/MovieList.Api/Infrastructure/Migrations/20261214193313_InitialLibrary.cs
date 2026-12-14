using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MovieList.Api.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialLibrary : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "library_movies",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Source = table.Column<string>(type: "varchar(10)", nullable: false),
                    TmdbId = table.Column<int>(type: "integer", nullable: true),
                    Title = table.Column<string>(type: "varchar(300)", nullable: false),
                    OriginalTitle = table.Column<string>(type: "varchar(300)", nullable: true),
                    NormalizedTitle = table.Column<string>(type: "varchar(300)", nullable: false),
                    ReleaseYear = table.Column<short>(type: "smallint", nullable: true),
                    PosterPath = table.Column<string>(type: "varchar(200)", nullable: true),
                    Overview = table.Column<string>(type: "text", nullable: true),
                    Genres = table.Column<string[]>(type: "text[]", nullable: true),
                    RuntimeMinutes = table.Column<int>(type: "integer", nullable: true),
                    TmdbRating = table.Column<decimal>(type: "numeric(3,1)", nullable: true),
                    Status = table.Column<string>(type: "varchar(20)", nullable: false, defaultValue: "want_to_watch"),
                    PersonalRating = table.Column<short>(type: "smallint", nullable: true),
                    PersonalNote = table.Column<string>(type: "text", nullable: true),
                    DateAdded = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_library_movies", x => x.Id);
                    table.CheckConstraint("ck_library_movies_manual_requires_year", "source = 'tmdb' OR release_year IS NOT NULL");
                    table.CheckConstraint("ck_library_movies_personal_rating_range", "personal_rating IS NULL OR (personal_rating BETWEEN 1 AND 10)");
                    table.CheckConstraint("ck_library_movies_rating_only_watched", "personal_rating IS NULL OR status = 'watched'");
                    table.CheckConstraint("ck_library_movies_source", "source IN ('tmdb', 'manual')");
                    table.CheckConstraint("ck_library_movies_status", "status IN ('want_to_watch', 'watched')");
                    table.CheckConstraint("ck_library_movies_tmdb_id_matches_source", "(source = 'tmdb') = (tmdb_id IS NOT NULL)");
                });

            migrationBuilder.CreateIndex(
                name: "ix_library_movies_status",
                table: "library_movies",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "ux_library_movies_title_year",
                table: "library_movies",
                columns: new[] { "NormalizedTitle", "ReleaseYear" },
                unique: true,
                filter: "release_year IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ux_library_movies_tmdb_id",
                table: "library_movies",
                column: "TmdbId",
                unique: true,
                filter: "tmdb_id IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "library_movies");
        }
    }
}
