using UnityEngine;
using UnityEngine.EventSystems;

public class InvestigateCard : Card
{
    readonly LayerMask layerMask;

    public InvestigateCard(LayerMask layerMask)
    {
        this.layerMask = layerMask;
    }

    public override string Title => "Investigate";
    public override string GetDescription(CardPreviewContext context) => "Search a crate for treasure";

    public override bool Play(CombatState state, CardPlay play)
    {
        if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out RaycastHit hit, Mathf.Infinity, layerMask))
        {
            Debug.Log("ToDo: Give player random loot");
            return true;
        }
        return false;
    }

    public override void OnDrag(PointerEventData eventData, CardPresenter presenter, bool isInPlayArea)
    {
        if (isInPlayArea && Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out RaycastHit hit, Mathf.Infinity, layerMask))
        {
            presenter.background.color = Color.yellow;
        }
        else presenter.background.color = Color.white;
    }
}
