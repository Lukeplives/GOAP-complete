using UnityEngine;

public class InputManager : MonoBehaviour
{
    private Camera sceneCamera;
    private Vector3 lastPosition;
    [SerializeField] LayerMask placementLayerMask;

    private void Awake()
    {
        sceneCamera = Camera.main;
    }

    public Vector3 GetSelectedMapPosition()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = sceneCamera.nearClipPlane;
        Ray ray = sceneCamera.ScreenPointToRay(mousePos);
        RaycastHit hit;
        if(Physics.Raycast(ray, out hit, 100, placementLayerMask))
        {
            lastPosition = hit.point;
        }
        return lastPosition;
    }
}
