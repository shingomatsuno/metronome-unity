using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Metronome.Scripts
{
    public class Manager : MonoBehaviour
    {
        public GameObject metronomePref;

        private GameObject metronome;

        public GameObject addPanel;
        public GameObject listPanel;


        // Start is called before the first frame update
        void Start()
        {
            Application.targetFrameRate = 144;
        }

        // Update is called once per frame
        void Update()
        {

        }

        public void TapToToggle()
        {
            if (this.metronome)
            {
                Destroy(this.metronome);
            }
            else
            {
                // 生成位置
                Vector3 pos = new Vector3(0.0f, 3.7f, 0.0f);
                // プレハブを指定位置に生成
                this.metronome = Instantiate(metronomePref, pos, Quaternion.identity);
            }


        }

        public void ClickListButton()
        {
            this.listPanel.SetActive(true);
        }

        public void ClickListClose()
        {
            this.listPanel.SetActive(false);
        }

        public void ClickAddButton()
        {
            this.addPanel.SetActive(true);
        }

        public void ClickAddCancel()
        {
            this.addPanel.SetActive(false);
        }
        public void ClickAddOK()
        {
            var id = Guid.NewGuid().ToString();
            var title = GameObject.Find("TitleTextField").GetComponent<TMP_InputField>().text.ToString();
            var tempo = GameObject.Find("TempoTextField").GetComponent<TMP_InputField>().text.ToString();

            // PlayerPrefsから読み込み
            var listStr = PlayerPrefs.GetString("list", "{\"list\":[]}");
            TempoListWrapper wrapper = JsonUtility.FromJson<TempoListWrapper>(listStr);

            // 新しい要素を追加
            TempoObject newTempo = new(id, title, tempo);
            wrapper.list.Add(newTempo);

            // 保存
            var newJson = JsonUtility.ToJson(wrapper);
            PlayerPrefs.SetString("list", newJson);
            PlayerPrefs.Save();

            this.addPanel.SetActive(false);        }
    }
}

