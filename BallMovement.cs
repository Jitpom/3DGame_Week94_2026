using UnityEngine;

public class BallMovement : MonoBehaviour
{
    private int i;
    private int healthPoints;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        Debug.Log("Hello World!");
        i = 0;
        healthPoints = 120;
        PowerUp();
    }

    // Update is called once per frame
    private void Update()
    {
        Debug.Log("Update!, " + i.ToString());
        i++;
    }

    public void PowerUp()
    {
        healthPoints = healthPoints + 10;
    }
}
