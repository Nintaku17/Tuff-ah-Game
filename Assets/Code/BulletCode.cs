using UnityEngine;

public class BulletCode : MonoBehaviour
{
    public Rigidbody RB;
    
    public float Speed = 30;
    public float Knockback = 10;
    

    void Start()
    {
        RB.linearVelocity = transform.forward * Speed;
    }

    private void OnCollisionEnter(Collision other)
    {
        Rigidbody rb = other.gameObject.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.AddForce(RB.linearVelocity.normalized * Knockback,ForceMode.Impulse);
        }
        Destroy(gameObject);
        
        other.gameObject.SendMessage("TakeDamage",5,SendMessageOptions.DontRequireReceiver);
        
    }

    
}
