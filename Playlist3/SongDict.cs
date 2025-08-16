public class SongDict : Song
{
    public int Id { get; }
    
    public SongDict(int id, string title, double length, string artist)
    {
        Id = id;
        Title = title;
        Length = length;
        Artist = artist;
    }

    public override string ToString()
    {
        return $"\"{Title}\" by {Artist} ({Length} s)";
    }
}