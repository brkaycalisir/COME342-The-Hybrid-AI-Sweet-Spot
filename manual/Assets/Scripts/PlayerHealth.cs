using UnityEngine;

public class PlayerHealth : MonoBehaviour
{

    public int Health = 1;


    void Start()
    {

    }
    public void TakeDamage(int damage)
    {
        Health = 0;
        if(Health <=0)
        {
            Object.FindFirstObjectByType<GameManager>().TriggerGameOver();
            Destroy(gameObject);
        }
    }
}
            
    

   
