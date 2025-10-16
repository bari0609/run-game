using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;
using System.Collections.Generic;

namespace runGame
{
    public class TitleUIManager : MonoBehaviour
    {
        // スタートボタン
        [SerializeField]
        private Button startButton;

        // Start is called before the first frame update
        void Start()
        {
            AddButtonEvents();
        }

        private void OnDestroy()
        {
            RemoveButtonEvents();
        }

        // Update is called once per frame
        void Update()
        {

        }

        /// <summary>
        /// イベント登録
        /// </summary>
        private void AddButtonEvents()
        {
            this.startButton.onClick.AddListener(OnStartButtonDown);
        }

        private void RemoveButtonEvents()
        {
            this.startButton.onClick.RemoveAllListeners();
        }

        private void OnStartButtonDown()
        {
            Debug.Log("Startボタン押下");

            // ゲームシーンへ遷移
            SceneManager.LoadScene(SceneName.Main.ToString());
        }
    }
}

