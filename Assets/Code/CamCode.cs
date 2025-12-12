using UnityEngine;

public class CamCode : MonoBehaviour
{
    public float Intensity = 1;
    public float ShakeTimer = 0;
    //public Vector3 StartPos;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void screenshake()
    {
        
        
        ShakeTimer = 0.2f;
        if (ShakeTimer > 0)
        {
            ShakeTimer -= Time.deltaTime;
            Vector3 shake = new Vector3(Random.Range(-Intensity, Intensity),
                Random.Range(-Intensity, Intensity));
            //transform.position = shake;
        }
        //else 
        //transform.position = StartPos;
        
    }
    
    
}
