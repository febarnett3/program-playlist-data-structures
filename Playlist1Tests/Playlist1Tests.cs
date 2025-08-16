using NUnit.Framework;
using System;
using System.Diagnostics;

[TestFixture]
public class PlayList1Tests
{
    [Test]
    public void TestAddSong()
    {
        var playlist = new ArrayPlayList();
        var song = new Song { Title = "Never Gonna Give You Up", Artist = "Rick Astley", Length = 1.2 };
        playlist.AddSong(song);

        Assert.That(playlist.Length(), Is.EqualTo(1));
    }

    [Test]
    public void TestAddSongPerformance()
    {
        var playlist = new ArrayPlayList();
        var stopwatch = new Stopwatch();
        int operations = 10000;

        stopwatch.Start();
        for (int i = 0; i < operations; i++)
        {
            playlist.AddSong(new Song { Title = $"Song{i}", Artist = "Test", Length = 3.0 });
        }
        stopwatch.Stop();

        Console.WriteLine($"AddSong: {stopwatch.ElapsedMilliseconds} ms for {operations} operations");
        Assert.That(playlist.Length(), Is.EqualTo(operations));
    }

    [Test]
    public void TestRemoveSongPerformance()
    {
        var playlist = new ArrayPlayList();
        int operations = 10000;

        for (int i = 0; i < operations; i++)
        {
            playlist.AddSong(new Song { Title = $"Song{i}", Artist = "Test", Length = 3.0 });
        }

        var stopwatch = new Stopwatch();
        stopwatch.Start();
        for (int i = 0; i < operations; i++)
        {
            playlist.RemoveSong(new Song { Title = $"Song{i}", Artist = "Test", Length = 3.0 });
        }
        stopwatch.Stop();

        Console.WriteLine($"RemoveSong: {stopwatch.ElapsedMilliseconds} ms for {operations} operations");
        Assert.That(playlist.Length(), Is.EqualTo(0));
    }

    [Test]
    public void TestPlayNextPerformance()
    {
        var playlist = new ArrayPlayList();
        int operations = 10000;

        for (int i = 0; i < operations; i++)
        {
            playlist.AddSong(new Song { Title = $"Song{i}", Artist = "Test", Length = 3.0 });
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
        var playlist = new ArrayPlayList();
        int operations = 10000;

        for (int i = 0; i < operations; i++)
        {
            playlist.AddSong(new Song { Title = $"Song{i}", Artist = "Test", Length = 3.0 });
        }

        var stopwatch = new Stopwatch();
        stopwatch.Start();
        for (int i = 1; i < operations; i++) // skip index 0
        {
            playlist.MoveSongUp(new Song { Title = $"Song{i}" });
        }
        stopwatch.Stop();

        Console.WriteLine($"MoveSongUp: {stopwatch.ElapsedMilliseconds} ms for {operations - 1} operations");
    }

    [Test]
    public void TestMoveSongDownPerformance()
    {
        var playlist = new ArrayPlayList();
        int operations = 10000;

        for (int i = 0; i < operations; i++)
        {
            playlist.AddSong(new Song { Title = $"Song{i}", Artist = "Test", Length = 3.0 });
        }

        var stopwatch = new Stopwatch();
        stopwatch.Start();
        for (int i = 0; i < operations - 1; i++)
        {
            playlist.MoveSongDown(new Song { Title = $"Song{i}" });
        }
        stopwatch.Stop();

        Console.WriteLine($"MoveSongDown: {stopwatch.ElapsedMilliseconds} ms for {operations - 1} operations");
    }
    
    [Test]
    public void RemoveNonExistentSongReturnsFalse()
    {
        var playlist = new ArrayPlayList();
        var song = new Song { Title = "NonExistent", Artist = "Nobody" };
        Assert.IsFalse(playlist.RemoveSong(song));
    }

    [Test]
    public void MoveUpTopSongReturnsFalse()
    {
        var playlist = new ArrayPlayList();
        var song1 = new Song { Title = "Song1", Artist = "A" };
        var song2 = new Song { Title = "Song2", Artist = "B" };
        playlist.AddSong(song1);
        playlist.AddSong(song2);
        Assert.IsFalse(playlist.MoveSongUp(song1));
    }

    [Test]
    public void PlayNextCyclesBackToFirstSong()
    {
        var playlist = new ArrayPlayList();
        var song1 = new Song { Title = "Song1", Artist = "A" };
        var song2 = new Song { Title = "Song2", Artist = "B" };
        playlist.AddSong(song1);
        playlist.AddSong(song2);

        playlist.PlayNext(); // moves current from song1 to song2
        var next = playlist.PlayNext(); // should cycle back to song1
        Assert.That(next.Title, Is.EqualTo(song1.Title));
    }
}
