using UnityEngine;

// Attach to a manager GameObject. Drag spawner GameObjects in Inspector.
// Activates enemy/supplement spawners at the right levels via OnLevelUp event.
public class EnemyProgressionManager : MonoBehaviour
{
    [Header("Enemy Spawners")]
    public GameObject virusSpawner;      // level 4
    public GameObject fungiSpawner;      // level 7

    [Header("Supplement Spawners")]
    public GameObject plateletSpawner;   // level 9 — floating platelets for platelet attack

    void Start()
    {
        if (virusSpawner)    virusSpawner.SetActive(false);
        if (fungiSpawner)    fungiSpawner.SetActive(false);
        if (plateletSpawner) plateletSpawner.SetActive(false);

        if (PlayerStats.Instance != null)
            PlayerStats.Instance.OnLevelUp += OnLevelUp;
    }

    void OnDestroy()
    {
        if (PlayerStats.Instance != null)
            PlayerStats.Instance.OnLevelUp -= OnLevelUp;
    }

    void OnLevelUp(int level)
    {
        if (level == 4 && virusSpawner != null)
        {
            virusSpawner.SetActive(true);
            Debug.Log("[ImmUNITY] Virus spawner activated at Level 4.");
            CombatLog.Instance?.Log("⚠ Viral infection detected!");
        }
        if (level == 7 && fungiSpawner != null)
        {
            fungiSpawner.SetActive(true);
            Debug.Log("[ImmUNITY] Fungi spawner activated at Level 7.");
            CombatLog.Instance?.Log("⚠ Fungal spores detected!");
        }
        if (level == 9 && plateletSpawner != null)
        {
            plateletSpawner.SetActive(true);
            Debug.Log("[ImmUNITY] Platelet spawner activated at Level 9.");
            CombatLog.Instance?.Log("Platelets entering bloodstream!");
        }
    }
}