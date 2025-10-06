using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Metronome.Scripts
{
    public class BpmSlider : MonoBehaviour
    {
        public TextMeshProUGUI bpmText;
        private Slider bpmSlider;

        void Start()
        {
            bpmSlider = GetComponent<Slider>();
            bpmText.text = bpmSlider.value.ToString();
        }

        public void OnChangeSlider()
        {
            bpmText.text = bpmSlider.value.ToString();
        }

        public void Increment()
        {
            bpmSlider.value += 1;
        }

        
        public void Decrement()
        {
            bpmSlider.value -= 1;
        }

    }
}