using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GoalUI : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public int Goal = 0;
    public TextMeshProUGUI KillText;
    public GameObject player;
    void Update()
    {
        
        int displayKill = Mathf.CeilToInt(Goal);
        KillText.text = "Kills: " + displayKill;
        
        
    }


    
    public void Kills()
    {

        Goal++;
        //Debug.Log(Goal);
        if (Goal >= 30)
        {
            SceneManager.LoadScene("Win");
            Debug.Log("you win");
        }

    }
}
