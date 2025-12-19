using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class CardInspectView : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject inspectPanel;
    [SerializeField] private Image overlayBackground;
    [SerializeField] private Image cardSpriteDisplay;
    [SerializeField] private Image descriptionBackground;
    [SerializeField] private TextMeshProUGUI cardTitleText;
    [SerializeField] private TextMeshProUGUI cardDescriptionText;

    [Header("Colors")]
    [SerializeField] private Color overlayColor = new Color(0f, 0f, 0f, 0.7f);
    [SerializeField] private Color descriptionBgColor = new Color(0f, 0f, 0f, 0.9f);

    private CanvasGroup canvasGroup;
    private Animator animator;
    private Coroutine hideCoroutine;

    private void Awake()
    {

        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        if (inspectPanel != null)
        {
            animator = inspectPanel.GetComponent<Animator>();
            if (animator != null)
            {
                animator.updateMode = AnimatorUpdateMode.UnscaledTime;
            }
        }

        SetupUI();
        HideImmediate();
    }

    private void SetupUI()
    {
        if (inspectPanel == null)
            return;

        if (overlayBackground != null)
            overlayBackground.color = overlayColor;

        if (descriptionBackground != null)
            descriptionBackground.color = descriptionBgColor;
    }

    public void Show()
    {

        if (inspectPanel == null)
        {
            return;
        }

        if (hideCoroutine != null)
        {
            StopCoroutine(hideCoroutine);
            hideCoroutine = null;
        }

        inspectPanel.SetActive(true);
        Debug.Log("[CardInspectView] InspectPanel SetActive(true)");

        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;

        if (animator != null)
        {
            animator.ResetTrigger("Unshow");
            animator.SetTrigger("Show");
        }
        else
        {
            Debug.LogError("[CardInspectView] Show animator null");
        }
    }

    public void HideWithAnimation()
    {

        if (inspectPanel == null)
        {
            HideImmediate();
            return;
        }

        if (animator == null)
        {
            HideImmediate();
            return;
        }

        if (hideCoroutine != null)
        {
            StopCoroutine(hideCoroutine);
        }
        hideCoroutine = StartCoroutine(HideAfterUnshow());
    }

    private IEnumerator HideAfterUnshow()
    {
        animator.ResetTrigger("Show");
        animator.SetTrigger("Unshow");

        float unscaledStartTime = Time.unscaledTime;
        float clipLength = 0.2f;

        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        if (stateInfo.length > 0f)
        {
            clipLength = stateInfo.length;
        }


        while (Time.unscaledTime < unscaledStartTime + clipLength)
        {
            yield return null;
        }
        HideImmediate();
        hideCoroutine = null;
    }

    private void HideImmediate()
    {

        if (inspectPanel == null)
            return;

        inspectPanel.SetActive(false);
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }

    public void UpdateCardDisplay(CardData cardData, string description)
    {

        if (cardData == null) return;

        if (cardSpriteDisplay != null && cardData.cardSprite != null)
        {
            cardSpriteDisplay.sprite = cardData.cardSprite;
            cardSpriteDisplay.color = cardData.cardColor;
        }

        if (cardTitleText != null)
            cardTitleText.text = cardData.cardName;

        if (cardDescriptionText != null)
            cardDescriptionText.text = description;
    }
}