public interface IPlaylist
{
    void AddSong(Song song);
    bool RemoveSong(Song song);
    Song PlayNext();
    bool MoveSongUp(Song song);
    bool MoveSongDown(Song song);
    void ShowPlaylist();
    int Length();
}