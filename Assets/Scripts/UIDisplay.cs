using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIDisplay : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI ScoreText;
    Movement movement;
    void Start()
    {
        movement=FindObjectOfType<Movement>();
    }

    
    void Update()
    {
        ScoreText.text=movement.getFuel().ToString("000");
    }
}
