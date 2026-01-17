using System;

/// <summary>
/// This queue is circular. When people are added via AddPerson, they are added to the 
/// back of the queue (FIFO). When GetNextPerson is called, the next person
/// in the queue is returned and then placed back into the queue if they still have turns.
/// A turns value of 0 or less means infinite turns. If a person runs out of turns, 
/// they are not added back. If the queue is empty, an exception is thrown.
/// </summary>
public class TakingTurnsQueue
{
    private readonly PersonQueue _people = new();

    public int Length => _people.Length;

    /// <summary>
    /// Add new people to the queue with a name and number of turns
    /// </summary>
    public void AddPerson(string name, int turns)
    {
        var person = new Person(name, turns);
        _people.Enqueue(person);
    }

    /// <summary>
    /// Get the next person in the queue and return them.
    /// Re‑enqueue if they still have turns left or infinite turns.
    /// </summary>
    public Person GetNextPerson()
    {
        if (_people.IsEmpty())
        {
            throw new InvalidOperationException("No one in the queue.");
        }

        Person person = _people.Dequeue();

        // Infinite turns: always re‑enqueue
        if (person.Turns <= 0)
        {
            _people.Enqueue(person);
        }
        // Finite turns: decrement and re‑enqueue if still > 0
        else if (person.Turns > 1)
        {
            person.Turns -= 1;
            _people.Enqueue(person);
        }
        // If turns == 1, they are returned once and not re‑enqueued

        return person;
    }

    public override string ToString()
    {
        return _people.ToString();
    }
}
