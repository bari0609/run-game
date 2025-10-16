using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace runGame
{
    public class PlayerController : MonoBehaviour
    {
        // inputActions管理
        private PlayerControls playerControls;
        private Rigidbody2D rb;

        public bool isGameOver = false;

        // ジャンプ数
        private int jumpCount = 0;

        [SerializeField]
        private float jumpPower = 5.0f;
        [SerializeField]
        private Animator anim;

        void Awake()
        {
            playerControls = new PlayerControls();
            rb = GetComponent<Rigidbody2D>();
        }

        void Start()
        {
            playerControls.Enable();
        }

        // Update is called once per frame
        void Update()
        {
            if (isGameOver)
            {
                Invoke("GameOver", 1.0f);
            }
        }

        private void OnJump()
        {
            // 連続ジャンプ数は2回までとする
            if (jumpCount >= 2 || isGameOver)
            {
                return;
            }

            rb.AddForce(Vector2.up * jumpPower, ForceMode2D.Impulse);
            anim.SetBool("IsJump", true);
            jumpCount++;
        }

        private void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.CompareTag("Stage"))
            {
                jumpCount = 0;
                anim.SetBool("IsJump", false);
            }
        }

        private void OnTriggerEnter2D()
        {
            Debug.Log("頭がぶつかった");
            isGameOver = true;
        }

        private void GameOver()
        {
            playerControls.Disable();
            UIController.instance.GameOver();
        }

        /// <summary>
        /// 全てのカメラの描画範囲外に出た
        /// </summary>
        public void OnBecameInvisible()
        {
            Debug.Log("プレイヤーが画面外に出た");
            isGameOver = true;
        }
    }

}

