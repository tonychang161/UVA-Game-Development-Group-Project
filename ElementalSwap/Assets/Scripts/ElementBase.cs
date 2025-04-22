using UnityEngine;

public abstract class ElementBase : MonoBehaviour
{
    public Sprite elementSprite; //Assign different sprites for each element

    public virtual void OnSwitchTo()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        sr.sprite = elementSprite;
    }
}