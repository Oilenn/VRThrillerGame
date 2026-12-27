using UnityEngine;

public class SelfMoveWall : MonoBehaviour
{
    [SerializeField] private float targetHeightOffset = 6f; // Конечная высота подъёма
    [SerializeField, Min(0.01f)] private float speed = 2f; // Скорость подъёма стены

    private Vector3 targetPosition;
    private bool isMoving;
    private AudioSource audioSource;

    public bool IsOpen { get; private set; }

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        targetPosition = transform.position + Vector3.up * targetHeightOffset;
    }

    public void StartMove()
    {
        if (isMoving || IsOpen)
            return;

        isMoving = true;
        if (audioSource != null)
            audioSource.Play();
    }

    private void Update()
    {
        if (!isMoving)
            return;

        Vector3 position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
        transform.position = position;

        if (position.Equals(targetPosition))
        {
            isMoving = false;
            IsOpen = true;
        }
    }
}