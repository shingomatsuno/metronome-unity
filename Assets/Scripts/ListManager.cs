using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace Metronome.Scripts
{
    public class ListManager : MonoBehaviour
    {

        public GameObject listContents;
        public GameObject tempoButtonPref;
        public GameObject manager;

        public Slider bpmSlider;
        public TempoListWrapper tempoList;

        public void SaveList(TempoListWrapper _tempoList)
        {
            TempoListWrapper wrapper = new();

            foreach (TempoObject t in _tempoList.list)
            {
                var id = t.Id;
                var title = t.Title;
                var tempo = t.Tempo;
                TempoObject newTempo = new(id, title, tempo);
                wrapper.list.Add(newTempo);
            }
            // 保存
            var newJson = JsonUtility.ToJson(wrapper);
            PlayerPrefs.SetString("list", newJson);
            PlayerPrefs.Save();
        }

        public void CreateList(TempoListWrapper _tempoList)
        {
            var parent = listContents.transform;
            foreach (Transform child in parent.transform)
            {
                GameObject.Destroy(child.gameObject);
            }

            foreach (var item in _tempoList.list)
            {
                var button = Instantiate(tempoButtonPref, Vector3.zero, Quaternion.identity, parent);
                button.transform.Find("IdText").GetComponent<TextMeshProUGUI>().text = item.Id;
                button.transform.Find("TitleText").GetComponent<TextMeshProUGUI>().text = item.Title;
                button.transform.Find("TempoText").GetComponent<TextMeshProUGUI>().text = item.Tempo;
                var buttonComponent = button.transform.GetComponent<Button>();
                buttonComponent.onClick.AddListener(() => OnClickEdit(item));
            }
        }

        void OnEnable() 
        {
            // PlayerPrefsから読み込み
            string listStr = PlayerPrefs.GetString("list", "{\"list\":[]}");
            tempoList = JsonUtility.FromJson<TempoListWrapper>(listStr);
            CreateList(tempoList);
        }

        void Start()
        {
        }

        public void OnClickEdit(TempoObject tempoObject)
        {
            var buttons = GameObject.FindGameObjectsWithTag("SavedTempoButton");
            foreach (GameObject b in buttons)
            {
                var id = b.transform.Find("IdText").GetComponent<TextMeshProUGUI>().text;
                if (tempoObject.Id == id)
                {
                    b.GetComponent<Image>().color = Color.gray;
                }
                else
                {
                    b.GetComponent<Image>().color = Color.black;
                }
            }

            if (int.TryParse(tempoObject.Tempo, out int num))
            {
                bpmSlider.value = num;
            }
            manager.GetComponent<Manager>().TapToToggle();
        }
    }
}