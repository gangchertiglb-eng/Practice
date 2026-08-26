using System;

namespace MusicStoreConsole
{
    public class Artist
    {
        public int ArtistId { get; set; }

        public Guid ArtistGuid { get; set; }

        public string ArtistName { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}