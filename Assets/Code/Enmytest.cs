using UnityEngine;

public class Enmytest : MonoBehaviour
{
    
    public GameObject player;
    public int Health = 10;
    public MeshRenderer MR;
    public Rigidbody RB;
    public float speed = 10;
    public GameObject GoalUI;
    public Material MatA;
    public Material MatB;
    public Modes Mode = Modes.Roam;
    public float chaseRange = 50;
    public float roamChangeDirTime = 2;
    private float roamTimer;
    private int roamDirection = 1;
    public Transform playerLocation;

    public enum Modes
    {
        Roam = 0,
        Chase = 1,
    }

    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MR = GetComponent<MeshRenderer>();
        
        Mode = Modes.Roam;
        roamTimer = roamChangeDirTime;
        SetMode(Modes.Roam);
    }

    // Update is called once per frame
    void Update()
    {
      
        
        if (playerLocation == null) return;

        float distanceToPlayer = Vector3.Distance(transform.position, playerLocation.position);

        if (distanceToPlayer <= chaseRange)
            SetMode(Modes.Chase);
        else
            SetMode(Modes.Roam);

        if (Mode == Modes.Roam)
        {
            Roam();
        }
        else if (Mode == Modes.Chase)
        {
            Chase();
        }


        
        
        
        
    }

    public void TakeDamage(int DamageAmount)
    {
        
        Health -= DamageAmount;
        if (Health <= 0)
        {
            
            Destroy(gameObject);
            GoalUI.SendMessage("Kills");
            
            
            
        }

    }

    
    void Roam()
    {
        roamTimer -= Time.deltaTime;
        if (roamTimer <= 0f)
        {
            roamDirection = Random.Range(0, 2) == 0 ? -1 : 1;
            roamTimer = roamChangeDirTime;
            
        }

        RB.linearVelocity = new Vector3(roamDirection * speed * 0.5f, RB.linearVelocity.y,roamDirection * speed * 0.5f);
    }

    void Chase()
    {
        Vector3 direction = (playerLocation.position - transform.position).normalized;
        RB.linearVelocity = new Vector3(direction.x * speed, RB.linearVelocity.y,direction.z * speed);
    }

    public void SetMode(Modes Act)
    {
        Mode = Act;

        if (Mode == Modes.Roam)
        {
            MR.material = MatA;
        }

        if (Mode == Modes.Chase)
        {
            MR.material = MatB;
            
        }




    }
    
    


}
