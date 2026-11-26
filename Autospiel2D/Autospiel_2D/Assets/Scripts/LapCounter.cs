using UnityEngine;

public class LapCounter : MonoBehaviour
{
    public int lapCount = 0 ;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            lapCount++;
            Debug.Log("Lap: " + lapCount);
        }
    }
}