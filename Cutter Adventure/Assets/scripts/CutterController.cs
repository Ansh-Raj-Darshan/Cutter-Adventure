using System.Collections;
using UnityEngine;

public class CutterController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform aim, cutter;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Camera_Effects camera_Effects;

    [Header("cutter Settings")]
    [SerializeField] private float cutterSpeed = 5f;
    [SerializeField , Range(0.05f , 0.5f)] private float minimumHorizontalPercentage = 0.25f;
    [SerializeField] private float catchDelay = 0.12f;
    [SerializeField] private float slowMotionScale = 0.1f;

    [Header("Ground Safety")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundPadding = 0.03f;
    
    private Rigidbody2D cutterRb;
    private Collider2D cutterCollider;
    private Transform originalParent;
    private Vector3 originalPosition , originalScale , aimPosition;
    private Quaternion originalRotation , aimrotation;

    private Vector2 cutteroffset , aimDirection = Vector2.right;
    private float normalTimeScale , originalFixedDeltaTime;
    private Coroutine Catchroutine;
    private bool aiming , initialized;
    private bool facingright = true;

    public bool IsHeld = true;
    public bool CanBeCaught = true;

    void Awake  ()
    {
        if (!aim || !cutter || !(cutterRb = cutter.GetComponent<Rigidbody2D>()))
        {
            Debug.LogError("CutterController: Missing references/components!");
            enabled = false;
            return;
        } // to prevent errors if the references are not set in the inspector :( because i am dumb sometime forgot to add refrences lol

        cutterCollider = cutter.GetComponent<Collider2D>();
        if(!mainCamera) mainCamera = Camera.main;

        normalTimeScale = Time.timeScale; // joh starting mein hoga
        originalFixedDeltaTime = Time.fixedDeltaTime; // joh starting mein hoga
        initialized = true;

        originalParent = cutter.parent;
        originalPosition = cutter.localPosition;
        originalRotation = cutter.localRotation;
        originalScale = cutter.localScale; //store cutter data before throwing

        cutteroffset = aim.InverseTransformPoint(cutter.position); // store the offset of the cutter from the aim in local space

        aimPosition = aim.localPosition;
        aimrotation = aim.localRotation;
        aimDirection = aim.right; // store the direction of the aim in world space

        aimDirection = aim.right;
        Hold(); // hold the cutter at the start of the game
    }

    // Update is called once per frame
    void Update()
    {
        if(!IsHeld)
            return;

        if(Input.GetMouseButtonDown(0))
        {
            aiming = true;
            aim.gameObject.SetActive(true);

            SlowMotion(true);
            AimAtMouse();

        }
        if(aiming)
        {
            AimAtMouse();
        }

        if(Input.GetMouseButtonUp(0))
        {
            if(aiming)
            {
                Shoot();
            }
        }
        
    }

    
   void AimAtMouse()
{
    if (mainCamera == null) return;

    Vector3 screenPos = Input.mousePosition;
    screenPos.z = -mainCamera.transform.position.z;

    Vector3 mouseWorld = mainCamera.ScreenToWorldPoint(screenPos);

    Vector2 direction =
        (Vector2)mouseWorld - (Vector2)aim.position;

    if (direction.sqrMagnitude < 0.001f)
        return;

    direction.Normalize();

    if (!CanAimInDirection(direction))
        return;

    aimDirection = direction;

    // Rotate around Aim pivot. Don't move Aim.
    float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

    aim.rotation = Quaternion.Euler(0f, 0f, angle);
}


    float GetCutterRadius()
    {
        if (!cutterCollider)
            return 0f;

        if (cutterCollider is CircleCollider2D circle)
        {
            Vector3 scale = cutter.lossyScale;
            return circle.radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y));
        }

        return Mathf.Max(cutterCollider.bounds.extents.x, cutterCollider.bounds.extents.y);
    }

    bool CanAimInDirection(Vector2 direction)
{
    if (groundLayer.value == 0)
        return true;

    float distance = cutteroffset.magnitude;
    float radius = GetCutterRadius() + groundPadding;

    RaycastHit2D hit = Physics2D.CircleCast(
        aim.position,
        radius,
        direction,
        distance,
        groundLayer
    );

    return hit.collider == null;
}

    void Shoot()
    {
        aiming = false;
        SlowMotion(false);

        aim.gameObject.SetActive(false);
        LaunchCutter(aimDirection);
    }

    void LaunchCutter(Vector2 direction)
    {
        IsHeld = false;
        CanBeCaught = false;

        if(Catchroutine != null)
        {
            StopCoroutine(Catchroutine);
        }

        cutter.SetParent(null, true);
        cutterRb.simulated = true;

        cutterRb.linearVelocity = SafeDirection(direction) * cutterSpeed;
        Catchroutine = StartCoroutine(EnableCatch());

    }

    void FixedUpdate()
    {
        if(!IsHeld && cutterRb.linearVelocity.sqrMagnitude > 0.01f)  // sqrMagnitude should be more than 0.01f 
        {
            cutterRb.linearVelocity = SafeDirection(cutterRb.linearVelocity) * cutterSpeed;
        }
    }

    IEnumerator EnableCatch()
    {
        yield return new WaitForSecondsRealtime(catchDelay);
        CanBeCaught = true;
        Catchroutine = null;
    }

    Vector2 SafeDirection(Vector2 direction)
    {
        if (direction.sqrMagnitude < 0.0001f) direction = Vector2.right;

        direction.Normalize();

        if (Mathf.Abs(direction.x) < minimumHorizontalPercentage)
        {
            float x = minimumHorizontalPercentage *
                      (Mathf.Abs(direction.x) < 0.01f ? 1 : Mathf.Sign(direction.x));

            direction = new Vector2(x,
                Mathf.Sign(direction.y) * Mathf.Sqrt(1 - x * x));
        }

        return direction.normalized;
    }

    public void ReturnToPlayer()
    {
        if(IsHeld)
            return;
        
        IsHeld = CanBeCaught = true;
        aiming = false;

        SlowMotion(false);
        
        cutterRb.simulated = false;
        cutterRb.linearVelocity = Vector2.zero;
        cutterRb.angularVelocity = 0f;

        cutter.SetParent(originalParent, true);
        cutter.localPosition = originalPosition;
        cutter.localRotation = originalRotation;
        cutter.localScale = originalScale;

        aim.localPosition = aimPosition;
        aim.localRotation = aimrotation;
        aim.gameObject.SetActive(true);

        aimDirection = aim.right;
    }

    void Hold()
    {
        IsHeld = true;
        CanBeCaught = true;

        cutterRb.simulated = false;
        cutterRb.linearVelocity = Vector2.zero;
    }

    void SlowMotion(bool active)
    {
        if(active)
        {
            Time.timeScale = slowMotionScale;
            Time.fixedDeltaTime = originalFixedDeltaTime * slowMotionScale;
            camera_Effects.SlowMotion(true);
        }
        else
        {
            Time.timeScale = normalTimeScale;
            Time.fixedDeltaTime = originalFixedDeltaTime;
            camera_Effects.SlowMotion(false);
        }
    }
    public void SetFacingDirection(bool faceright)
    {
        facingright = faceright;
        if(faceright)
        {
            aim.rotation = Quaternion.Euler(0f, 0f, 0f);
        }
        else
        {
            aim.rotation = Quaternion.Euler(0f, 0f, -180f);
        }
    }

    void OnDisable()
    {
        if(!initialized)
            return;
        
        SlowMotion(false);
    }

    void OnDrawGizmosSelected()
    {
        if(!cutterCollider)
            return;
        
        Gizmos.color = Color.red;

        float radius = 0.1f;

        if(cutterCollider is CircleCollider2D circle)
        {
            radius = circle.radius * Mathf.Max (Mathf.Abs(cutter.localScale.x) , Mathf.Abs(cutter.localScale.y));
        }
        else if (cutterCollider)
        {
            radius = Mathf.Max(cutterCollider.bounds.extents.x , cutterCollider.bounds.extents.y);
        }

        Gizmos.DrawWireSphere(transform.position , radius + groundPadding);
    }
}
