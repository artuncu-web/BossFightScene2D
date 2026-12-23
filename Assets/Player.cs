using TMPro;
using TMPro.EditorUtilities;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public Animator animator;
    public int playerHealth = 50;
    public Rigidbody2D physhic;
    public float speed = 5f;
    private bool onGround = true;
    public float jumpForce = 7f;
    public bool isAlive = true;
    public Boss boss;
    public UIManager uiManager;
    public float attackRange = 2.5f;
    void Start()
    {
        uiManager.playerHPBar.maxValue = playerHealth;
        uiManager.playerHPBar.value = playerHealth;

        uiManager.enemyHPBar.maxValue = boss.bossHealth;
        uiManager.enemyHPBar.value = boss.bossHealth;
    }

    void Attack()
    {
        if (boss.bossHealth > 0)
        {
            animator.SetTrigger("Attack");

            float distance = Vector2.Distance(transform.position, boss.transform.position);
            if (distance <= attackRange)
            {
                boss.bossHealth -= 20;
                uiManager.enemyHPBar.value = boss.bossHealth;
                boss.PlayHitEffect();

                if (boss.bossHealth <= 0)
                {
                    boss.bossHealth = 0;
                    boss.animator.SetBool("IsDead", true);
                    boss.CancelInvoke(); 
                    uiManager.enemyHPBar.value = 0;

                    isAlive = false;
                    animator.SetBool("Run", false);
                    GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
                    

                    Invoke(nameof(ShowWinScreen), 2f);
                }
                else
                {
                    boss.animator.SetTrigger("Hurt");
                }
            }
        }
    }
    void ShowWinScreen()
    {
       
        uiManager.endGamePanel.SetActive(true);
        uiManager.resultText.text = "You Win!";
    }


    void Jump()
    {
        onGround = false;
        physhic.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        animator.SetBool("IsGrounded", false);
    }
    void RunLeft()
    {
        animator.SetBool("Run", true);
        transform.Translate(Vector2.left * speed * Time.deltaTime);
    }    
    void RunRight()
    {
        animator.SetBool("Run", true);
        transform.Translate(Vector2.right * speed * Time.deltaTime);
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            onGround = true;
            animator.SetBool("IsGrounded", true);
        }
    }
    void Update()
    {
        if (isAlive == true)
        {
            if (Keyboard.current.qKey.wasPressedThisFrame)
                Attack();
            if (Keyboard.current.wKey.wasPressedThisFrame && onGround == true)
                Jump();
            if (Keyboard.current.aKey.isPressed)
            {
                GetComponent<SpriteRenderer>().flipX = true;
                RunLeft();
            }
            else if (Keyboard.current.dKey.isPressed)
            {
                GetComponent<SpriteRenderer>().flipX = false;
                RunRight();
            }
            else animator.SetBool("Run", false);
        }
       
    }
    public void TakeDamage(int damage)
    {
        if (!isAlive || boss.bossHealth <= 0) return;

        playerHealth -= damage;

        if (playerHealth <= 0)
        {
            playerHealth = 0;
            uiManager.playerHPBar.value = 0;
            isAlive = false;
            animator.SetBool("IsDead", true);
            Invoke(nameof(ShowLoseScreen), 1.5f);
        }
        else
        {
            uiManager.playerHPBar.value = playerHealth;
            animator.SetTrigger("Hurt");
        }
    }

    void ShowLoseScreen()
    {
        uiManager.endGamePanel.SetActive(true);
        uiManager.resultText.text = "You Lose!";
    }
    
}

