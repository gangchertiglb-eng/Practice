USE MusicStore;

SELECT AlbumName, Price, ReleaseDate
FROM Albums
WHERE IsAvailable = 1
AND Price > 18
ORDER BY Price DESC;

UPDATE Albums
SET Price = 21.99
WHERE AlbumID = 1;

INSERT INTO Albums
(
    AlbumName,
    ReleaseDate,
    Price,
    IsAvailable,
    ArtistID
)
VALUES
(
    N'Test Album',
    '2025-01-01',
    10.00,
    1,
    1
);

DELETE FROM Albums
WHERE AlbumName = N'Test Album';

SELECT
    Artists.ArtistName,
    COUNT(Albums.AlbumID) AS AlbumCount
FROM Artists
LEFT JOIN Albums
    ON Artists.ArtistID = Albums.ArtistID
GROUP BY Artists.ArtistName
ORDER BY AlbumCount DESC;

SELECT
    Songs.SongName,
    Albums.AlbumName,
    Artists.ArtistName
FROM Songs
INNER JOIN Albums
    ON Songs.AlbumID = Albums.AlbumID
INNER JOIN Artists
    ON Albums.ArtistID = Artists.ArtistID;

SELECT
    Artists.ArtistName,
    Albums.AlbumName
FROM Artists
LEFT JOIN Albums
    ON Artists.ArtistID = Albums.ArtistID;

SELECT
    Artists.ArtistName,
    Albums.AlbumName
FROM Artists
RIGHT JOIN Albums
    ON Artists.ArtistID = Albums.ArtistID;

SELECT * FROM Artists;

SELECT * FROM Genres;

SELECT * FROM Albums;

SELECT * FROM Songs;

SELECT * FROM Playlists;

SELECT * FROM PlaylistSongs;

ALTER TABLE Albums
ADD GenreID INT;

ALTER TABLE Albums
ADD CONSTRAINT FK_Albums_Genres
FOREIGN KEY (GenreID)
REFERENCES Genres(GenreID);

UPDATE Albums
SET GenreID = 1
WHERE AlbumID = 1;

UPDATE Albums
SET GenreID = 2
WHERE AlbumID = 2;

UPDATE Albums
SET GenreID = 3
WHERE AlbumID = 3;

