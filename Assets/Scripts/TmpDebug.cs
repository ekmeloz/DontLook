using System;
using Manager;
using Models.Enums;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TmpDebug : MonoBehaviour
{
    [SerializeField] private Button buttonUp;
    [SerializeField] private Button buttonLeft;
    [SerializeField] private Button buttonDown;
    [SerializeField] private Button buttonRight;
    
    [SerializeField] private TMP_Text directionDebug;
    
    private void Start()
    {
        buttonUp.onClick.AddListener(() => SendDirection(EDirection.Up));
        buttonLeft.onClick.AddListener(() => SendDirection(EDirection.Left));
        buttonDown.onClick.AddListener(() => SendDirection(EDirection.Down));
        buttonRight.onClick.AddListener(() => SendDirection(EDirection.Right));
    }

    private void SendDirection(EDirection direction)
    {
        EventManager.DelegateUserLookAt(direction);
    }

    private void setTmpText(EDirection direction)
    {
        directionDebug.text = direction.ToString();
    }
    
    private void OnEnable()
    {
        EventManager.OnUserLookAt += setTmpText;
    }
    private void OnDisablea()
    {
        EventManager.OnUserLookAt -= setTmpText;
    }
}