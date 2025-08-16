public class LinkedSong : Song
{
    public LinkedSong Next { get; set; }
    public LinkedSong Prev { get; set; }

    public LinkedSong(string title, double length, string artist)
    {
        Title = title;
        Length = length;
        Artist = artist;
    }

    public override string ToString()
    {
        return $"\"{Title}\" by {Artist} ({Length} s)";
    }
}