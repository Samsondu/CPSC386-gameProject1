using UnityEngine;

public class Bullet : MonoBehaviour
{
    private Camera _camera;

    private void Awake()
    {
        _camera = Camera.main;
    }

    private void Update()
    {
        DestroyWhenOffScreen();
    }

    private void OnTriggerEnter2D(Collider2D collison)
    {
        if (collison.GetComponent<EnemyMovement>())
        {
            Destroy(collison.gameObject);
            Destroy(gameObject);
        }
    }

    private void DestroyWhenOffScreen()
    {
        Vector2 screenPos = _camera.WorldToScreenPoint(transform.position);

        if (screenPos.x < 0 || screenPos.x > _camera.pixelWidth ||
            screenPos.y < 0 || screenPos.y > _camera.pixelHeight)
        {
            Destroy(gameObject);
        }
    }
}
