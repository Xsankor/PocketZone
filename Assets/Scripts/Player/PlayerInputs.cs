using UnityEngine;

public class PlayerInputs : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private float speed = 5;
    private Inputs inputs;
    private Vector2 moveDir;
    [SerializeField] private Collider2D edges;
    private Vector2 halfSizePlayer;

    private void OnEnable()
    {
        if (inputs == null)
        {
            inputs = new Inputs();
            inputs.Player.Movement.performed += val => moveDir = val.ReadValue<Vector2>();
            inputs.Player.Movement.canceled += _ => moveDir = Vector2.zero;
        }

        inputs.Enable();

        halfSizePlayer = GetComponent<Collider2D>().bounds.extents;
    }
    private void OnDisable()
    {
        inputs.Disable();
    }

    void FixedUpdate()
    {
        Vector2 move = new Vector2(moveDir.x, moveDir.y);
        move = rb.position + (move * speed * Time.deltaTime);

        rb.MovePosition(GetPosInEdges(move));
    }

    private Vector2 GetPosInEdges(Vector2 nextPos) 
    {
        Bounds bounds = edges.bounds;
        float minX = bounds.min.x + halfSizePlayer.x;
        float maxX = bounds.max.x - halfSizePlayer.x;

        float minY = bounds.min.y + halfSizePlayer.y;
        float maxY = bounds.max.y - halfSizePlayer.y;

        nextPos.y = Mathf.Clamp(nextPos.y, minY, maxY); 
        nextPos.x = Mathf.Clamp(nextPos.x, minX, maxX);

        return nextPos;
    }
}
