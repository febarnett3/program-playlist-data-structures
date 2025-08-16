public class LinkedListPlaylist : IPlaylist
{
    private LinkedSong? _head;
    private LinkedSong? _tail;
    private LinkedSong? _currentSong;
    
    public LinkedListPlaylist()
    {
        _head = null;
        _tail = null;
        _currentSong = null;
    }
    
    public void AddSong(Song song)
    {
        // Wrap the Song data in a LinkedSong node
        LinkedSong songToAdd = new LinkedSong(song.Title, song.Length, song.Artist);
        
        // If the playlist is empty, initialize head, tail, and current song
        if (_head == null)
        {
            _head = _tail = songToAdd;
            _currentSong = _head;
        }
        else
        {
            // Append the new song to the end of the linked list
            songToAdd.Prev = _tail;
            _tail.Next = songToAdd;
            _tail = songToAdd;
        }
    }

    public bool RemoveSong(Song song)
    {
        // identify song to remove by title
        LinkedSong? songToRemove = FindSongByTitle(song.Title);
        if (songToRemove == null)
            return false;

        // Update current song if it's the one being removed
        if (_currentSong == songToRemove)
            _currentSong = songToRemove.Next ?? songToRemove.Prev;

        // Update head and tail if necessary
        if (songToRemove == _head)
            _head = songToRemove.Next;
        if (songToRemove == _tail)
            _tail = songToRemove.Prev;

        // Update surrounding nodes
        if (songToRemove.Prev != null)
            songToRemove.Prev.Next = songToRemove.Next;
        if (songToRemove.Next != null)
            songToRemove.Next.Prev = songToRemove.Prev;

        return true;
    }




    public Song PlayNext()
    {
        // If the playlist is empty, we can't play anything
        if (_head == null)
            throw new InvalidOperationException("Playlist is empty.");
        
        // If this is the first time playing, start from the head
        if (_currentSong == null)
        {
            _currentSong = _head;
        }
        else
        {
            // Move to the next song, or wrap around to the start if at the end
            _currentSong = _currentSong.Next ?? _head;
        }
        
        // Return the current song
        return _currentSong;
    }

    public bool MoveSongUp(Song song)
    {
        // Find the node corresponding to the song title
        LinkedSong? node = FindSongByTitle(song.Title);
    
        // Can't move up if the song isn't found or is already at the top
        if (node == null || node.Prev == null)
            return false;

        LinkedSong prev = node.Prev;
        LinkedSong beforePrev = prev.Prev;
        LinkedSong next = node.Next;

        // Rearranging pointers to swap node with its previous node
        if (beforePrev != null)
            beforePrev.Next = node;
        else
            _head = node; // Node becomes the new head if it was second

        node.Prev = beforePrev;
        node.Next = prev;

        prev.Prev = node;
        prev.Next = next;

        // Update next node's previous pointer, if next exists
        if (next != null)
            next.Prev = prev;
        else if (_tail == node)
            _tail = prev; // If node was the tail, update it

        return true;
    }

    public bool MoveSongDown(Song song)
    {
        // Find the node corresponding to the song title
        LinkedSong node = FindSongByTitle(song.Title);

        // Can't move down if song isn't found or is already last
        if (node == null || node.Next == null)
            return false;

        LinkedSong next = node.Next;
        LinkedSong prev = node.Prev;
        LinkedSong afterNext = next.Next;

        // Connect the previous node (if it exists) to next
        if (prev != null)
            prev.Next = next;
        else
            _head = next; // If node was the head, next becomes the new head

        next.Prev = prev;

        // Swap node and next
        next.Next = node;
        node.Prev = next;

        // Connect node to the node after next
        node.Next = afterNext;
        if (afterNext != null)
            afterNext.Prev = node;
        else
            _tail = node; // If node was second-to-last, it’s now the tail

        return true;
    }
    

    public void ShowPlaylist()
    {
        LinkedSong current = _head;

        // Check if the playlist is empty
        if (current == null)
        {
            Console.WriteLine("Playlist is empty.");
            return;
        }

        // Display the currently playing song if one is selected
        if (_currentSong != null)
        {
            Console.WriteLine($"Currently Playing: \"{_currentSong.Title}\" by {_currentSong.Artist}");
        }
        else
        {
            Console.WriteLine("No song is currently playing.");
        }

        // Print out the full playlist
        Console.WriteLine("\nYour Playlist:");
        while (current != null)
        {
            Console.WriteLine(current.ToString());  // Uses LinkedSong's ToString() to format output
            current = current.Next;  // Move to the next song in the list
        }
    }



    public int Length()
    {
        int count = 0;
        LinkedSong current = _head;

        while (current != null)
        {
            count++;
            current = current.Next;
        }
        
        // Return number of nodes
        return count;
    }
    
    // Searches the linked list for a song with a matching title
    private LinkedSong? FindSongByTitle(string title)
    {
        LinkedSong current = _head;

        // Traverse the list from head to tail
        while (current != null)
        {
            // Case-insensitive comparison to find the song by title
            if (current.Title.Equals(title, StringComparison.OrdinalIgnoreCase))
            {
                return current; // Found the song node in the list
            }
            current = current.Next; // Move to the next node
        }

        return null; // Song not found
    }


}