using UnityEngine;
using UnityEngine.InputSystem;

public class Target : MonoBehaviour
{
    [SerializeField] float minSpeed = 12;
    [SerializeField] float maxSpeed = 16;
    [SerializeField] float maxTorque = 10;
    [SerializeField] float xRange = 4;
    [SerializeField] float spawnPosY = -6;

    [SerializeField] int pointValue = 5;
    [SerializeField] ParticleSystem explosionParticle;

    private Rigidbody targetRb;
    private GameManager gameManager;

    private void Awake()
    {
        targetRb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        InitValues();

        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    private void Update()
    {
        if (gameManager == null || !gameManager.IsGameActive) return;
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Debug.Log("Left mouse is pressed");

            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.transform == transform)
                {
                    if (gameManager != null) gameManager.AddScore(pointValue);
                    PlayExplosionParticle();
                    Destroy(gameObject);
                }
            }
        }
    }

    private void InitValues()
    {
        if (targetRb == null) return;
        targetRb.AddForce(RandomForce(), ForceMode.Impulse);
        targetRb.AddTorque(RandomTorque(), RandomTorque(), RandomTorque(), ForceMode.Impulse);
        transform.position = RandomSpawnPos();
    }

    private Vector3 RandomForce()
    {
        return Vector3.up * Random.Range(minSpeed, maxSpeed);
    }
    
    private float RandomTorque()
    {
        return Random.Range(-maxTorque, maxTorque);
    }

    private Vector3 RandomSpawnPos()
    {
        return new(Random.Range(-xRange, xRange), spawnPosY);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("DestroyZone"))
        {
            if (gameManager != null && !CompareTag("Bad")) gameManager.OnGameOver();
            Destroy(gameObject);
        }
    }

    private void PlayExplosionParticle()
    {
        if (explosionParticle == null) return;

        Instantiate(explosionParticle, transform.position, explosionParticle.transform.rotation);
    }
}
