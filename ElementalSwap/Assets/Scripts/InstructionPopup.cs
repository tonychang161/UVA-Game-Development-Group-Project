using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InstructionPopup : MonoBehaviour
{
    public GameObject instructionPanel;

    public void CloseInstruction()
    {
        instructionPanel.SetActive(false);
    }
}
