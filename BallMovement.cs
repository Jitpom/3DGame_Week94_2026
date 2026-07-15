using UnityEngine;

public class BallMovement : MonoBehaviour
{
    private int i;
    public int healthPoints;
    public GameObject prefab;

    private Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        SpawnBob();
        Debug.Log("Hello World!");
        // i = 0;
        healthPoints = 120;
        PowerUp();

        //Get the rigidbody component attached to this game object and store the reference to "rb".
        rb = GetComponent<Rigidbody>(); 
    }

    public void SpawnBob()
    {
        int n = 5;
        for (int i = 0; i<n; i++)
        {
            GameObject newBob = Instantiate(prefab, new Vector3(i*5, 0, 0), Quaternion.identity);     
            newBob.name = "JaneDoe" + i.ToString();     

            Destroy(newBob, 2f*i); // Destroy the newBob object after 5 seconds
        }
    }

    private void FixedUpdate() 
    {
        if (Input.GetKey(KeyCode.Space))
        {
            rb.AddForce(Vector3.forward * 10f, ForceMode.Impulse);
        }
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
        else if (other.gameObject.CompareTag("Balls"))
        {
            Debug.Log("I hit another ball.");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Wall"))
        {
            other.gameObject.SetActive(false);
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
