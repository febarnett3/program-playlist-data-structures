using NUnit.Framework;
using System;
using System.Diagnostics;

public class Playlist2Tests
{
    [Test]
    public void TestAddSong1()
    {
        var playlist = new LinkedListPlaylist();
        var song = new LinkedSong("Never Gonna Give You Up", 1.2, "Rick Astley");
        playlist.AddSong(song);

        Assert.That(playlist.Length(), Is.EqualTo(1));
    }

    [Test]
    public void TestAddSongPerformance()
    {
        var playlist = new LinkedListPlaylist();
        var stopwatch = new Stopwatch();
        int operations = 10000;

        stopwatch.Start();
        for (int i = 0; i < operations; i++)
        {
            playlist.AddSong(new LinkedSong($"Song{i}", 3.0, "Test"));
        }
        stopwatch.Stop();

        Console.WriteLine($"AddSong: {stopwatch.ElapsedMilliseconds} ms for {operations} operations");
    }

    [Test]
    public void TestRemoveSongPerformance()
    {
        var playlist = new LinkedListPlaylist();
        int operations = 10000;

        for (int i = 0; i < operations; i++)
        {
            playlist.AddSong(new LinkedSong($"Song{i}", 3.0, "Test"));
        }

        var stopwatch = new Stopwatch();
        stopwatch.Start();
        for (int i = 0; i < operations; i++)
        {
            playlist.RemoveSong(new LinkedSong($"Song{i}", 3.0, "Test"));
        }
        stopwatch.Stop();

        Console.WriteLine($"RemoveSong: {stopwatch.ElapsedMilliseconds} ms for {operations} operations");
    }

    [Test]
    public void TestPlayNextPerformance()
    {
        var playlist = new LinkedListPlaylist();
        int operations = 10000;

        for (int i = 0; i < operations; i++)
        {
            playlist.AddSong(new LinkedSong($"Song{i}", 3.0, "Test"));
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
        var playlist = new LinkedListPlaylist();
        int operations = 10000;

        for (int i = 0; i < operations; i++)
        {
            playlist.AddSong(new LinkedSong($"Song{i}", 3.0, "Test"));
        }

        var stopwatch = new Stopwatch();
        stopwatch.Start();
        for (int i = 1; i < operations; i++) // Start at 1, since first can't be moved up
        {
            playlist.MoveSongUp(new LinkedSong($"Song{i}", 3.0, "Test"));
        }
        stopwatch.Stop();

        Console.WriteLine($"MoveSongUp: {stopwatch.ElapsedMilliseconds} ms for {operations} operations");
    }

    [Test]
    public void TestMoveSongDownPerformance()
    {
        var playlist = new LinkedListPlaylist();
        int operations = 10000;

        for (int i = 0; i < operations; i++)
        {
            playlist.AddSong(new LinkedSong($"Song{i}", 3.0, "Test"));
        }

        var stopwatch = new Stopwatch();
        stopwatch.Start();
        for (int i = 0; i < operations - 1; i++) // Stop at second-to-last
        {
            playlist.MoveSongDown(new LinkedSong($"Song{i}", 3.0, "Test"));
        }
        stopwatch.Stop();

        Console.WriteLine($"MoveSongDown: {stopwatch.ElapsedMilliseconds} ms for {operations} operations");
    }
    
    [Test]
    public void TestAddMultipleSongsOrder()
    {
        var playlist = new LinkedListPlaylist();
        var song1 = new LinkedSong("Song A", 200, "Artist A");
        var song2 = new LinkedSong("Song B", 210, "Artist B");

        playlist.AddSong(song1);
        playlist.AddSong(song2);

        playlist.ShowPlaylist(); // optionally inspect console output
        Assert.That(playlist.Length(), Is.EqualTo(2));
    }
    
    [Test]
    public void TestRemoveSongNotFound()
    {
        var playlist = new LinkedListPlaylist();
        var song = new LinkedSong("Nonexistent", 180, "Nobody");

        bool removed = playlist.RemoveSong(song);
        Assert.IsFalse(removed);
    }

    [Test]
    public void TestPlayNextCyclesToBeginning()
    {
        var playlist = new LinkedListPlaylist();
        var song1 = new LinkedSong("First", 100, "A");
        var song2 = new LinkedSong("Second", 120, "B");

        playlist.AddSong(song1);
        playlist.AddSong(song2);

        playlist.PlayNext(); // Now playing "Second"
        var result = playlist.PlayNext(); // Should wrap back to "First"

        Assert.That(result.Title, Is.EqualTo("First"));
    }
    
    [Test]
    public void TestMoveFirstSongUpFails()
    {
        var playlist = new LinkedListPlaylist();
        var song = new LinkedSong("Only Song", 200, "Artist");

        playlist.AddSong(song);
        bool moved = playlist.MoveSongUp(song);

        Assert.IsFalse(moved);
    }

    [Test]
    public void TestMoveLastSongDownFails()
    {
        var playlist = new LinkedListPlaylist();
        var song1 = new LinkedSong("Song1", 100, "A");
        var song2 = new LinkedSong("Song2", 120, "B");

        playlist.AddSong(song1);
        playlist.AddSong(song2);

        bool moved = playlist.MoveSongDown(song2);
        Assert.IsFalse(moved);
    }
    
    [Test]
    public void TestRemoveCurrentlyPlaying()
    {
        var playlist = new LinkedListPlaylist();
        var song1 = new LinkedSong("One", 100, "X");
        var song2 = new LinkedSong("Two", 120, "Y");

        playlist.AddSong(song1);
        playlist.AddSong(song2);

        playlist.PlayNext(); // Playing song2
        bool removed = playlist.RemoveSong(song2); // Remove current

        Assert.IsTrue(removed);
        Assert.DoesNotThrow(() => playlist.PlayNext()); // Should go back to song1
    }

    [Test]
    public void TestPlayNextWithEmptyPlaylistThrows()
    {
        var playlist = new LinkedListPlaylist();

        Assert.Throws<InvalidOperationException>(() => playlist.PlayNext());
    }

}
