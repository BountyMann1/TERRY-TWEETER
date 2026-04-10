using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class Bird : MonoBehaviour
{
    [Header("Slingshot Settings")]
    [SerializeField] float _launchForce = 500f;
    [SerializeField] float _maxDragDistance = 5f;

    Rigidbody2D _rigidBody2D;
    SpriteRenderer _spriteRenderer;
    Vector2 _startPosition;

    public bool IsDragging { get; private set; }

    void Awake()
    {
        _rigidBody2D = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        _startPosition = _rigidBody2D.position;
        _rigidBody2D.bodyType = RigidbodyType2D.Kinematic;
        _rigidBody2D.freezeRotation = true;
    }

    void OnMouseDown()
    {
        _spriteRenderer.color = Color.red;
        _rigidBody2D.bodyType = RigidbodyType2D.Kinematic;
        IsDragging = true;
    }

    void OnMouseUp()
    {
        Vector2 currentPosition = _rigidBody2D.position;
        Vector2 direction = _startPosition - currentPosition;
        direction.Normalize();

        _rigidBody2D.bodyType = RigidbodyType2D.Dynamic;
        _rigidBody2D.AddForce(direction * _launchForce);

        var audioSource = GetComponent<AudioSource>();
        audioSource.Play();


        _spriteRenderer.color = Color.white;
        IsDragging = false;
    }

    void OnMouseDrag()
    {
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 desiredPosition = mouseWorldPos;

        float distance = Vector2.Distance(desiredPosition, _startPosition);

        if (distance > _maxDragDistance)
        {
            Vector2 direction = desiredPosition - _startPosition;
            direction.Normalize();
            desiredPosition = _startPosition + direction * _maxDragDistance;
        }

        // Prevent dragging forward past the slingshot
        if (desiredPosition.x > _startPosition.x)
            desiredPosition.x = _startPosition.x;

        _rigidBody2D.position = desiredPosition;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        StartCoroutine(ResetAfterDelay());
    }

    IEnumerator ResetAfterDelay()
    {
        yield return new WaitForSeconds(3f);

        _rigidBody2D.position = _startPosition;
        _rigidBody2D.bodyType = RigidbodyType2D.Kinematic;
        _rigidBody2D.linearVelocity = Vector2.zero;
    }
}
