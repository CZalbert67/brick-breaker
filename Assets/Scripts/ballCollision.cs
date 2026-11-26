using UnityEngine;

public class ballCollision : MonoBehaviour
{
    private GameManager gameManager;
    private Rigidbody2D rb;
    private bool lostTriggered = false;

    private void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        // Respaldo por si la pelota sale de pantalla por debajo de la paleta
        if (!lostTriggered && transform.position.y < -5.35f)
        {
            lostTriggered = true;
            if (gameManager != null)
            {
                gameManager.TriggerGameOver();
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collis)
    {
        if (collis.gameObject.CompareTag("Block"))
        {
            // Prevent double-counting if two contacts trigger on the same frame
            collis.gameObject.tag = "Untagged";

            SpawnBrickDebris(collis.gameObject);
            BrickAudio.Instance?.PlayBrickHit();

            Destroy(collis.gameObject);

            if (gameManager != null)
            {
                gameManager.OnBlockBroken();
            }
        }
        else if (collis.gameObject.GetComponent<playerMovemont>() != null)
        {
            BrickAudio.Instance?.PlayPaddleHit();

            // Classic Breakout paddle angle control
            if (rb != null)
            {
                float speed = rb.linearVelocity.magnitude;
                if (speed > 0.5f)
                {
                    float hitFactor = (transform.position.x - collis.transform.position.x) / 1.0f;
                    hitFactor = Mathf.Clamp(hitFactor, -0.85f, 0.85f);
                    Vector2 dir = new Vector2(hitFactor, 1f).normalized;
                    rb.linearVelocity = dir * speed;
                }
            }
        }
        else
        {
            BrickAudio.Instance?.PlayWallHit();
        }
    }

    private void SpawnBrickDebris(GameObject block)
    {
        var sr = block.GetComponent<SpriteRenderer>();
        if (sr == null || sr.sprite == null) return;

        for (int i = 0; i < 5; i++)
        {
            var shard = new GameObject("BrickShard");
            shard.transform.position = block.transform.position + (Vector3)(Random.insideUnitCircle * 0.2f);
            shard.transform.localScale = new Vector3(0.24f, 0.24f, 1f);

            var shardSr = shard.AddComponent<SpriteRenderer>();
            shardSr.sprite = sr.sprite;
            shardSr.color = sr.color;
            shardSr.sortingOrder = 5;

            var shardRb = shard.AddComponent<Rigidbody2D>();
            shardRb.gravityScale = 1.6f;
            shardRb.linearVelocity = new Vector2(Random.Range(-3.2f, 3.2f), Random.Range(1.0f, 4.2f));
            shardRb.angularVelocity = Random.Range(-360f, 360f);

            Destroy(shard, 0.7f);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (lostTriggered) return;
        lostTriggered = true;

        if (gameManager != null)
        {
            gameManager.TriggerGameOver();
        }
    }
}
