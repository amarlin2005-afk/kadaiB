using UnityEngine;

public class SpriteSheetLoop : MonoBehaviour
{
    [SerializeField] private Renderer targetRenderer;
    [SerializeField] private float fps = 5f;

    private Material material;
    private int currentFrame = 0;
    private float timer;

    void Start()
    {
        material = targetRenderer.material;

        // 横2枚なので1枚分だけ表示
        material.mainTextureScale = new Vector2(0.5f, 1f);

        // 最初は左側
        material.mainTextureOffset = Vector2.zero;
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= 1f / fps)
        {
            timer = 0f;

            // 0 ⇔ 1 を切り替える
            currentFrame = 1 - currentFrame;

            material.mainTextureOffset =
                new Vector2(currentFrame * 0.5f, 0f);
        }
    }
}