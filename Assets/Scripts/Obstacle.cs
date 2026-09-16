using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{

    public float minSize = 0.5f ;
    public float maxSize = 2f;

    public float minSpeed = 50f;
    public float maxSpeed = 150f;


    public float maxSpinSpeed = 10f;


    Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        float randomSize = Random.Range(minSize, maxSize);
        transform.localScale = new Vector3 (randomSize, randomSize, 1);

        rb = GetComponent<Rigidbody2D>();



        float randomSpeed = Random.Range(minSpeed, maxSpeed)/ randomSize;
        Vector2 randomDirection = Random.insideUnitCircle;

        float randomTorque = Random.Range(-maxSpinSpeed, maxSpinSpeed);
        rb.AddForce(randomDirection * randomSpeed);
        rb.AddTorque(randomTorque);


    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
