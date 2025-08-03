using UnityEngine;
using UnityEngine.SceneManagement;

public class slimeMovement : MonoBehaviour
{
    public float moveDistance = 2f;
    public float moveSpeed = 2f;
    private Vector3 startPos;
    private bool movingRight = true;

    [Header("UI")]
    public GameObject youLostTemplate;
    void Start()
    {
        startPos = transform.position;

        if (youLostTemplate != null)
            youLostTemplate.SetActive(false);
    }

    void Update()
    {
        float moveStep = moveSpeed * Time.deltaTime;

        if (movingRight)
            transform.Translate(Vector3.right * moveStep);
        else
            transform.Translate(Vector3.left * moveStep);

        if (Vector3.Distance(transform.position, startPos) >= moveDistance)
            movingRight = !movingRight;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Bee"))
        {
            Destroy(other.gameObject);

            if (youLostTemplate != null)
                youLostTemplate.SetActive(true);

            Invoke(nameof(RestartScene), 3f);
        }
    }

    void RestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
