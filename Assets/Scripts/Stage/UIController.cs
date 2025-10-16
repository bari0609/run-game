using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

namespace runGame
{
    public class UIController : MonoBehaviour
    {
        [SerializeField]
        TextMeshProUGUI meterText;
        [SerializeField]
        TextMeshProUGUI gameoverText;
        [SerializeField]
        TextMeshProUGUI gameoverMeterText;

        private float time = 0;
        private int meter = 0;
        private PlayerController playerController;

        public static UIController instance;

        void Awake()
        {
            playerController = GameObject.Find("Player").GetComponent<PlayerController>();
            meterText.text = "0 m";

            if (instance == null)
            {
                instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        // Update is called once per frame
        void Update()
        {
            time += Time.deltaTime;
            if (time >= 0.1f)
            {
                if (!playerController.isGameOver)
                {
                    meter += 1;
                }
                time = 0;
            }

            meterText.text = meter + " m";
        }

        public void GameOver()
        {
            gameoverText.gameObject.SetActive(true);
            gameoverMeterText.gameObject.SetActive(true);
            gameoverMeterText.text = "Final Score : " + meter + " m";

            // 2秒後に自動でリスタート
            Invoke("Restart", 2.0f);
        }

        private void Restart()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

}
