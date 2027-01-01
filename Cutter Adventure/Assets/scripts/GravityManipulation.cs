using System.Collections;
using UnityEngine;

[RequireComponent (typeof(Rigidbody2D))]
public class GravityManipulation : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private KeyCode flipKey = KeyCode.Tab;
    private Rigidbody2D rb;
    private float normalGravityScale;
    private Vector3 normalGroundCheckPosition;
    private PlayerMovement playerMovement;
    [HideInInspector] public bool IsGravityFlipped {get; private set;} 

    [Header("Camera flip")]
    [SerializeField] private Transform Camera;
    [SerializeField] private float cameraRotationDuration  = 2f;
    private Coroutine cameraRotationCoroutine; 
    private Quaternion originalCameraRotation;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        normalGravityScale = rb.gravityScale;
        playerMovement = GetComponent<PlayerMovement>();
        originalCameraRotation = Camera.localRotation;


        if (groundCheck != null)
        {
            normalGroundCheckPosition = groundCheck.localPosition;
        }
    }


    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(flipKey))
        {
            FlipGravity();
        }
    }

    void FlipGravity()
    {
        IsGravityFlipped = !IsGravityFlipped;

        rb.gravityScale = IsGravityFlipped? -normalGravityScale : normalGravityScale;
        float CameraAngle = IsGravityFlipped? 180 : 0;

        Quaternion targetRotation = originalCameraRotation * Quaternion.Euler(0f , 0f , CameraAngle);
        if (cameraRotationCoroutine != null)
        {
            StopCoroutine(cameraRotationCoroutine); //for some dumb players who try to gravity flip again and again lol
        }

        cameraRotationCoroutine = StartCoroutine(RotateCamera(targetRotation));

        if(groundCheck != null)
        {
            Vector3 checkPosition = normalGroundCheckPosition;
            checkPosition.y *= IsGravityFlipped? -1 : 1;

            groundCheck.localPosition = checkPosition;
        }
        playerMovement.FlipBody(playerMovement.playerBody.transform.position.x);

        Debug.Log("Gravity Flipped : " + (IsGravityFlipped? "Roof" : "Ground")); 
    }

    IEnumerator RotateCamera(Quaternion TargetRotation) // smooth rotationnn babyyyyyyyyyyy
    {
        Quaternion StartRotation = Camera.localRotation;

        float elapsedTime = 0f;

        while(elapsedTime < cameraRotationDuration)
        {
            elapsedTime += Time.deltaTime;

            float Progress = elapsedTime / cameraRotationDuration;

            Progress = Mathf.SmoothStep(0f ,1f ,Progress);

            Camera.localRotation = Quaternion.Slerp(StartRotation , TargetRotation , Progress);
            yield return null;
        }
        Camera.localRotation = TargetRotation;
        cameraRotationCoroutine = null; 
    }
}
