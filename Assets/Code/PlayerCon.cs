using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

public class PlayerCon : MonoBehaviour
{
    public enum PlayerState
    {
        Idle = 0,
        Walking = 1,
        Jumping = 2,
        Dead = 3
    }
    public GameObject Cameracontral;
    
    public Camera Cam;
    public Rigidbody RB;
    public BulletCode BulletPrefab;
    public bool daeth = false;
    public float Delay = 2;
    public float MouseSen = 3;
    public float Walkspeed = 12;
    public float Jumppower = 5;
    public PlayerState state = PlayerState.Idle;
    public List<GameObject> Floors;
    public AudioSource AS;
    public float Iframes = 2;
    //public AudioClip FAK;
    public AudioClip Track;
    public GameObject Health;

    
    
    void Start()
    {
        //AS= GetComponent<AudioSource>();
        AS.clip = Track;
        AS.loop = true;   
        AS.Play();
        
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
       // StartPos = transform.position;
        
        
    }

    
    void Update()
    {
       
        Iframes -= Time.deltaTime;
        
        if (Input.GetKeyDown(KeyCode.R))
        { 
            Invoke("Reset", Delay);
            Reset();
           
        }
       
        
        
        
        if (daeth)  return;
        
        Movement();
        
        
        
        SetState(state);
       
        
    }



    public void Movement()
    {

        if (Walkspeed > 0)
        {
            Vector3 move = Vector3.zero;

            if (Input.GetKey(KeyCode.W))
            {
                move += transform.forward;
                state = PlayerState.Walking;
            }

            if (Input.GetKey(KeyCode.S))
            {
                move -= transform.forward;
                state = PlayerState.Walking;
            }

            if (Input.GetKey(KeyCode.A))
            {
                move -= transform.right;
                state = PlayerState.Walking;
            }

            if (Input.GetKey(KeyCode.D))
            {
                move += transform.right;
                state = PlayerState.Walking;
            }
                

            move = move.normalized * Walkspeed;


            if (Jumppower > 0 && Input.GetKeyDown(KeyCode.Space) && OnGround()){
                move.y = Jumppower;
            state = PlayerState.Jumping;
            }
            else
            {
                move.y = RB.linearVelocity.y;
                state = PlayerState.Idle;
            }

            RB.linearVelocity = move;
            
            if (Input.GetMouseButtonDown(0))
            {
                Instantiate(BulletPrefab, Cam.transform.position + Cam.transform.forward,
                    Cam.transform.rotation);
            }
            float yRot = -Input.GetAxis("Mouse Y") * MouseSen;
            Cam.transform.Rotate(yRot,0,0);
        
            float xRot = Input.GetAxis("Mouse X") * MouseSen;
            transform.Rotate(0,xRot,0);
            
            
            
            
        }
        
        
        
    }
    
    
    
    public void SetState(PlayerState PlayerSet)
    {
        state = PlayerSet;

        if (PlayerSet == PlayerState.Idle)
        {
            //SR.color = Color.blue;
        }

        if (PlayerSet == PlayerState.Walking)
        {
            //SR.color = Color.green;
        }

        if (PlayerSet == PlayerState.Jumping)
        {
            //SR.color = Color.magenta;
        }

        if (PlayerSet == PlayerState.Dead)
        {
            //SR.color = Color.black;
            
        }
        
        
        
    }
    
    
    
    
    public void NoMovement()
    {
        daeth = true; 
        RB.linearVelocity = Vector3.zero; 
        state = PlayerState.Dead;
    }
    
    
    
    
    
    
    

    public bool OnGround()
    {
        return Floors.Count > 0;
    }

    private void OnCollisionEnter(Collision other)
    {
    
        if (!Floors.Contains(other.gameObject))
            Floors.Add(other.gameObject);

        if (other.gameObject.tag == "Evil")
        {
            
            Debug.Log("Evil dam");
            
            
            if (Iframes < 0f){
                Health.SendMessage("TakePlayerDamage",25);
                Iframes = 2;
                //screenshake();
                //Cameracontral.SendMessage("screenshake");
            }
            
            
            
        }
        
    }

    private void OnCollisionExit(Collision other)
    {
        Floors.Remove(other.gameObject);
    }
    
    void Reset()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }

    public void Die()
    {
        NoMovement();
        Invoke("Reset", Delay);
        
    }

    
    
}
