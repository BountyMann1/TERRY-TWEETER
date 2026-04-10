using UnityEngine;

public class Crate : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.relativeVelocity.magnitude > 5f)
        {
            GetComponent<AudioSource>().Play();
        }
        else
        {
            Debug.Log("Collision was too slow to play a sound " + collision.relativeVelocity.magnitude);
        }
    }
}
