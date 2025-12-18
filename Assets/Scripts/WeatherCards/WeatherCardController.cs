using UnityEngine;
using UnityEngine.EventSystems;

public class WeatherCardController : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    private WeatherCardModel model;
    private WeatherCardView view;
    private WeatherCardDeckManager deckManager;
    private Animator animator;

    public WeatherCardModel Model => model;
    public WeatherCardView View => view;

    private void Awake()
    {
        view = GetComponent<WeatherCardView>();
        animator = GetComponent<Animator>();
    }

    public void Initialize(WeatherCardsData cardData, int slotIndex, WeatherCardDeckManager manager)
    {
        model = new WeatherCardModel(cardData, slotIndex);
        deckManager = manager;

        if (view != null)
        {
            view.Initialize(cardData);
        }

        model.OnHoveringStateChanged += OnHoveringStateChanged;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (deckManager != null && model != null)
        {
            deckManager.OnWeatherCardClicked(model.SlotIndex);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (model != null)
        {
            model.SetHovering(true);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (model != null)
        {
            model.SetHovering(false);
        }
    }

    private void OnHoveringStateChanged(bool isHovering)
    {
        if (animator != null)
        {
            animator.SetBool("IsHovering", isHovering);
        }

        if (view != null)
        {
            view.SetHoverState(isHovering);
        }
    }

    private void OnDestroy()
    {
        if (model != null)
        {
            model.OnHoveringStateChanged -= OnHoveringStateChanged;
        }
    }
}