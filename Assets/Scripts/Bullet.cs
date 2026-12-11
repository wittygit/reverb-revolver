using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float bulletSpeed = 10f; 
    [SerializeField] private float bulletMaxTime = 1f;

    public Vector3 BulletDirection;
    private float bulletTimer = 0;

    void Update()
    {
        bulletTimer += Time.deltaTime;
        if (bulletTimer >= bulletMaxTime)
        {
            Destroy(gameObject);
        }

        // instead of this, maybe see if the bullet passes the distance between the player and enemy and then play near miss effect?

    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            Debug.Log("Hit");
            // play hit sound
            collision.gameObject.GetComponent<Enemy>().Die();
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "NearMiss")
        {
            GameManager.Instance.PlayOneShot(ref GameManager.Instance.gunNearMiss, GameManager.Instance.gunNearMissEvent, this.gameObject);
        }
    }

    private void FixedUpdate()
    {
        transform.Translate(BulletDirection.normalized * bulletSpeed * Time.fixedDeltaTime);
    }
}
