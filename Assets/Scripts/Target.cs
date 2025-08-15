using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Target : MonoBehaviour
{
    //Variables
    private Rigidbody rb;
    private float minSpeed = 12;
    private float maxSpeed = 16;
    private float maxTorque = 10;
    private float xRange = 4;
    private float ySpawnPos = -6;
    private GameManager gameManager;
    public int pointValue;
    public ParticleSystem explosionFX;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.AddForce(randomForce(), ForceMode.Impulse);
        rb.AddTorque(randomTorque(), randomTorque(), randomTorque(), ForceMode.Impulse);
        transform.position = randomSpawnPos();
        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    Vector3 randomForce() 
    {
        return Vector3.up * Random.Range(minSpeed, maxSpeed);
    }

    float randomTorque() 
    {
        return Random.Range(-maxTorque, maxTorque);
    }

    Vector3 randomSpawnPos() 
    {
        return new Vector3(Random.Range(-xRange, xRange), ySpawnPos);
    }

    private void OnMouseDown() 
    {
        if (gameManager.isGameActive) 
        {
            Destroy(gameObject);
            gameManager.updateScore(pointValue);
            Instantiate(explosionFX, transform.position, explosionFX.transform.rotation);
        }
    }

    private void OnTriggerEnter(Collider other) 
    {
        Destroy(gameObject);
        if (!gameObject.CompareTag("Bad")) { gameManager.gameOver(); }
    }
}
