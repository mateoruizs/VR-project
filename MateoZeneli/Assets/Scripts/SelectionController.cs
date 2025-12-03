using UnityEngine;
using UnityEngine.XR.Hands;
using UnityEngine.XR.Management;

public class SelectionController : MonoBehaviour
{
    public float maxDistance = 5f;
    public LayerMask cellLayer;

    private GridCellBehavior highlightedCell;

    XRHandSubsystem handSubsystem;

    void Start()
    {
        handSubsystem = XRGeneralSettings.Instance.Manager.activeLoader
            .GetLoadedSubsystem<XRHandSubsystem>();
    }

    void Update()
    {
        HandleRaycast();
        HandlePinch();
    }

    // RAYCAST DALLO SGUARDO / DIREZIONE CAMERA
    void HandleRaycast()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, maxDistance, cellLayer))
        {
            GridCellBehavior cell = hit.collider.GetComponent<GridCellBehavior>();

            if (cell != highlightedCell)
            {
                if (highlightedCell != null)
                    highlightedCell.SetHighlight(false);

                highlightedCell = cell;
                highlightedCell.SetHighlight(true);
            }
        }
        else
        {
            if (highlightedCell != null)
            {
                highlightedCell.SetHighlight(false);
                highlightedCell = null;
            }
        }
    }

    // PINCH PER CAMBIARE TIPO CELLA
    void HandlePinch()
    {
        if (highlightedCell == null) return;
        if (handSubsystem == null) return;

        XRHand rightHand = handSubsystem.rightHand;

        if (rightHand.isTracked)
        {
            XRHandJoint indexTip = rightHand.GetJoint(XRHandJointID.IndexTip);
            XRHandJoint thumbTip = rightHand.GetJoint(XRHandJointID.ThumbTip);

            if (indexTip.TryGetPose(out Pose indexPose) &&
                thumbTip.TryGetPose(out Pose thumbPose))
            {
                float dist = Vector3.Distance(indexPose.position, thumbPose.position);

                if (dist < 0.025f)
                {
                    highlightedCell.SetType(GridModeController.currentMode);
                }
            }
        }
    }
}
