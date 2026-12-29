using System;
using System.Collections.Immutable;
namespace Collections;

public class SortedDictionaryDemo
{
    public static void Main(string[] args)
    {
        var election = new Election();

        election.CastVote("Alice", 1);
        election.CastVote("Bob", 1);
        election.CastVote("Charlie", 1);
        election.CastVote("Hannah", 1);
        election.CastVote("Jack", 1);
        election.PrintVotingSummary();

        election.CastVote("Alice", 1);
        election.CastVote("Bob", 1);
        election.CastVote("Charlie", 1);
        election.CastVote("David", 1);
        election.CastVote("Eve", 1);
        election.CastVote("Eve", 2);
        election.CastVote("Hannah", 2);
        election.CastVote("Isaac", 1);
        election.CastVote("Jack", 1);
        election.PrintVotingSummary();

        election.CastVote("Alice", 2);
        election.CastVote("Alice", 2);
        election.CastVote("Bob", 1);
        election.CastVote("Bob", 2);
        election.CastVote("Bob", 3);
        election.CastVote("Charlie", 1);
        election.CastVote("David", 2);
        election.CastVote("Isaac", 2);
        election.CastVote("Jack", 3);
        election.PrintVotingSummary();

        election.CastVote("Alice", 3);
        election.CastVote("Alice", 4);
        election.CastVote("Alice", 4);
        election.CastVote("Bob", 2);
        election.CastVote("Bob", 3);
        election.CastVote("Eve", 1);
        election.CastVote("Eve", 2);
        election.CastVote("Eve", 2);
        election.CastVote("Eve", 3);
        election.CastVote("Frank", 1);
        election.CastVote("Jack", 4);
        election.PrintVotingSummary();

        election.CastVote("Frank", 1);
        election.CastVote("Frank", 2);
        election.CastVote("Frank", 3);
        election.PrintVotingSummary();

        election.CastVote("Grace", 1);
        election.CastVote("Grace", 2);
        election.CastVote("Hannah", 3);
        election.CastVote("Alice", 7);
        election.PrintVotingSummary();

    }
}

public class Election
{
    private Dictionary<string, HashSet<int>> votes;

    public Election()
    {
        votes = new Dictionary<string, HashSet<int>>();
    }


    public void CastVote (string candidate, int voteID)
    {
        if (!votes.ContainsKey(candidate))
        {
            votes.Add(candidate, new HashSet<int>());
        }
        votes[candidate].Add(voteID);
    }

    public void PrintVotingSummary()
    {
        var sortedVotes = new SortedDictionary<int, HashSet<string>>();

        foreach(var item in votes)
        {
            var totalVotes = item.Value.Count;

            if (!sortedVotes.ContainsKey(totalVotes))
            {
                sortedVotes.Add(totalVotes, new HashSet<string>());
            }

            sortedVotes[totalVotes].Add(item.Key);
        }

        foreach(var item in sortedVotes.Reverse())
        {
            Console.Write($"{item.Key}  = ");

            foreach (var names in sortedVotes[item.Key])
            {
                Console.Write($"[ {names} ] ");
            }
            Console.WriteLine();
        }
        Console.WriteLine();
    }
}