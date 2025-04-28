using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEditor.PackageManager;

public class ElementSelectionManager : MonoBehaviour
{
    public Toggle[] elementToggles;
    public Button proceedButton;
    private int level;

    private void Start()
    {
        foreach (Toggle toggle in elementToggles)
        {
            toggle.onValueChanged.AddListener(delegate { OnToggleChanged(); });
        }

        proceedButton.onClick.AddListener(OnProceed);
        
        level = LogicScript.instance.level;

        if (level < 5)
        {
            SetupTutorialLevel(level);
        } else {
            proceedButton.interactable = false; 
        }
    }

    private void SetupTutorialLevel(int level)
    {
        string elementName = string.Empty;
        switch (level)
        {
            case 1:
                elementName = "Water";
                break;
            case 2:
                elementName = "Earth";
                break;
            case 3:
                elementName = "Air";
                break;
            case 4:
                elementName = "Fire";
                break;
        }

        //Toggles 1 element and disables the rest
        foreach (Toggle toggle in elementToggles)
        {
            if (toggle.name == elementName)
            {
                toggle.isOn = true;
                toggle.interactable = false;
            }
            else
            {
                toggle.isOn = false;
                toggle.interactable = false;
            }
        }

        proceedButton.interactable = true; 
    }

    void OnToggleChanged()
    {
        if (level < 5) return; //Skip if in tutorial level
        int selectedCount = 0;
        foreach (Toggle toggle in elementToggles)
        {
            if (toggle.isOn)
            {
                selectedCount++;
            }
        }

        //Disable unchecked toggles if 2 are selected
        foreach (Toggle toggle in elementToggles)
        {
            if (!toggle.isOn && selectedCount == 2)
            {
                toggle.interactable = false; 
            }
            else
            {
                toggle.interactable = true; //Enable all toggles if not 2 selected
            }
        }

        proceedButton.interactable = selectedCount == 2; //Enable button only if exactly 2 toggles are selected
    }

    void OnProceed() {
        List<string> selectedElements = new List<string>();
        foreach (Toggle toggle in elementToggles)
        {
            if (toggle.isOn)
            {
                selectedElements.Add(toggle.name);
            }
        }

        LogicScript.instance.AssignElements(selectedElements);
        FindObjectOfType<ElementController>().RefreshSelectedElements();
        transform.parent.gameObject.SetActive(false);
        LogicScript.instance.togglePanel();
    }
}