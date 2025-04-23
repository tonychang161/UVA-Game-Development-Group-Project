using UnityEngine;

public class ElementController : MonoBehaviour
{
    public AirElement airElement;
    public EarthElement earthElement;
    public WaterElement waterElement;
    public FireElement fireElement;

    public SpriteRenderer spriteRenderer;
    public Sprite airSprite;
    public Sprite earthSprite;
    public Sprite waterSprite;
    public Sprite fireSprite;

    private void Start()
    {
        // Disable all elements at the start
        DisableAllElements();

        // Enable pre-defined element based on level
        int level = LogicScript.instance.level;

        switch (level)
        {
            case 1:
                ActivateElement(airElement, airSprite);
                break;
            case 2:
                ActivateElement(earthElement, earthSprite);
                break;
            case 3:
                ActivateElement(waterElement, waterSprite);
                break;
            case 4:
                ActivateElement(fireElement, fireSprite);
                break;
        }
    }

    private void Update()
    {
        // Example: Manual element switching (can customize keys)
        if (Input.GetKeyDown(KeyCode.Alpha1)) ActivateElement(airElement, airSprite);
        if (Input.GetKeyDown(KeyCode.Alpha2)) ActivateElement(earthElement, earthSprite);
        if (Input.GetKeyDown(KeyCode.Alpha3)) ActivateElement(waterElement, waterSprite);
        if (Input.GetKeyDown(KeyCode.Alpha4)) ActivateElement(fireElement, fireSprite);
    }

    private void ActivateElement(MonoBehaviour element, Sprite elementSprite)
    {
        DisableAllElements();
        element.enabled = true;
        spriteRenderer.sprite = elementSprite;
    }

    private void DisableAllElements()
    {
        airElement.enabled = false;
        earthElement.enabled = false;
        waterElement.enabled = false;
        fireElement.enabled = false;
    }
}
