using UnityEngine;

public class DraggableObject : MonoBehaviour
{
    public float pickupRange = 3f;
    public Transform holdPosition;
    public float moveSpeed = 10f;

    private Camera playerCamera;
    private bool isHeld = false;
    private Transform player;
    private GameObject uiPrompt;

    void Start()
    {
        playerCamera = Camera.main;
        uiPrompt = GameObject.FindWithTag("UIPrompt");
        player = GameObject.FindWithTag("Player").transform;
    }

    void Update()
    {
        float distance = Vector3.Distance(player.position, transform.position);

        if (!isHeld && distance <= pickupRange)
        {
            uiPrompt.SetActive(true);
            uiPrompt.GetComponent<TMPro.TextMeshProUGUI>().text = "Press E to Pick Up";

            if (Input.GetKeyDown(KeyCode.E))
            {
                PickUp();
            }
        }
        else if (isHeld)
        {
            uiPrompt.GetComponent<TMPro.TextMeshProUGUI>().text = "Press E to Drop";
            MoveWithPlayer();

            if (Input.GetKeyDown(KeyCode.E))
            {
                Drop();
            }
        }
        else
        {
            uiPrompt.SetActive(false);
        }
    }

    void PickUp()
    {
        isHeld = true;
        GetComponent<Rigidbody>().isKinematic = true;
        transform.parent = holdPosition;
    }

    void Drop()
    {
        isHeld = false;
        GetComponent<Rigidbody>().isKinematic = false;
        transform.parent = null;
    }

    void MoveWithPlayer()
    {
        transform.position = Vector3.Lerp(transform.position, holdPosition.position, moveSpeed * Time.deltaTime);
    }
}
