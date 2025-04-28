using System.Collections.Generic;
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

    private List<string> selectedElements = new List<string>();
    private int currentElementIndex = 0;

    private int level; 

    public Animator animator;

    public RuntimeAnimatorController airController;
    public RuntimeAnimatorController earthController;
    public RuntimeAnimatorController waterController;
    public RuntimeAnimatorController fireController;



    private void Start()
    {
        //Disable all elements at the start
        DisableAllElements();

        //Get selected elements from LogicScript
        selectedElements = LogicScript.instance.selectedElements;

        if (selectedElements.Count > 0)
        {
            ActivateElementByName(selectedElements[currentElementIndex]);
        }

        level = LogicScript.instance.level;

    }

    private void Update()
    {
        if (level < 5) return;
        //Check for input to switch elements
        if (Input.GetKeyDown(KeyCode.Q))
        {
            SwitchElement();
        }
    }

    private void SwitchElement()
    {
        if (selectedElements.Count < 2) return; //Ensure at least two elements are selected

        currentElementIndex = (currentElementIndex + 1) % selectedElements.Count;
        ActivateElementByName(selectedElements[currentElementIndex]);
    }

    private void ActivateElementByName(string elementName)
    {
        DisableAllElements();
        switch (elementName)
        {
            case "Air":
                airElement.enabled = true;
                spriteRenderer.sprite = airSprite;
                animator.runtimeAnimatorController = airController;
                break;
            case "Earth":
                earthElement.enabled = true;
                spriteRenderer.sprite = earthSprite;
                animator.runtimeAnimatorController = earthController;
                break;
            case "Water":
                waterElement.enabled = true;
                spriteRenderer.sprite = waterSprite;
                animator.runtimeAnimatorController = waterController;
                break;
            case "Fire":
                fireElement.enabled = true;
                spriteRenderer.sprite = fireSprite;
                animator.runtimeAnimatorController = fireController;
                break;
        }
        animator.Rebind();
    }

    private void DisableAllElements()
    {
        airElement.enabled = false;
        earthElement.enabled = false;
        waterElement.enabled = false;
        fireElement.enabled = false;
    }

    public void RefreshSelectedElements()
    {
        selectedElements = LogicScript.instance.selectedElements;
        if (selectedElements.Count > 0)
        {
            currentElementIndex = 0;
            ActivateElementByName(selectedElements[currentElementIndex]);
        }
    }

    public bool isElement(string elementName)
    {
        string currentElement = selectedElements[currentElementIndex];
        return currentElement.Equals(elementName, System.StringComparison.OrdinalIgnoreCase);
    }
}
