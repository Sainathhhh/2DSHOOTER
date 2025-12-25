using UnityEngine;

public class AimJoystickController : MonoBehaviour
{
    [Header("Aiming Joystick")]
    [SerializeField] private VariableJoystick aimJoystick; // Right joystick for aiming

    [Header("Aiming Settings")]
    [SerializeField] private float aimRadius = 100f;
    [SerializeField] private Transform aimCursor; // Visual cursor in world space

    [Header("Visuals")]
    [SerializeField] private SpriteRenderer cursorSprite;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color enemyTargetColor = Color.red;

    private Vector2 aimDirection = Vector2.right; // Default aim direction
    private bool isAiming = false;

    void Start()
    {
        if (aimCursor == null)
        {
            // Create a simple aim cursor if not assigned
            GameObject cursorObj = new GameObject("AimCursor");
            aimCursor = cursorObj.transform;
            cursorSprite = cursorObj.AddComponent<SpriteRenderer>();
            cursorSprite.sprite = Sprite.Create(Texture2D.whiteTexture,
                new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f));
            cursorSprite.color = normalColor;
            cursorObj.transform.localScale = new Vector3(0.3f, 0.3f, 1f);
        }
    }

    void Update()
    {
        UpdateAiming();
        UpdateCursorPosition();
        CheckEnemyTargeting();
    }

    private void UpdateAiming()
    {
        // Get input from right joystick (aiming)
        Vector2 aimInput = new Vector2(aimJoystick.Horizontal, aimJoystick.Vertical);

        if (aimInput.magnitude > 0.1f)
        {
            isAiming = true;
            aimDirection = aimInput.normalized;

            // Visual feedback for joystick direction
            Debug.DrawRay(transform.position, aimDirection * 2f, Color.green);
        }
        else
        {
            isAiming = false;
        }
    }

    private void UpdateCursorPosition()
    {
        if (aimCursor != null)
        {
            // Position cursor at player position + aim direction
            Vector2 cursorPos = (Vector2)transform.position + aimDirection * 1.5f;
            aimCursor.position = cursorPos;

            // Show/hide cursor based on aiming
            cursorSprite.enabled = isAiming;
        }
    }

    private void CheckEnemyTargeting()
    {
        if (!isAiming || cursorSprite == null) return;

        // Cast a ray in aim direction to check for enemies
        RaycastHit2D hit = Physics2D.Raycast(
            transform.position,
            aimDirection,
            3f // Max detection range
        );

        if (hit.collider != null && hit.collider.CompareTag("Enemy"))
        {
            cursorSprite.color = enemyTargetColor;
        }
        else
        {
            cursorSprite.color = normalColor;
        }
    }

    // Public getters
    public Vector2 GetAimDirection()
    {
        return aimDirection;
    }

    public Vector2 GetAimWorldPosition()
    {
        return (Vector2)transform.position + aimDirection * 2f;
    }

    public bool IsAiming()
    {
        return isAiming;
    }

    public bool IsTargetingEnemy()
    {
        return cursorSprite != null && cursorSprite.color == enemyTargetColor;
    }
}