using UnityEngine;

[CreateAssetMenu(menuName = "Blockers/Visuals/Frog Visual")]
public class FrogVisual : BlockerVisual
{
    public override void UpdateVisual(
        GenericBlocker blocker,
        GameObject visualInstance)
    {
    
        var state = blocker.StateInstance as FrogStateInstance;

        if (state == null)
        {
           // Debug.Log("StateInstance is not of type RemovedCounterStateInstance");
            return;
        }

        if (state.RemovedTileCounter % 2 == 1){
            //visual instance squashes down a bit
            visualInstance.transform.localScale = new Vector3(1f, 0.8f, 1f);
        } else {
            visualInstance.transform.localScale = Vector3.one;
        }
    }
        
}