using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] float maxDragDistance = 4;
    [SerializeField] float destroyImpactMagnitude= 5;

    void OnCollisionEnter2D(Collision2D collision) 
    {
        if(collision.collider.GetComponent<Birds>())
            Destroy(gameObject);

        if (collision.relativeVelocity.magnitude > destroyImpactMagnitude)
            Destroy(gameObject);
   }
}
