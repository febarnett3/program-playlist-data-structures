# Playlist Report

## Give background and context

This is my report. I implemented the same project, a music playlist, 3 times, but with a different data structure. I implemented it using a List, then a Linked List, and finally a Dictionary with a List.

## Talk about the implementation and performance of your playlist with an Array / List

My ArrayPlayList uses a dynamic array (List<Song>) to store the songs, which makes adding new songs really fast—basically O(1) on average.
But for other things like removing a song, playing the next one, or moving songs around, it takes O(n) time since I have to search through
the list to find the song by its title. Removing also means shifting everything after that song, which slows things down more. This setup
is simple and works fine for smaller or medium-sized playlists, but it might start getting slower with a huge list. One idea to make it better would be to store the index of the current song instead of a reference, which could help with lookups. Overall though, this array-based structure makes sense when I care about keeping the song order and the playlist isn’t too big.

## Talk about the implementation and performance of your playlist with a Linked List

A LinkedListPlaylist gives you a flexible way to manage songs, especially when you're making a lot of changes to the list. Each song is a node that points to the next one, so you go through the playlist one song at a time. Adding to the end is fast, O(1) if you keep a tail pointer, so that part's efficient. But when it comes to removing or moving songs, it takes O(n) since you have to search through the list to find the one you want. Linked lists are great for making changes in the middle or at the end because you don’t have to shift everything like in an array. The downside is you can’t jump straight to a song by index, you have to traverse to get there. Some things like PlayNext are easy (just move to the next node), but others like MoveSongUp or RemoveSong are trickier since you have to keep track of the previous node too. Overall, linked lists work better if your playlist is changing a lot and you're mostly moving through it in order. They’re not the best if you need to look up songs by position all the time.

## Talk about the implementation and performance of your playlist with a Dictionary

In this version of the playlist, I used dictionaries to make adding, finding, and removing songs super fast and efficient. I used a Dictionary<int, Song> to store the songs by ID and a Dictionary<string, int> to map the song titles to those IDs. This setup lets me do lookups, additions, and removals in constant time, O(1), which is way faster than using a list or even a binary search tree (BST). A list would take O(n) time to search through everything, and a BST would take O(log n), so the dictionary is the best choice for speed. The only trade-off is that dictionaries don’t keep things in any natural order, like alphabetical, so I used a separate playlistOrder list to keep track of the order the user adds songs. Reordering songs in that list takes O(n) time when needed, like with move or remove operations. But overall, this structure is great when quick access by title matters more than sorting, and I think it works really well for this playlist.

## Which would you choose? Why? What if you had to implement other features such as Shuffle or Play Next - how would that affect your choice?

If I had to choose one version to keep using, I’d go with the DictionaryPlaylist. The biggest reason is performance, adding, finding, and removing songs all happen in constant time (O(1)), which makes it super efficient even if the playlist gets really large. I’m also keeping track of the playlist order separately using a list, so I still have control over how songs are played or rearranged. This setup gives me the best balance between speed and flexibility.
If I wanted to add features like Shuffle, this version would be great because I can just shuffle the playlistOrder list without affecting the actual data. It’s clean and only takes O(n) time to shuffle. For Play Next, the current index just moves forward one step and wraps around, which is simple and fast too.
The Linked List version isn’t quite as good here. It’s helpful if you're inserting or removing from the middle often, since you don’t have to shift everything like in a list, but finding a song by title still takes O(n) time because you have to walk through each node one by one. Also, moving songs up or down gets tricky since you have to keep track of previous nodes manually.
As for the BST, it’s better than a list or linked list for search speed (O(log n)), but still slower than the dictionary. It would be useful if I needed things sorted, like if I always wanted songs listed in alphabetical order. But that’s not really a top priority for me here. Also, writing a BST is more complicated to manage correctly, especially with rebalancing if needed, and it’s just overkill for what I need.
In the end, the DictionaryPlaylist offers the best performance for what matters most to me: fast access by song title, flexible custom ordering, and easy support for features like Shuffle and Play Next. It fits the way I want the playlist to work. However, if I were dealing with a large playlist that frequently removes or moves songs, I would consider using a combination of a dictionary and a linked list instead, since that approach would allow removals and moves to run in constant time (O(1)), making those operations much more efficient.

## O(n) Performance Comparison:

| Structure          | Add Song | Remove Song | Find Song | Keep Order? | Sorted? |
| ------------------ | -------- | ----------- | --------- | ----------- | ------- |
| Array/List         | O(1)     | O(n)        | O(n)      | Yes         | No      |
| Linked List        | O(1)     | O(n)        | O(n)      | Yes         | No      |
| Binary Search Tree | O(log n) | O(log n)    | O(log n)  | No\*        | Yes     |
| Dictionary         | O(1)     | O(1)        | O(1)      | With list   | No      |

## Performance (in ms) of Implemented Data Structures for 10000 Operations:

| Structure   | Add Song | Remove Song | Play Next | Move Up | Move Down |
| ----------- | -------- | ----------- | --------- | ------- | --------- |
| Array/List  | 2 ms     | 15 ms       | 322 ms    | 858 ms  | 807 ms    |
| Linked List | 4 ms     | 10 ms       | 0 ms      | 844 ms  | 687 ms    |
| Dictionary  | 14 ms    | 76 ms       | 0 ms      | 21 ms   | 12 ms     |

**I notice that some methods for dictionary are slowed due to the list I use to keep order of the playlist.
I might consider using a linked list instead if the scope of my playlist was bigger and speed up time was needed.**

## My Final Recommendation...

When I looked at different data structures for the playlist, I noticed some clear trade-offs. Using a dictionary with an array (list) is really fast for adding and finding songs since dictionary lookups are basically O(1). But removals and moving songs around slow down because the array has to shift elements, which takes O(n) time. A linked list combined with a dictionary handles removals and moves much faster since it can do those in O(1) by keeping references to nodes. The downside is it’s a bit more complicated to implement and uses a little more memory. A BST gives you sorted order and decent search times, but it’s generally slower than a dictionary for lookups and more complex to maintain. So it really depends on what’s most important, speed, memory, or simplicity, and what kind of operations the playlist will see most.

If I were building this music app for real, I’d go with a dictionary plus linked list for the playlist. It strikes a good balance between performance and flexibility, especially since people usually want to reorder or remove songs often. The dictionary keeps lookups super fast, and the linked list makes moving songs around quick and easy without the slow array shifts. Sure, it’s a little more work to set up, but it keeps the code clean by separating fast access and order management. Plus, it scales well when playlists get big, which matters in the real world. This setup also handles features like Shuffle and Play Next smoothly, so overall it just feels like the right choice for a real, professional app.
