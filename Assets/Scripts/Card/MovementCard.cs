using UnityEngine;
using UnityEngine.EventSystems;

public class MovementCard : Card
{
    readonly RoomManager targetRoom;
    readonly GameObject exitOutline;
    readonly int exitNumber;

    public MovementCard(RoomManager targetRoom, GameObject exitOutline, int exitNumber)
    {
        this.targetRoom = targetRoom;
        this.exitOutline = exitOutline;
        this.exitNumber = exitNumber;
    }

    public override string Title => "Move";
    public override string GetDescription(CardPreviewContext context) => "exit " + (exitNumber + 1);

    public override bool Play(CombatState state, CardPlay play)
    {
        Vector2 center = targetRoom.rect.center;
        GameManager.instance.player.Move(new Vector3(center.x, 0, center.y));
        return true;
    }

    public override void OnDrag(PointerEventData eventData, CardPresenter presenter, bool isInPlayArea)
    {
        exitOutline.SetActive(true);

        // add border effect when in play area
        presenter.background.color = isInPlayArea ? Color.yellow : Color.white;
    }
    public override void OnEndDrag(PointerEventData eventData, CardPresenter presenter)
    {
        exitOutline.SetActive(false);
    }
}
