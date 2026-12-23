using TMPro;
using UnityEngine;

public class Boss : MonoBehaviour
{
    public Animator animator;
    public int bossHealth = 100;
    public TextMeshProUGUI bossHealthText;

    public Player player;
    public GameObject bossProjectile;
    public Transform firePoint;
    public float fireDelay = 0.4f;
    public GameObject hitEffectPrefab;
    void ThrowProjectile()
    {
        if (bossHealth <= 0 || player == null || player.isAlive == false) return;

        Vector3 spawnPos = firePoint != null
            ? firePoint.position
            : transform.position + new Vector3(-1f, 0f, 0f);

        Instantiate(bossProjectile, spawnPos, Quaternion.identity);
    }

    void Start()
    {
        Invoke(nameof(Attack), Random.Range(1.5f, 3f));
    }

    void Attack()
    {
        if (bossHealth <= 0 || player == null || player.isAlive == false) return;

        animator.SetTrigger("Cast");
        Invoke(nameof(ThrowProjectile), fireDelay);

        float nextShotDelay = Random.Range(1.5f, 3.5f);
        Invoke(nameof(Attack), nextShotDelay);
    }



    public void HideBoss()
    {
        GetComponent<SpriteRenderer>().enabled = false;
    }
    public void PlayHitEffect()
    {
        if (hitEffectPrefab != null)
        {
            Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);
        }
    }
}




