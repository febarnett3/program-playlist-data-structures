using System;
using System.Collections.Generic;

public class ArrayPlayList : IPlaylist
{
    private readonly List<Song> _songs;
    private Song? _currentSong;

    public ArrayPlayList()
    {
        _songs = new List<Song>();
        _currentSong = null;
    }
    
    public void AddSong(Song song)
    {
        // Add song and update current song
        _songs.Add(song);
        if (_currentSong == null)
        {
            _currentSong = song;
        }
    }

    public bool RemoveSong(Song song)
    {
        // index of song to remove
        int index = _songs.FindIndex(s =>
            s.Title.Equals(song.Title, StringComparison.OrdinalIgnoreCase));

        if (index >= 0)
        {
            // If the current song is being removed
            if (_songs[index] == _currentSong)
            {
                // If there's another song, try to select a replacement
                if (_songs.Count > 1)
                {
                    if (index < _songs.Count - 1)
                        _currentSong = _songs[index + 1]; // next song
                    else
                        _currentSong = _songs[index - 1]; // previous song
                }
                else
                {
                    _currentSong = null; // playlist will be empty
                }
            }

            _songs.RemoveAt(index);
            return true;
        }

        return false;
    }

    public Song PlayNext()
    {
        // check is playlist is empty
        if (_songs.Count == 0)
            throw new InvalidOperationException("No songs to play.");

        if (_currentSong == null || !_songs.Contains(_currentSong))
        {
            _currentSong = _songs[0];  // start fresh from beginning
        }
        else
        {
            int index = _songs.IndexOf(_currentSong);
            _currentSong = _songs[(index + 1) % _songs.Count];  // wrap around
        }

        return _currentSong;
    }

    public bool MoveSongUp(Song song)
    {
        int index = _songs.FindIndex(s => s.Title.Equals(song.Title, StringComparison.OrdinalIgnoreCase));
        if (index > 0)
        {
            // swap spots
            var temp = _songs[index - 1];
            _songs[index - 1] = _songs[index];
            _songs[index] = temp;
            return true;
        }
        return false;
    }

    public bool MoveSongDown(Song song)
    {
        int index = _songs.FindIndex(s => s.Title.Equals(song.Title, StringComparison.OrdinalIgnoreCase));
        if (index >= 0 && index < _songs.Count - 1)
        {
            // swap spots
            var temp = _songs[index + 1];
            _songs[index + 1] = _songs[index];
            _songs[index] = temp;
            return true;
        }
        return false;
    }


    public void ShowPlaylist()
    {
        Console.WriteLine(_currentSong != null
            ? $"Currently Playing: \"{_currentSong.Title}\" by {_currentSong.Artist}"
            : "No song is currently playing.");

        Console.WriteLine();
        foreach (var song in _songs)
        {
            Console.WriteLine($"\"{song.Title}\" by {song.Artist} ({song.Length}s)");
        }
    }

    public int Length()
    {
        return _songs.Count;
    }
}
