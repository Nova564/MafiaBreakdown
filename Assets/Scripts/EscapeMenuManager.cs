using UnityEngine;
using UnityEngine.SceneManagement;

public class EscapeMenuManager : MonoBehaviour
{
    public static EscapeMenuManager Instance { get; private set; }

    [SerializeField] private string escapeMenuSceneName;
    [SerializeField] private string mainMenuSceneName;

    private bool isOpen = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            ToggleMenu();
    }

    public void ToggleMenu()
    {
        if (isOpen)
            CloseMenu();
        else
            OpenMenu();
    }

    private void OpenMenu()
    {
        if (isOpen)
            return;

        SceneManager.LoadSceneAsync(escapeMenuSceneName, LoadSceneMode.Additive);
        Time.timeScale = 0f;

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        isOpen = true;
    }

    private void CloseMenu()
    {
        if (!isOpen)
            return;

        SceneManager.UnloadSceneAsync(escapeMenuSceneName);
        Time.timeScale = 1f;

        isOpen = false;
    }

    public void BackMainMenu()
    {
        ToggleMenu();
        SceneManager.LoadScene(mainMenuSceneName);
    }
}