using UnityEngine;

public class BossProjectile : MonoBehaviour
{
    public bool hitSomething = false;
    public float speed = 5f;
    public int damage = 10;

    void Update()
    {
        if (hitSomething == false)
        {
            transform.Translate(Vector3.left * speed * Time.deltaTime);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hitSomething == true) return;

        if (collision.CompareTag("Player"))
        {
            hitSomething = true;

            Player player = collision.GetComponent<Player>();
            if (player != null)
            {
                player.TakeDamage(damage);
            }

            Explode();
        }
        else if (collision.CompareTag("Wall"))
        {
            hitSomething = true;
            Explode();
        }
    }

    void Explode()
    {
        if (transform.childCount >= 2)
        {
            transform.GetChild(0).gameObject.SetActive(false);
            transform.GetChild(1).gameObject.SetActive(true);
        }

        Invoke(nameof(DestroyProjectile), 1f);
    }

    void DestroyProjectile()
    {
        Destroy(gameObject);
    }
}