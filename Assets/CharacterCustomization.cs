using UnityEngine;

public class CharacterCustomization : MonoBehaviour
{
    [SerializeField] Sprite[] sprites;
    SpriteRenderer spriteRenderer;
    int index = 0;
    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    void Update()
    {
        spriteRenderer.sprite = sprites[index]; 
    }

    public void IncreaseIndex()
    {   
        index++;

        if (index >= sprites.Length)
        {
            index = 0;
        }
    }

    public void DecreaseIndex()
    {
        if (index <= 0)
        {
            index = sprites.Length;
        }

        index--;
    }
}
