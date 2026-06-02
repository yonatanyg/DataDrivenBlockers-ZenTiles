using UnityEngine;

[CreateAssetMenu(menuName = "Blockers/Visuals/Ice Visual")]
public class IceVisual : BlockerVisual
{
    [SerializeField] private Sprite[] crackSprites;

    public override void UpdateVisual(
        GenericBlocker blocker,
        GameObject visualInstance)
    {

//        Debug.Log("Updating Ice Visual");
        var renderer = visualInstance.GetComponent<SpriteRenderer>();

       // Debug.Log(visualInstance.name);

        var state = blocker.StateInstance as RemovedCounterStateInstance;

        if (state == null)
        {
           // Debug.Log("StateInstance is not of type RemovedCounterStateInstance");
            return;
        }

      //  Debug.Log($"Current HP: {state.CurrentHp}");
        renderer.sprite = crackSprites[state.CurrentHp];
    }
}