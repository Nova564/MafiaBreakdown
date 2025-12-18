using UnityEngine;
using UnityEngine.UI;

public class WeatherEffectAnimator : MonoBehaviour
{
    private Image image;
    private Sprite[] sprites;
    private float frameRate;
    private int currentFrame;
    private float timer;

    public void Initialize(Sprite[] animationSprites, float speed)
    {
        image = GetComponent<Image>();
        sprites = animationSprites;
        frameRate = 1f / speed;
        currentFrame = 0;
        timer = 0f;

        if (sprites != null && sprites.Length > 0)
        {
            image.sprite = sprites[0];
        }
    }

    private void Update()
    {
        if (sprites == null || sprites.Length == 0 || image == null) return;

        timer += Time.deltaTime;

        if (timer >= frameRate)
        {
            timer = 0f;
            currentFrame = (currentFrame + 1) % sprites.Length;
            image.sprite = sprites[currentFrame];
        }
    }
}