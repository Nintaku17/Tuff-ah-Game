using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

public class Health : MonoBehaviour
{
    
    public int HP = 100;
    public TextMeshProUGUI HpText;
    public GameObject player;
    void Update()
    {
        
        int displayHp = Mathf.CeilToInt(HP);
        HpText.text = "Life: " + displayHp;
        
        
    }
    
    public void TakePlayerDamage(int DamageAmount)
    {
        
        HP -= DamageAmount;
        //Debug.Log(HP);
        if (HP <= 0)
        {
            player.SendMessageUpwards("Die");
            SceneManager.LoadScene("Lose");
            Debug.Log("you lose");
        }

    }
    
    
}