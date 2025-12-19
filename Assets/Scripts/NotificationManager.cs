using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class NotificationManager : MonoBehaviour
{
    public static NotificationManager Instance { get; private set; }

    [Header("UI References")]
    [SerializeField] private GameObject notificationRoot;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private TMP_Text messageText;

    [Header("Timings")]
    [SerializeField] private float fadeDuration = 0.25f;
    [SerializeField] private float defaultHoldDuration = 2.0f;

    private readonly Queue<(string msg, float hold)> _queue = new();
    private Coroutine _runner;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (notificationRoot != null)
            notificationRoot.SetActive(false);

        if (canvasGroup != null)
            canvasGroup.alpha = 0f;
    }

    private void Start()
    {
        Show("Appuye sur F sur une carte pour plus de détails", 4f);
    }

    public void Show(string message, float holdDuration = -1f)
    {
        if (holdDuration <= 0f)
            holdDuration = defaultHoldDuration;

        _queue.Enqueue((message, holdDuration));

        if (_runner == null)
            _runner = StartCoroutine(RunQueue());
    }

    private IEnumerator RunQueue()
    {
        while (_queue.Count > 0)
        {
            var (msg, hold) = _queue.Dequeue();

            if (messageText != null)
                messageText.text = msg;

            if (notificationRoot != null)
                notificationRoot.SetActive(true);

            yield return Fade(0f, 1f, fadeDuration);

            yield return new WaitForSecondsRealtime(hold);

            yield return Fade(1f, 0f, fadeDuration);

            if (notificationRoot != null)
                notificationRoot.SetActive(false);
        }

        _runner = null;
    }

    private IEnumerator Fade(float from, float to, float duration)
    {
        if (duration <= 0)
        {
            canvasGroup.alpha = to;
            yield break;
        }

        canvasGroup.alpha = from;

        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(t / duration);
            canvasGroup.alpha = Mathf.Lerp(from, to, p);
            yield return null;
        }

        canvasGroup.alpha = to;
    }
}