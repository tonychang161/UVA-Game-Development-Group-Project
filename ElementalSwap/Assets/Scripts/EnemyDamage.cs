using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    [SerializeField] protected float damage;
    [SerializeField] private AudioClip damageSound;

    protected void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player"){}
            //SoundManager.instance.PlaySound(damageSound);
            //collision.GetComponent<Health>().TakeDamage(damage);
    }
}