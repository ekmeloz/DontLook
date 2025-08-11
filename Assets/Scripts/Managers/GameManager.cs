using System;
using Models.Enums;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Manager
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private Button gameStartButton;
        [SerializeField] private TMP_Text totalScoreText;
        [SerializeField] private TMP_Text gameEndText;
        
        
        private int _totalScore;
        
        private void Start()
        {
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            gameStartButton.onClick.AddListener(StartRound);
            _totalScore = 0;
        }

        public void StartRound()
        {
            gameStartButton.gameObject.SetActive(false);
            EventManager.DelegateRoundStateChange(ERoundState.Start);
        }

        private void GameStateListener(EGameState state)
        {
            switch (state)
            {
                case EGameState.Start:
                    gameStartButton.gameObject.SetActive(true);
                    break;
                case EGameState.Playing:
                    break;
                case EGameState.End:
                    gameStartButton.gameObject.SetActive(true);
                    _totalScore = 0;
                    totalScoreText.text = $"Score: {_totalScore.ToString()}";
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(state), state, null);
            }
        }
        
        private void RoundStateListener(ERoundState state, int score)
        {
            switch (state)
            {
                case ERoundState.Start:
                    break;
                case ERoundState.Countdown:
                    break;
                case ERoundState.Asked:
                    break;
                case ERoundState.End:
                    _totalScore += score;
                    totalScoreText.text = $"Score: {_totalScore.ToString()}";
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(state), state, null);
            }
        }
        
        private void OnEnable()
        {
            gameStartButton.onClick.AddListener(StartRound);
            EventManager.OnGameStateChange += GameStateListener;
            EventManager.OnRoundStateChange += RoundStateListener;
        }
        
        private void OnDisable()
        {
            gameStartButton.onClick.RemoveListener(StartRound);
            EventManager.OnGameStateChange -= GameStateListener;
            EventManager.OnRoundStateChange -= RoundStateListener;
        }
    }
}