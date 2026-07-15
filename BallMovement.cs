using System.Diagnostics;
using UnityEngine;

public class BallMovement : MonoBehaviour
{
    private int i;
    public int healthPoints;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        Debug.Log("Hello World!");
        // i = 0;
        healthPoints = 120;
        PowerUp();
    }

    // Update is called once per frame
    private void Update()
    {
        // Debug.Log("Update!, " + i.ToString());
        // i++;
    }

    private void OnCollisionEnter(Collision other)
    {
        Debug.Log("I hit " + other.gameObject.name);
        Debug.Log("I am " + gameObject.name);
        if (other.gameObject.CompareTag("Ground"))
        {
            healthPoints = healthPoints - 10;
            if (healthPoints <= 0)
            {
                Dead();
            }
            Debug.Log(healthPoints);
        }
    }

    public void PowerUp()
    {
        healthPoints = healthPoints + 10;
    }

    public void Dead()
    {
        Debug.Log("I'm dead.");
    }
}
