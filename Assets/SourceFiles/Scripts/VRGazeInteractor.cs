using UnityEngine;
using Google.XR.Cardboard;
#if UNITY_EDITOR
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(Camera))]
public class VRGazeInteractor : MonoBehaviour
{
    [SerializeField] private float maxDistance = 40f;
    [SerializeField] private LayerMask interactiveLayers;
    [SerializeField] private float gazeDuration = 2.0f;

    private Camera vrCamera;
    private GameObject currentTarget;
    private float gazeTimer = 0f;
    private bool hasTriggered = false;

    private void Awake()
    {
        vrCamera = GetComponent<Camera>();
    }

    private void Update()
    {
        bool clicked = Api.IsTriggerPressed;
#if UNITY_EDITOR
        clicked |= Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
#endif

        Ray ray = new Ray(vrCamera.transform.position, vrCamera.transform.forward);
        if (!Physics.Raycast(ray, out RaycastHit hit, maxDistance, interactiveLayers, QueryTriggerInteraction.Collide))
        {
            currentTarget = null;
            gazeTimer = 0f;
            hasTriggered = false;
            return;
        }

        GameObject hitObject = hit.collider.gameObject;

        if (hitObject != currentTarget)
        {
            currentTarget = hitObject;
            gazeTimer = 0f;
            hasTriggered = false;
        }

        gazeTimer += Time.deltaTime;

        if (clicked || (!hasTriggered && gazeTimer >= gazeDuration))
        {
            VRTeleportPoint teleport = hit.collider.GetComponentInParent<VRTeleportPoint>();
            if (teleport != null)
            {
                hasTriggered = true;
                teleport.Teleport();
                return;
            }

            Pickup star = hit.collider.GetComponentInParent<Pickup>();
            if (star != null)
            {
                hasTriggered = true;
                currentTarget = null;
                star.gameObject.layer = 0; // Tira da camada Interactive antes de destruir
                star.Collect();
                return;
            }
        }
    }
}