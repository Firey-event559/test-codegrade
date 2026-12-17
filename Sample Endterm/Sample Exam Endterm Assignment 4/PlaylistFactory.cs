// Do not modify this file

static class PlaylistFactory
{
    public static Song CreatePlaylist(List<Song> songs)
    {
        if (songs == null || songs.Count == 0) { return null!; }

        songs[0].Prev = songs[^1];
        for (int i = 0; i < songs.Count - 1; i++)
        {
            songs[i].Next = songs[i + 1];
            songs[i + 1].Prev = songs[i];
        }
        songs[^1].Next = songs[0];

        return songs[0];
    }
}