using UnityEngine;

public class EscapeMenuUI : MonoBehaviour
{
    public void Resume()
    {
        EscapeMenuManager.Instance.ToggleMenu();
    }

    public void BackToMainMenu()
    {
        EscapeMenuManager.Instance.BackMainMenu();
    }
}