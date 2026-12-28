using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Junior Programmer — Unit 8: POLYMORPHISM in action.
///
/// One List&lt;Character&gt; holds the player AND enemies. Calling Describe() /
/// Attack() on each element dispatches to the override — the caller never
/// checks types. Press T to have everyone attack the next living target,
/// L to log the whole roster. This is the demo for the Unit 8 submission
/// "Programming theory in action".
/// </summary>
public class PolymorphismDemo : MonoBehaviour
{
    private readonly List<Character> roster = new List<Character>();

    private void Start()
    {
        roster.AddRange(FindObjectsByType<PlayerCharacter>(FindObjectsSortMode.None));
        roster.AddRange(FindObjectsByType<EnemyCharacter>(FindObjectsSortMode.None));
        Debug.Log($"[PolymorphismDemo] Roster built: {roster.Count} characters. Press L to list, T to battle.");
        LogRoster();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.L)) LogRoster();
        if (Input.GetKeyDown(KeyCode.T)) BattleRound();
    }

    private void LogRoster()
    {
        Debug.Log("--- Roster (polymorphic Describe) ---");
        foreach (var c in roster)
            Debug.Log(c.Describe()); // PlayerCharacter.Describe or EnemyCharacter.Describe — compiler doesn't care
    }

    private void BattleRound()
    {
        Debug.Log("--- Battle round (polymorphic Attack) ---");
        for (int i = 0; i < roster.Count; i++)
        {
            var attacker = roster[i];
            if (!attacker.IsAlive) continue;
            var target = FindTarget(attacker);
            if (target != null) attacker.Attack(target); // virtual dispatch
        }
        LogRoster();
    }

    private Character FindTarget(Character self)
    {
        foreach (var c in roster)
            if (c != self && c.IsAlive) return c;
        return null;
    }
}
