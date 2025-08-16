public class NotFiningPlaylist : IPlaylist
{
    private readonly bool _speak;

    public NotFiningPlaylist(bool speak = true)
    {
        _speak = speak;
    }

    public void AddSong(Song song)
    {
        if (_speak)
            Console.WriteLine("I'm just adding so I don't get fined.");
    }

    public bool RemoveSong(Song song)
    {
        if (_speak)
            Console.WriteLine("I'm just removing so I don't get fined.");
        return false;
    }

    public Song PlayNext()
    {
        if (_speak)
            Console.WriteLine("I'm just playing next so I don't get fined.");
        return null;
    }

    public bool MoveSongUp(Song song)
    {
        if (_speak)
            Console.WriteLine("I'm just moving the song up so I don't get fined.");
        return false;
    }

    public bool MoveSongDown(Song song)
    {
        if (_speak)
            Console.WriteLine("I'm just moving the song down so I don't get fined.");
        return false;
    }

    public void ShowPlaylist()
    {
        if (_speak)
            Console.WriteLine("I'm just here so I don't get fined.");
    }

    public int Length()
    {
        if (_speak)
            Console.WriteLine("I'm just 1 so I don't get fined.");
        return 1;
    }
}