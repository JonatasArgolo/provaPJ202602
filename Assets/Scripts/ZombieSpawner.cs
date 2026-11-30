using UnityEngine;


public class ZombieSpawner : MonoBehaviour
{
    public ZombieController[] prefabs;       
    public int count = 3;
    public float radius = 2f;
    public float activationDistance = 12f;   
    public bool isFinalHorde;
    public Transform container;              
    public LayerMask blockingLayers = ~0;

    public bool HasSpawned { get; private set; }

    private Transform player;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;

        if (container == null)
        {
            GameObject z = GameObject.Find("Zombies");
            if (z != null) container = z.transform;
        }
    }

    void Update()
    {
        if (HasSpawned || player == null) return;
        if (Vector2.Distance(player.position, transform.position) <= activationDistance) Spawn();
    }

    public void Spawn()
    {
        if (HasSpawned || prefabs == null || prefabs.Length == 0) return;
        HasSpawned = true;

        for (int i = 0; i < count; i++)
        {
            ZombieController prefab = prefabs[Random.Range(0, prefabs.Length)];
            ZombieController z = Instantiate(prefab, FindFreePosition(), Quaternion.identity, container);
            z.isHorde = isFinalHorde;
        }
    }

    Vector2 FindFreePosition()
    {
        for (int t = 0; t < 10; t++)
        {
            Vector2 c = (Vector2)transform.position + Random.insideUnitCircle * radius;
            if (Physics2D.OverlapCircle(c, 0.4f, blockingLayers) == null) return c;
        }
        return transform.position;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = isFinalHorde ? Color.red : Color.yellow;
        Gizmos.DrawWireSphere(transform.position, radius);
        Gizmos.color = new Color(1f, 1f, 1f, 0.3f);
        Gizmos.DrawWireSphere(transform.position, activationDistance);
    }
}