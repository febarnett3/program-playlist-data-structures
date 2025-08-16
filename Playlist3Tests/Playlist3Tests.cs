using NUnit.Framework;
using System.Diagnostics;

public class Playlist3Tests
{
    [Test]
    public void TestAddSong1()
    {
        var playlist = new DictionaryPlaylist();
        var song = new SongDict(0, "Never Gonna Give You Up", 72, "Rick Astley"); // length in seconds
        playlist.AddSong(song);

        Assert.That(playlist.Length(), Is.EqualTo(1));
    }

    [Test]
    public void TestAddSongPerformance()
    {
        var playlist = new DictionaryPlaylist();
        var stopwatch = new Stopwatch();
        int operations = 10000;
        stopwatch.Start();
        for (int i = 0; i < operations; i++)
        {
            var song = new SongDict(0, $"Song{i}", 180, "Test Artist");
            playlist.AddSong(song);
        }
        stopwatch.Stop();
        TestContext.WriteLine($"AddSong: {stopwatch.ElapsedMilliseconds} ms for {operations} operations");
    }

    [Test]
    public void TestRemoveSongPerformance()
    {
        var playlist = new DictionaryPlaylist();
        int operations = 10000;

        for (int i = 0; i < operations; i++)
        {
            playlist.AddSong(new SongDict(0, $"Song{i}", 180, "Test Artist"));
        }

        var stopwatch = new Stopwatch();
        stopwatch.Start();
        for (int i = 0; i < operations; i++)
        {
            playlist.RemoveSong(new SongDict(0, $"Song{i}", 180, "Test Artist"));
        }
        stopwatch.Stop();
        TestContext.WriteLine($"RemoveSong: {stopwatch.ElapsedMilliseconds} ms for {operations} operations");
    }

    [Test]
    public void TestPlayNextPerformance()
    {
        var playlist = new DictionaryPlaylist();
        int operations = 10000;

        for (int i = 0; i < operations; i++)
        {
            playlist.AddSong(new SongDict(0, $"Song{i}", 180, "Test Artist"));
        }

        var stopwatch = new Stopwatch();
        stopwatch.Start();
        for (int i = 0; i < operations; i++)
        {
            playlist.PlayNext();
        }
        stopwatch.Stop();
        TestContext.WriteLine($"PlayNext: {stopwatch.ElapsedMilliseconds} ms for {operations} operations");
    }

    [Test]
    public void TestMoveSongUpPerformance()
    {
        var playlist = new DictionaryPlaylist();
        int operations = 10000;

        for (int i = 0; i < operations; i++)
        {
            playlist.AddSong(new SongDict(0, $"Song{i}", 180, "Test Artist"));
        }

        var stopwatch = new Stopwatch();
        stopwatch.Start();
        for (int i = 1; i < operations; i++) // start from 1 because 0 can't move up
        {
            playlist.MoveSongUp(new SongDict(0, $"Song{i}", 180, "Test Artist"));
        }
        stopwatch.Stop();
        TestContext.WriteLine($"MoveSongUp: {stopwatch.ElapsedMilliseconds} ms for {operations} operations");
    }

    [Test]
    public void TestMoveSongDownPerformance()
    {
        var playlist = new DictionaryPlaylist();
        int operations = 10000;

        for (int i = 0; i < operations; i++)
        {
            playlist.AddSong(new SongDict(0, $"Song{i}", 180, "Test Artist"));
        }

        var stopwatch = new Stopwatch();
        stopwatch.Start();
        for (int i = 0; i < operations - 1; i++) // up to Count-2, since last can't move down
        {
            playlist.MoveSongDown(new SongDict(0, $"Song{i}", 180, "Test Artist"));
        }
        stopwatch.Stop();
        TestContext.WriteLine($"MoveSongDown: {stopwatch.ElapsedMilliseconds} ms for {operations} operations");
    }
    [Test]
    public void TestRemoveSongOnEmptyPlaylist()
    {
        var playlist = new DictionaryPlaylist();
        var song = new SongDict(0, "NonExistent", 120, "Nobody");
        Assert.IsFalse(playlist.RemoveSong(song));
    }

