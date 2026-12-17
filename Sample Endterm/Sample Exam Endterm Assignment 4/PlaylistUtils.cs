static class PlaylistUtils
{
// GetTotalDuration
    public static int GetTotalDuration(Song playlist)
    {
        return GetTotalDuration(playlist, []);
    }
    private static int GetTotalDuration(Song song, List<Song> visited)
    {
        if(song == null || visited.Contains(song)){
            return 0;
        }

        visited.Add(song);

        return song.DurationInSeconds + GetTotalDuration(song.Next, visited);
    }

// GetSongsByArtistCount
    public static int GetSongsByArtistCount(Song playlist, string artist)
    {
        return GetSongsByArtistCount(playlist, artist, []);
    }
    private static int GetSongsByArtistCount(Song song, string artist, List<Song> visited)
    {
        if(song == null || visited.Contains(song)){
            return 0;
        }

        visited.Add(song);

        
        int count = song.Artist == artist ? 1 : 0;

        return count + GetSongsByArtistCount(song.Next, artist, visited);
        
    }
    
// InsertAfter
    public static void InsertAfter(Song playlist, string afterTitle, Song newSong)
    {
        InsertAfter(playlist, afterTitle, newSong, []);
    }
    private static void InsertAfter(Song song, string afterTitle, Song newSong, List<Song> visited)
    {
        if (song == null || visited.Contains(song))
        {
            return;
        }

        visited.Add(song);

        if (song.Title == afterTitle)
        {
            newSong.Next = song.Next;
            newSong.Prev = song;

            if (song.Next != null)
            {
                song.Next.Prev = newSong;
            }

            song.Next = newSong;
            return;
        }

        InsertAfter(song.Next, afterTitle, newSong, visited);
        }
}