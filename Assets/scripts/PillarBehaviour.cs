using UnityEngine;

public class PillarBehaviour : MonoBehaviour
{
    public float moveSpeed = 4f; // vitesse de déplacement vers la gauche

    void Update()
    {
        transform.Translate(Vector2.left * moveSpeed * Time.deltaTime);

        if (transform.position.x < -10f)
        {
            Destroy(gameObject);
        }
    }
}
