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
        Debug.Log("[CardInspectView] Awake called");

        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        if (inspectPanel != null)
        {
            Debug.Log("[CardInspectView] InspectPanel found: " + inspectPanel.name);
            animator = inspectPanel.GetComponent<Animator>();
            if (animator != null)
            {
                Debug.Log("[CardInspectView] Animator found and configured");
                animator.updateMode = AnimatorUpdateMode.UnscaledTime;
            }
            else
            {
                Debug.LogError("[CardInspectView] Animator NOT found on inspectPanel!");
            }
        }
        else
        {
            Debug.LogError("[CardInspectView] InspectPanel is NULL!");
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
        Debug.Log("[CardInspectView] Show() called");

        if (inspectPanel == null)
        {
            Debug.LogError("[CardInspectView] Show() - inspectPanel is NULL!");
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
            Debug.Log("[CardInspectView] Setting Show trigger on animator");
            animator.ResetTrigger("Unshow");
            animator.SetTrigger("Show");

            // Vérifier si le trigger a été correctement défini
            AnimatorControllerParameter[] parameters = animator.parameters;
            Debug.Log("[CardInspectView] Animator parameters count: " + parameters.Length);
            foreach (var param in parameters)
            {
                Debug.Log($"[CardInspectView] Parameter: {param.name}, Type: {param.type}");
            }
        }
        else
        {
            Debug.LogError("[CardInspectView] Show() - Animator is NULL!");
        }
    }

    public void HideWithAnimation()
    {
        Debug.Log("[CardInspectView] HideWithAnimation() called");

        if (inspectPanel == null)
        {
            Debug.LogError("[CardInspectView] HideWithAnimation() - inspectPanel is NULL!");
            HideImmediate();
            return;
        }

        if (animator == null)
        {
            Debug.LogError("[CardInspectView] HideWithAnimation() - animator is NULL!");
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
        Debug.Log("[CardInspectView] Setting Unshow trigger on animator");
        animator.SetTrigger("Unshow");

        float unscaledStartTime = Time.unscaledTime;
        float clipLength = 0.2f;

        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        if (stateInfo.length > 0f)
        {
            clipLength = stateInfo.length;
        }

        Debug.Log($"[CardInspectView] Waiting for animation (clipLength: {clipLength}s)");

        while (Time.unscaledTime < unscaledStartTime + clipLength)
        {
            yield return null;
        }

        Debug.Log("[CardInspectView] Animation finished, hiding immediately");
        HideImmediate();
        hideCoroutine = null;
    }

    private void HideImmediate()
    {
        Debug.Log("[CardInspectView] HideImmediate() called");

        if (inspectPanel == null)
            return;

        inspectPanel.SetActive(false);
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }

    public void UpdateCardDisplay(CardData cardData, string description)
    {
        Debug.Log("[CardInspectView] UpdateCardDisplay() called for card: " + (cardData != null ? cardData.cardName : "NULL"));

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