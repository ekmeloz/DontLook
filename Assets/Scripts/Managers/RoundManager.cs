using System;
using System.Collections;
using Models.Enums;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace Manager
{
    public class RoundManager : MonoBehaviour
    {
        [SerializeField] private GameObject roundPrefab;
        [SerializeField] private GameObject countdownPrefab;
        [SerializeField] private GameObject resultPrefab;
        [SerializeField] private TMP_Text resultText;
        [SerializeField] private Image arrowHolder;

        private EDirection? _selectedDirection = EDirection.Forward;
        private EDirection _faceDirection;
        private bool _directionLocked;
        private float _roundStartTime;
        
        public void StartRound()
        {
            roundPrefab.SetActive(false);
            resultPrefab.SetActive(false);
            countdownPrefab.SetActive(true);
            _selectedDirection = (EDirection)Random.Range(1, 5);
            StartCoroutine(StartCountdown());
        }
        
        private System.Collections.IEnumerator StartCountdown()
        {
            for (var i = 3; i > 0; i--)
            {
                Debug.Log("Countdown: " + i);
                EventManager.DelegateRoundStateChange(ERoundState.Countdown, i);
                yield return new WaitForSeconds(1f);
            }

            ShowSelectedDirection();
        }
        
        private void ShowSelectedDirection()
        {
            Debug.Log("Selected Direction: " + _selectedDirection);
            countdownPrefab.SetActive(false);
            roundPrefab.SetActive(true);
            
            _roundStartTime = Time.time;
            _directionLocked = false;
            if (_selectedDirection != null)
                EventManager.DelegateRoundStateChange(ERoundState.Asked, (int)_selectedDirection);
            EventManager.OnUserLookAt += OnFaceDirectionChanged;
        }
        
        private void OnFaceDirectionChanged(EDirection newFaceDirection)
        {
            if (_directionLocked || newFaceDirection == EDirection.Forward) return;

            _faceDirection = newFaceDirection;
            _directionLocked = true;

            EventManager.OnUserLookAt -= OnFaceDirectionChanged;
            CalculatePoints();
        }
        
        private void CalculatePoints()
        {
            int score = -1;
            ERoundEnd roundType;
            var timeDifference = Time.time - _roundStartTime;
            if (_faceDirection != _selectedDirection && _faceDirection != EDirection.Forward)
            {
                if (timeDifference <= 1f)
                {
                    score = Mathf.Clamp(10 - Mathf.FloorToInt(timeDifference * 10), 1, 10);
                    Debug.Log("Player scored: " + score);
                    roundType = ERoundEnd.Success;
                }
                else
                {
                    Debug.Log("Too slow! Player eliminated.");
                    roundType = ERoundEnd.TooSlow;
                }
            }
            else
            {
                Debug.Log("Wrong direction! No points.");
                roundType = ERoundEnd.WrongDirection;
            }

            var coroutine = StartCoroutine(ShowRoundResult(roundType, score));
        }

        private IEnumerator ShowRoundResult(ERoundEnd roundEndType, int score = 0)
        {
            resultPrefab.SetActive(true);
            roundPrefab.SetActive(false);
            switch (roundEndType)
            {
                case ERoundEnd.Success:
                    resultText.text = $"Tebrikler. {score} puan kazandınız";
                    yield return new WaitForSeconds(3);
                    EventManager.DelegateRoundStateChange(ERoundState.End, score);
                    break;
                case ERoundEnd.TooSlow:
                    resultText.text = $"Tekrar oyna ve daha hızlı ol.";
                    yield return new WaitForSeconds(3);
                    EventManager.DelegateRoundStateChange(ERoundState.End, 0);
                    break;
                case ERoundEnd.WrongDirection:
                    resultText.text = $"O yöne bakmaman gerekiyor. Hadi baştan";
                    yield return new WaitForSeconds(3);
                    resultPrefab.SetActive(false);
                    EventManager.DelegateGameStateChanged(EGameState.End);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(roundEndType), roundEndType, null);
            }
        }
        
        private void setArrowDirection (int score)
        {
            var direction = (EDirection)score;
            switch (direction)
            {
                case EDirection.Forward:
                    Debug.Log("!!!!!!!! Program error. selected direction is forward.");
                    break;
                case EDirection.Up:
                    arrowHolder.transform.rotation = Quaternion.Euler(0,0,0);
                    break;
                case EDirection.Down:
                    arrowHolder.transform.rotation = Quaternion.Euler(0,0,180);
                    break;
                case EDirection.Left:
                    arrowHolder.transform.rotation = Quaternion.Euler(0,0,90);
                    break;
                case EDirection.Right:
                    arrowHolder.transform.rotation = Quaternion.Euler(0,0,-90);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        private void ListenRoundState(ERoundState state, int score)
        {
            switch (state)
            {
                case ERoundState.Start:
                    StartRound();
                    break;
                case ERoundState.End:
                    roundPrefab.SetActive(false);
                    countdownPrefab.SetActive(false);
                    _selectedDirection = null;
                    StartRound();
                    break;
                case ERoundState.Countdown:
                    break;
                case ERoundState.Asked:
                    setArrowDirection(score);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(state), state, null);
            }
        }
        
        private void OnEnable()
        {
            EventManager.OnRoundStateChange += ListenRoundState;
        }
        
        private void OnDisable()
        {
            EventManager.OnRoundStateChange -= ListenRoundState;
        }
    }
}