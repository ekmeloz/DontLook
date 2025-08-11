using System;
using DG.Tweening;
using Manager;
using Models.Enums;
using TMPro;
using UnityEngine;

public class CountdownController : MonoBehaviour
{
    [SerializeField] private TMP_Text countdownText;

    private void OnRoundStateChanged(ERoundState state, int score)
    {
        if (state != ERoundState.Countdown) return;
        countdownText.transform.localScale = Vector3.one;
        countdownText.color = new Color(countdownText.color.r, countdownText.color.g, countdownText.color.b, 1f);
        countdownText.text = score.ToString();
        
        var sequence = DOTween.Sequence();
        sequence
            .Append(
                countdownText.transform
                    .DOScale(3f, 1f))
            .Join(
                countdownText
                    .DOFade(0f, 0.5f).SetDelay(0.5f));

        sequence.Play();
    }
    
    private void OnEnable()
    {
        EventManager.OnRoundStateChange += OnRoundStateChanged;
    }
    
    private void OnDisable()
    {
        EventManager.OnRoundStateChange -= OnRoundStateChanged;
    }

}