    [Test]
    public void TestPlayNextOnEmptyPlaylistThrows()
    {
        var playlist = new DictionaryPlaylist();
        Assert.Throws<InvalidOperationException>(() => playlist.PlayNext());
    }

    [Test]
    public void TestMoveSongUpNotFoundReturnsFalse()
    {
        var playlist = new DictionaryPlaylist();
        var song = new SongDict(0, "MissingSong", 100, "NoArtist");
        Assert.IsFalse(playlist.MoveSongUp(song));
    }

    [Test]
    public void TestMoveSongDownNotFoundReturnsFalse()
    {
        var playlist = new DictionaryPlaylist();
        var song = new SongDict(0, "MissingSong", 100, "NoArtist");
        Assert.IsFalse(playlist.MoveSongDown(song));
    }

    [Test]
    public void TestMoveSongUpAtTopReturnsFalse()
    {
        var playlist = new DictionaryPlaylist();
        playlist.AddSong(new SongDict(0, "TopSong", 150, "Artist1"));
        Assert.IsFalse(playlist.MoveSongUp(new SongDict(0, "TopSong", 150, "Artist1")));
    }

    [Test]
    public void TestMoveSongDownAtBottomReturnsFalse()
    {
        var playlist = new DictionaryPlaylist();
        playlist.AddSong(new SongDict(0, "BottomSong", 150, "Artist1"));
        Assert.IsFalse(playlist.MoveSongDown(new SongDict(0, "BottomSong", 150, "Artist1")));
    }

    [Test]
    public void TestMoveSongUpAndDownBehavior()
    {
        var playlist = new DictionaryPlaylist();
        playlist.AddSong(new SongDict(0, "Song1", 100, "A"));
        playlist.AddSong(new SongDict(0, "Song2", 110, "B"));
        playlist.AddSong(new SongDict(0, "Song3", 120, "C"));

        // Playlist order initially: Song1, Song2, Song3

        // Move Song2 up (from index 1 to 0)
        Assert.IsTrue(playlist.MoveSongUp(new SongDict(0, "Song2", 110, "B")));

        // Move Song3 down (should fail because it's already last)
        Assert.IsFalse(playlist.MoveSongDown(new SongDict(0, "Song3", 120, "C")));

        // Move Song1 down (from index 1 to 2)
        Assert.IsTrue(playlist.MoveSongDown(new SongDict(0, "Song1", 100, "A")));

        // Now the expected order is: Song2, Song3, Song1

        // To verify order, call PlayNext three times and collect titles:
        // Reset currentIndex so PlayNext starts at beginning
        typeof(DictionaryPlaylist)
            .GetField("currentIndex", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(playlist, -1);

        var playedTitles = new List<string>();
        for (int i = 0; i < 3; i++)
        {
            playedTitles.Add(playlist.PlayNext().Title);
        }

        var expectedOrder = new List<string> { "Song2", "Song3", "Song1" };
        CollectionAssert.AreEqual(expectedOrder, playedTitles);
    }
    
    [Test]
    public void PerformanceTest_FindSongByTitle()
    {
        var playlist = new DictionaryPlaylist();
        int count = 100_000;

        for (int i = 0; i < count; i++)
            playlist.AddSong(new SongDict(0, $"Song{i}", 180, "Artist"));

        var stopwatch = Stopwatch.StartNew();
        for (int i = 0; i < count; i++)
        {
            var song = new SongDict(0, $"Song{i}", 180, "Artist");
            bool found = playlist.MoveSongUp(song) || playlist.MoveSongDown(song) || playlist.RemoveSong(song);
        }
        stopwatch.Stop();

        TestContext.WriteLine($"Mixed find-related ops on {count} songs took {stopwatch.ElapsedMilliseconds} ms");
    }

    [Test]
    public void TestShowPlaylistDoesNotCrashWithEmptyAndPopulated()
    {
        var playlist = new DictionaryPlaylist();
        Assert.DoesNotThrow(() => playlist.ShowPlaylist());

        playlist.AddSong(new SongDict(0, "OnlySong", 200, "SoloArtist"));
        Assert.DoesNotThrow(() => playlist.ShowPlaylist());
    }
}
