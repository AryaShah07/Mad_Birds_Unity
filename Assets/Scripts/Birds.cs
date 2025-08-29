using UnityEngine;

public class Birds : MonoBehaviour
{

    [SerializeField] float launchPower = 150;
    Vector3 startingPosition;

    void Start() {
        startingPosition = transform.position;
    }

    void OnMouseUp() {
        Vector3 directionAndMagnitude = startingPosition - transform.position;
        GetComponent<Rigidbody2D>().AddForce(directionAndMagnitude * launchPower);
        GetComponent<Rigidbody2D>().gravityScale = 1;
    }
    private void OnMouseDrag() {
        Vector3 destination = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        destination.z = 0;
        transform.position = destination;

    }
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Q)){
            GetComponent<Rigidbody2D>().gravityScale = 1;
            
        }
    }
}
