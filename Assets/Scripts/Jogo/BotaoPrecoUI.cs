
using UnityEngine;
using UnityEngine.EventSystems;

public class BotaoPrecoUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private int ID;
    [SerializeField] private PlacementSystem placementSystem;

    public void OnPointerEnter(PointerEventData eventData)
    {
        placementSystem.MostrarPreco(ID);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        placementSystem.EsconderPreco();
    }
}
