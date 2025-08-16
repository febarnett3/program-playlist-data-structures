public class DictionaryPlaylist : IPlaylist
{
    private Dictionary<int, Song> songsById = new();
    private List<int> playlistOrder = new();
    private int currentIndex = 0;
    private Dictionary<string, int> songTitleToId = new();
    private int nextSongId = 1;
    public void AddSong(Song song)
    {
        // Avoid adding duplicate songs by checking if the title already exists
        if (songTitleToId.ContainsKey(song.Title))
            return;

        // Create a new SongDict instance with a unique ID
        var newSong = new SongDict(nextSongId, song.Title, song.Length, song.Artist);

        // Store the song by its ID for fast lookup
        songsById[newSong.Id] = newSong;

        // Keep track of song order (preserves playlist sequence)
        playlistOrder.Add(newSong.Id);

        // Map the song title to its ID for quick title-based lookups
        songTitleToId[song.Title] = newSong.Id;

        // Increment ID counter for the next song
        nextSongId++;
    }


    public bool RemoveSong(Song song)
    {
        if (!songTitleToId.TryGetValue(song.Title, out int songId))
            return false; // Song not found

        int indexToRemove = playlistOrder.IndexOf(songId);
        if (indexToRemove == -1)
            return false; // Song ID not in playlistOrder (shouldn't happen if dictionaries are in sync)

        songsById.Remove(songId);
        playlistOrder.RemoveAt(indexToRemove);
        songTitleToId.Remove(song.Title);
        
        if (playlistOrder.Count == 0)
        {
            currentIndex = 0; // Playlist is empty now
        }
        else if (indexToRemove < currentIndex)
        {
            // Removed song was before current, so shift currentIndex left by 1
            currentIndex--;
        }
        else if (indexToRemove == currentIndex)
        {
            // Removed the current song
            // currentIndex now points to the next song at same position,
            // but if it was the last song, wrap back to 0
            if (currentIndex >= playlistOrder.Count)
                currentIndex = 0;
        }
        
        return true;
    }

    public Song PlayNext()
    {
        // If the playlist is empty, we can't play anything
        if (playlistOrder.Count == 0)
            throw new InvalidOperationException("No songs to play.");

        // Move to the next song in the playlist (wraps to start if at the end)
        currentIndex = (currentIndex + 1) % playlistOrder.Count;

        // Get the next song's ID using the updated index
        int songId = playlistOrder[currentIndex];

        // Return the Song object using the song ID
        return songsById[songId];
    }


    public bool MoveSongUp(Song song)
    {
        if (!songTitleToId.TryGetValue(song.Title, out int songId))
            return false; // Song not found

        int index = playlistOrder.IndexOf(songId);
        if (index <= 0)
            return false; // Already at the top or not found

        // Swap with the song above
        (playlistOrder[index - 1], playlistOrder[index]) =
            (playlistOrder[index], playlistOrder[index - 1]);

        // Update currentIndex if it was affected by the swap
        if (currentIndex == index)
            currentIndex--;
        else if (currentIndex == index - 1)
            currentIndex++;

        return true;
    }

    public bool MoveSongDown(Song song)
    {
        if (!songTitleToId.TryGetValue(song.Title, out int songId))
            return false; // Song not found

        int index = playlistOrder.IndexOf(songId);
        if (index < 0 || index >= playlistOrder.Count - 1)
            return false; // Already at the bottom or not found

        // Swap with the song below
        (playlistOrder[index], playlistOrder[index + 1]) =
            (playlistOrder[index + 1], playlistOrder[index]);

        // Update currentIndex if it was affected by the swap
        if (currentIndex == index)
            currentIndex++;
        else if (currentIndex == index + 1)
            currentIndex--;

        return true;
    }

    public void ShowPlaylist()
    {
        // If there are no songs in the playlist, display a message and exit
        if (playlistOrder.Count == 0)
        {
            Console.WriteLine("Playlist is empty.");
            return;
        }

        // Get the currently playing song using the currentIndex
        Song currentSong = songsById[playlistOrder[currentIndex]];
        Console.WriteLine($"Currently Playing: \"{currentSong.Title}\" by {currentSong.Artist}");
        Console.WriteLine();
        Console.WriteLine("Your Playlist:");

        // Loop through the playlist in order and display each song
        foreach (int id in playlistOrder)
        {
            if (songsById[id] is SongDict song)
            {
                Console.WriteLine(song.ToString());
            }
        }
    }


    public int Length()
    {
        return playlistOrder.Count;
    }
}