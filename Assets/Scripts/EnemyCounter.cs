using UnityEngine;

/// <summary>
/// Tracks the cumulative total of enemies spawned and logs to console
/// every time the count crosses a multiple of 50.
/// Hooks into EnemySpawner's Instantiate calls via a static counter,
/// incremented externally by EnemySpawner.
/// </summary>
public static class EnemyCounter
{
    public static int TotalSpawned { get; private set; }
    private static int lastLoggedMilestone;

    public static void RegisterSpawn()
    {
        TotalSpawned++;
        int milestone = (TotalSpawned / 50) * 50;
        if (milestone > lastLoggedMilestone && milestone > 0)
        {
            lastLoggedMilestone = milestone;
            Debug.Log($"[EnemyCounter] Total enemies spawned: {TotalSpawned}");
        }
    }

    public static void Reset()
    {
        TotalSpawned = 0;
        lastLoggedMilestone = 0;
    }
}
