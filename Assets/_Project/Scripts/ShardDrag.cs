using UnityEngine; 
using UnityEngine.UI; 
using UnityEngine.EventSystems; 

public class ShardDrag : MonoBehaviour,
    IBeginDragHandler, IDragHandler, IEndDragHandler //so basically these interfaces allow us to detect when player starts dragging, is dragging and stop draging
{
    public RectTransform correctPosition; //pos where shard is suposed to be placed
    public float snapDistance = 40f; //max distance from correct pos for shard to be put
    private RectTransform rect; //store transofrm of shard so we can move it
    private Canvas canvas; //store canvas where shard is 
    private Vector2 startPosition; //store original pos so we can move shard back if placed wrong
    private int originalLayer; //store original index so shard can return to its ui order
    public bool placed = false; // so this check if shard has been placed right

    void Start()
    {
        rect = GetComponent<RectTransform>(); // now we get transofrm component attached to shard
        canvas = GetComponentInParent<Canvas>(); // and find canvvas that shard belongs to
        startPosition = rect.anchoredPosition; //save starting pos of shard
        originalLayer = transform.GetSiblingIndex(); //save original order of shard among other shard
        GetComponent<Image>().alphaHitTestMinimumThreshold = 0.1f; //only allow clickng on part of image with enough opacity so transparnt area dont count
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (placed)
            return; //if shard is already placed, dont allow dragging
        transform.SetAsLastSibling(); //bring shard in front of other ui things while dragging
    }
    public void OnDrag(PointerEventData eventData)
    {
        if (placed)
            return; //if already placed, dont move it
        rect.anchoredPosition +=eventData.delta/canvas.scaleFactor; //ok so here we basically move shard by mouse mopvemnt and divide by canvas scale so movement matches ui scale
    }
    public void OnEndDrag(PointerEventData eventData)
    {
        if (placed)
            return; // now if already placed, no need to check again
        float distance = Vector2.Distance(rect.position,correctPosition.position)/canvas.scaleFactor; // so here we calcukle dist b/w current pos and correct pos
        if (distance <= snapDistance) //check if shard is close to corrrect positn
        {rect.position = correctPosition.position; //snap shard into correct pos
            placed = true; //mark shard placed
            GetComponent<Image>().raycastTarget = false; //now we have to stop this image from geting cloicked or draged again
        }
        else
        {rect.anchoredPosition = startPosition;} //if shard is too far away, move it back to starting position
        transform.SetSiblingIndex(originalLayer); // and latly we restore original ui order after dragging
    }
}