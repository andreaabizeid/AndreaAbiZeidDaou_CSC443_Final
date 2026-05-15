using UnityEngine;

public class PowerupSpawner : MonoBehaviour
{
    [Header("Powerup")]
    [SerializeField] private GameObject powerupPrefab;

    [Header("Spawn Chance")]
    [SerializeField, Range(0f, 1f)]
    private float spawnChance = 0.15f;

    [Header("Position")]
    [SerializeField] private float laneOffset = 2f;
    [SerializeField] private float height = 1f;

    [Header("Obstacle Check")]
    [SerializeField] private Vector3 checkSize = new Vector3(1.5f, 2f, 1.5f);

    private Chunk chunk;

    void Awake()
    {
        chunk = GetComponent<Chunk>();
    }

    void OnEnable()
    {
        SpawnPowerup();
    }

    private void SpawnPowerup()
    {
        if (powerupPrefab == null || chunk == null)
            return;

        if (Random.value > spawnChance)
            return;

        int lane = Random.Range(-1, 2);

        float zPos = Random.Range(
            -chunk.Length * 0.35f,
             chunk.Length * 0.35f
        );

        Vector3 localPos = new Vector3(
            lane * laneOffset,
            height,
            zPos
        );

        Vector3 worldPos = transform.TransformPoint(localPos);

        Collider[] hits = Physics.OverlapBox(
            worldPos,
            checkSize * 0.5f,
            Quaternion.identity
        );

        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Obstacle"))
                return;
        }

        GameObject powerup = Instantiate(
            powerupPrefab,
            transform
        );

        powerup.transform.localPosition = localPos;
    }
}