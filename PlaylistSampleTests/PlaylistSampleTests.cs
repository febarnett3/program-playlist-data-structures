using NUnit.Framework;
using System.Diagnostics;

public class PlaylistSampleTests
{
    [Test]
    public void TestAddSong1()
    {
        var playlist = new NotFiningPlaylist();
        var song = new Song() { Artist = "Rick Astley", Length = 1.2, Title = "Never Gonna Give You Up" };
        playlist.AddSong(song);
        
        Assert.That(playlist.Length, Is.EqualTo(1));
    }

    [Test]
    public void TestAddSongPerformance()
    {
        var playlist = new NotFiningPlaylist(false);
        var stopwatch = new Stopwatch();
        int operations = 10000;
        stopwatch.Start();
        for (int i = 0; i < operations; i++)
        {
            playlist.AddSong(new Song() { Title = $"Song{i}", Artist = "Test", Length = 3.0 });
        }
        stopwatch.Stop();
        Console.WriteLine($"AddSong: {stopwatch.ElapsedMilliseconds} ms for {operations} operations");
    }

    [Test]
    public void TestRemoveSongPerformance()
    {
        var playlist = new NotFiningPlaylist(false);
        int operations = 10000;
        // Add songs first so we can remove them
        for (int i = 0; i < operations; i++)
        {
            playlist.AddSong(new Song() { Title = $"Song{i}", Artist = "Test", Length = 3.0 });
        }
        var stopwatch = new Stopwatch();
        stopwatch.Start();
        for (int i = 0; i < operations; i++)
        {
            playlist.RemoveSong(new Song() { Title = $"Song{i}", Artist = "Test", Length = 3.0 });
        }
        stopwatch.Stop();
        Console.WriteLine($"RemoveSong: {stopwatch.ElapsedMilliseconds} ms for {operations} operations");
    }

    [Test]
    public void TestPlayNextPerformance()
    {
        var playlist = new NotFiningPlaylist(false);
        int operations = 10000;
        // Add songs first so we can play them
        for (int i = 0; i < operations; i++)
        {
            playlist.AddSong(new Song() { Title = $"Song{i}", Artist = "Test", Length = 3.0 });
        }
        var stopwatch = new Stopwatch();
        stopwatch.Start();
        for (int i = 0; i < operations; i++)
        {
            playlist.PlayNext();
        }
        stopwatch.Stop();
        Console.WriteLine($"PlayNext: {stopwatch.ElapsedMilliseconds} ms for {operations} operations");
    }

    [Test]
    public void TestMoveSongUpPerformance()
    {
        var playlist = new NotFiningPlaylist(false);
        int operations = 10000;
        // Add songs first so we can move them
        for (int i = 0; i < operations; i++)
        {
            playlist.AddSong(new Song() { Title = $"Song{i}", Artist = "Test", Length = 3.0 });
        }
        var stopwatch = new Stopwatch();
        stopwatch.Start();
        for (int i = 0; i < operations; i++)
        {
            playlist.MoveSongUp(new Song() { Title = $"Song{i}", Artist = "Test", Length = 3.0 });
        }
        stopwatch.Stop();
        Console.WriteLine($"MoveSongUp: {stopwatch.ElapsedMilliseconds} ms for {operations} operations");
    }

    [Test]
    public void TestMoveSongDownPerformance()
    {
        var playlist = new NotFiningPlaylist(false);
        int operations = 10000;
        // Add songs first so we can move them
        for (int i = 0; i < operations; i++)
        {
            playlist.AddSong(new Song() { Title = $"Song{i}", Artist = "Test", Length = 3.0 });
        }
        var stopwatch = new Stopwatch();
        stopwatch.Start();
        for (int i = 0; i < operations; i++)
        {
            playlist.MoveSongDown(new Song() { Title = $"Song{i}", Artist = "Test", Length = 3.0 });
        }
        stopwatch.Stop();
        Console.WriteLine($"MoveSongDown: {stopwatch.ElapsedMilliseconds} ms for {operations} operations");
    }
}