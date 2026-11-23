using UnityEngine;
using UnityEngine.InputSystem;

public class CameraMovement : MonoBehaviour
{
    public static string OPTION_CAMERA_LOCKED = "camera_movement_locked";

    public float sensibility = 0.15f;
    public Vector3 offset;
    private Transform Target
    {
        get => context?.CameraManager.Target ?? null;
    }

    private PlayerInputActions inputActions;
    private Vector2 rotation;
    private float verticalRotation = 0f;
    private float horizontalRotation = 0f;
    private CameraContext context;

    private bool locked = false;

    public float sprintFovIncrease = 10f;
    public float fovChangeSpeed = 8f;

    // Head bob: the view goes up and down at each step and sways sideways once per pair of steps, while walking on the ground
    public bool headBobEnabled = true;
    // Distance covered by one step, in m, at walking and at sprinting speed (step rate = speed / step length)
    public float walkStepLength = 2f;
    public float sprintStepLength = 2.5f;
    // Vertical and lateral amplitudes, in m, at walking and at sprinting speed
    public Vector2 walkBobAmplitude = new Vector2(0.026f, 0.038f);
    public Vector2 sprintBobAmplitude = new Vector2(0.045f, 0.065f);
    // How fast the bob fades in and out when starting, stopping, jumping or landing
    public float bobFadeSpeed = 10f;

    private new Camera camera;
    private float baseFov;
    private Transform cachedTarget;
    private PlayerMovement targetMovement;

    // Number of steps done since the start, the fraction is the progress in the current step
    private float stepPhase;
    private float bobWeight;
    private Vector2 bobAmplitude;
    private Vector3 bobOffset;

    public float Pitch => verticalRotation;
    public float Yaw => horizontalRotation;

    // Restores the view direction (save)
    public void SetRotation(float pitch, float yaw)
    {
        verticalRotation = Mathf.Clamp(pitch, -90f, 90f);
        horizontalRotation = yaw % 360;
        transform.localRotation = Quaternion.Euler(verticalRotation, horizontalRotation, 0);
    }

    public void OnUpdateOptions()
    {
        locked = ModeManager.Instance.IsEnabled(OPTION_CAMERA_LOCKED);
    }

    void Awake()
    {
        context = GetComponent<CameraContext>();
        inputActions = new PlayerInputActions();
        camera = GetComponent<Camera>();
        baseFov = camera.fieldOfView;
    }

    private void OnEnable()
    {
        ModeManager.Instance.ev_OnUpdateOptions.AddListener(OnUpdateOptions);
        OnUpdateOptions();

        inputActions.Camera.Rotation.performed += OnRotationPerformed;
        inputActions.Camera.Rotation.canceled += OnRotationCanceled;
        inputActions.Camera.Enable();
    }

    private void OnDisable()
    {
        ModeManager.Instance.ev_OnUpdateOptions.RemoveListener(OnUpdateOptions);

        // Disable before unsubscribing so that the canceled callback still resets the rotation
        inputActions.Camera.Disable();

        inputActions.Camera.Rotation.performed -= OnRotationPerformed;
        inputActions.Camera.Rotation.canceled -= OnRotationCanceled;
    }

    private void OnRotationPerformed(InputAction.CallbackContext ctx)
    {
        rotation = ctx.ReadValue<Vector2>();
    }

    private void OnRotationCanceled(InputAction.CallbackContext ctx)
    {
        rotation = Vector2.zero;
    }

    void Update()
    {
        UpdateTargetMovement();
        UpdateFov();
        UpdateHeadBob();

        if (locked) return;

        Vector2 input = rotation * sensibility;

        verticalRotation -= input.y;
        verticalRotation = Mathf.Clamp(verticalRotation, -90f, 90f);

        horizontalRotation += input.x;
        horizontalRotation = horizontalRotation % 360;

        // Rotation stays in Update so that the raycasts done in Update (PlayerPointer, Builder) use the current aim
        transform.localRotation = Quaternion.Euler(verticalRotation, horizontalRotation, 0);
    }

    void LateUpdate()
    {
        Transform target = Target;
        if (target == null) return;

        // Follow after every Update so the camera uses the final (interpolated) player position of the frame
        transform.position = target.position + offset + bobOffset;
    }

    private void UpdateTargetMovement()
    {
        Transform target = Target;

        // The player is respawned on each scene load, so the cached movement must follow the target
        if (target != cachedTarget)
        {
            cachedTarget = target;
            targetMovement = target != null ? target.GetComponent<PlayerMovement>() : null;
        }
    }

    private void UpdateHeadBob()
    {
        float speed = 0f;
        bool walking = false;

        if (headBobEnabled && targetMovement != null && targetMovement.Grounded)
        {
            speed = targetMovement.HorizontalSpeed;
            walking = speed > 0.5f;
        }

        if (walking)
        {
            // 0 at walking speed (and below), 1 at sprinting speed
            float sprintRatio = Mathf.InverseLerp(targetMovement.baseSpeed, targetMovement.sprintSpeed, speed);

            // Wrapped every two steps (one full sway), to keep the float precise
            stepPhase = (stepPhase + speed / Mathf.Lerp(walkStepLength, sprintStepLength, sprintRatio) * Time.deltaTime) % 2f;
            // Slower than walking: smaller steps
            bobAmplitude = Vector2.Lerp(walkBobAmplitude, sprintBobAmplitude, sprintRatio) * Mathf.Clamp01(speed / targetMovement.baseSpeed);
        }

        // Frame rate independent fade, so that stopping or jumping does not snap the view back
        bobWeight = Mathf.Lerp(bobWeight, walking ? 1f : 0f, 1f - Mathf.Exp(-bobFadeSpeed * Time.deltaTime));

        // Lowest point at each foot strike, sideways sway towards the foot on the ground
        float vertical = -bobAmplitude.x * (1f - Mathf.Cos(stepPhase * 2f * Mathf.PI)) * 0.5f;
        float lateral = bobAmplitude.y * Mathf.Sin(stepPhase * Mathf.PI);

        Vector3 right = Quaternion.Euler(0f, horizontalRotation, 0f) * Vector3.right;
        bobOffset = (Vector3.up * vertical + right * lateral) * bobWeight;
    }

    private void UpdateFov()
    {
        bool sprinting = targetMovement != null && targetMovement.IsSprinting;
        float targetFov = baseFov + (sprinting ? sprintFovIncrease : 0f);

        // Frame rate independent smoothing
        camera.fieldOfView = Mathf.Lerp(camera.fieldOfView, targetFov, 1f - Mathf.Exp(-fovChangeSpeed * Time.deltaTime));
    }
}
