using UnityEngine;

public class CutterCatch : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        CutterController cutterController = other.GetComponent<CutterController>();
        if(!cutterController)
        {
            return;
        }
        if(cutterController.IsHeld)
        {
            return;
        }
        if(cutterController && cutterController.CanBeCaught)
        {
            cutterController.ReturnToPlayer();
        }
    }
}
