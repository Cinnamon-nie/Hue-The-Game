using UnityEngine;
using UnityEngine.UI;

public class RandomQuoteSpawner : MonoBehaviour
{
    [Header("UI Reference")]
    public Image quoteImage;      

    [Header("Quote Sprites")]
    public Sprite[] quoteSprites; 

    private int lastIndex = -1; 

    void OnEnable()
    {
        ShowRandomQuote();
    }

    public void ShowRandomQuote()
    {
        if (quoteImage == null || quoteSprites == null || quoteSprites.Length == 0)
            return;

        int randomIndex = Random.Range(0, quoteSprites.Length);

        if (quoteSprites.Length > 1 && randomIndex == lastIndex)
        {
            randomIndex = (randomIndex + 1) % quoteSprites.Length;
        }

        lastIndex = randomIndex;
        quoteImage.sprite = quoteSprites[randomIndex];
        quoteImage.SetNativeSize();

    }
}