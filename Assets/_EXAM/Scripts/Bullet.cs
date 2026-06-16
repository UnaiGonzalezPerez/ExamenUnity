using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour
{
    [SerializeField] protected float fireImpulse;
    private int numBounces = 0;
    [field: SerializeField] public Rigidbody2D rb { get; private set; }
    public void Fire()
    {
        //hehe, broken
        rb.AddForce(this.transform.right * fireImpulse, ForceMode2D.Impulse);
    }

    private void Update()
    {
        if (numBounces >= 3)
            Destroy(this.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        numBounces++;
    }
}