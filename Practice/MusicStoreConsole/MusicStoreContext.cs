using Microsoft.EntityFrameworkCore;

namespace MusicStoreConsole
{
    public class MusicStoreContext : DbContext
    {
        private readonly string _connectionString;

        public MusicStoreContext(string connectionString)
        {
            _connectionString = connectionString;
        }

        public DbSet<Artist> Artists { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(_connectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Artist>().ToTable("Artists");

            modelBuilder.Entity<Artist>()
                .HasKey(artist => artist.ArtistId);

            modelBuilder.Entity<Artist>()
                .Property(artist => artist.ArtistId)
                .HasColumnName("ArtistID");
        }
    }
}
