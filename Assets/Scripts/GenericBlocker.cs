using UnityEngine;

public class GenericBlocker : TileBlocker
{
    [Header("Data Driven Rule")]
    [SerializeField] private BlockerTrigger trigger;
    [SerializeField] private BlockerState state;
    [SerializeField] private BlockerCondition condition;
    [SerializeField] private BlockerEffect effect;
    [SerializeField] private BlockerVisual visual;
    //visual compontent behavior

    [Header("Visual")]
    [SerializeField] private GameObject visualPrefab;

// runtime
    private GameObject visualInstance;
    private BlockerStateInstance stateInstance;

    [Header("Runtime")]
    [SerializeField] private bool isBlocking = true;

    public override bool IsBlocking => isBlocking;
    public BlockerStateInstance StateInstance => stateInstance;

    protected override void Awake()
    {
        base.Awake();

        Debug.Log($"{Owner.name} has blocker: {this.name}");

        if (state != null)
            stateInstance = state.CreateInstance();

        CreateVisual();
    }

    private void CreateVisual()
    {
        if (visualPrefab == null)
            return;

        visualInstance = Instantiate(visualPrefab, transform);
        visualInstance.transform.localPosition = Vector3.zero;

        SpriteRenderer tileRenderer = GetComponentInParent<SpriteRenderer>();
        SpriteRenderer visualRenderer = visualInstance.GetComponent<SpriteRenderer>();

        if (tileRenderer != null && visualRenderer != null)
        {
            visualRenderer.sortingLayerID = tileRenderer.sortingLayerID;
            visualRenderer.sortingOrder = tileRenderer.sortingOrder + 1;
        }

        visual?.UpdateVisual(this, visualInstance);
    }

    public override void OnBoardEvent(BoardEvent boardEvent)
    {

//        Debug.Log($"{Owner.name} received event: {boardEvent.Type} for tile {boardEvent.Tile.name}");
        if (!isBlocking)
            return;

       // Debug.Log($"{Owner.name} is blocking, checking trigger...");
        if (trigger != null && !trigger.IsTriggered(boardEvent, this))
            return;

     //   Debug.Log($"{Owner.name} trigger is satisfied, processing state...");
        stateInstance?.OnEvent(boardEvent, this);

      //  Debug.Log($"{Owner.name} checking state satisfaction...");
        // update visual here
        visual?.UpdateVisual(this, visualInstance);


        if (condition != null && !condition.IsMet(this))
            return;

        effect?.Apply(this);
    }

    public void Unblock()
    {
        isBlocking = false;
        Owner.UpdateAvailability();
        if (visualInstance != null)
            visualInstance.SetActive(false);
    }


}