using UnityEngine;
using UnityEngine.UI;

namespace Metronome.Scripts
{
    public class HorizontalMovement : MonoBehaviour
    {
        public float constraintValue = 2.5f;          // 右端
        public float constraintValueNegative = -2.5f; // 左端
        private bool moveRight = true;

        private Slider bpmSlider;  // BPMを調整するスライダー

        public AudioClip clickSound;
        private AudioSource audioSource;

        private float interval;      // 端から端まで移動する時間（秒）
        private float elapsedTime;   // 経過時間

        private Vector3 leftPos;
        private Vector3 rightPos;

        void Start()
        {
            audioSource = GetComponent<AudioSource>();
            leftPos = new Vector3(constraintValueNegative, transform.position.y, transform.position.z);
            rightPos = new Vector3(constraintValue, transform.position.y, transform.position.z);

            // 初期位置を左端に置く
            transform.position = leftPos;
            moveRight = true;
            elapsedTime = 0f;
            bpmSlider =  GameObject.Find("Slider").GetComponent<Slider>();

            PlayClick(); // 初回クリック
        }

        void Update()
        {
            UpdateInterval();

            elapsedTime += Time.deltaTime;

            // 0～1に正規化（端から端まで interval 秒かけて移動）
            float t = elapsedTime / interval;

            if (moveRight)
            {
                transform.position = Vector3.Lerp(leftPos, rightPos, t);
            }
            else
            {
                transform.position = Vector3.Lerp(rightPos, leftPos, t);
            }

            // 到達したら反転
            if (elapsedTime >= interval)
            {
                moveRight = !moveRight;
                elapsedTime = 0f;
                PlayClick();
            }
        }

        void UpdateInterval()
        {
            float bpm = Mathf.Max(1f, bpmSlider.value);
            interval = 60f / bpm; // 1 拍 = 端から端までの移動時間
        }

        void PlayClick()
        {
            audioSource.PlayOneShot(clickSound);
        }
    }
}
