using UnityEngine;
using UnityEngine.SceneManagement;

public class Play : MonoBehaviour
{
    public AudioClip Track;
    public AudioSource AS;


    void Start()
    {
        //AS= GetComponent<AudioSource>();
        AS.clip = Track;
        AS.loop = true;
        AS.Play();

    }

    void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.R))
        { 
            SceneManager.LoadScene("Main");
           
        }
        
    }
}