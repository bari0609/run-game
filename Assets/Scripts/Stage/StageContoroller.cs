using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace runGame
{
    public class StageContoroller : MonoBehaviour
    {
        [SerializeField]
        GameObject initialStage;
        [SerializeField]
        List<GameObject> stages;
        [SerializeField]
        float speed = 5.0f;

        private const int stageWidth = 27; // タイル数23 + 左余白2 + 右余白2
        private const int initialStageCount = 5;
        private List<GameObject> stageListInGame = new List<GameObject>();

        // Start is called before the first frame update
        void Start()
        {
            stageListInGame.Add(initialStage);

            for (int i = 0; i < initialStageCount; i++)
            {
                int index = Random.Range(0, stages.Count);
                GameObject stage = Instantiate(stages[index], new Vector3((i + 1) * stageWidth, 0, 0), Quaternion.identity);
                stageListInGame.Add(stage);
            }
        }

        // Update is called once per frame
        void Update()
        {
            for (int i = 0; i < stageListInGame.Count; i++)
            {
                stageListInGame[i].transform.position += Vector3.left * speed * Time.deltaTime;

                if (stageListInGame[i].transform.position.x < stageWidth * -2)
                {
                    Destroy(stageListInGame[i]);
                    stageListInGame.RemoveAt(i);
                    int index = Random.Range(0, stages.Count);
                    GameObject stage = Instantiate(
                        stages[index],
                        new Vector3((stageListInGame.Count - 1) * stageWidth, 0, 0),
                        Quaternion.identity
                    );
                    stageListInGame.Add(stage);
                }
            }
        }
    }
}