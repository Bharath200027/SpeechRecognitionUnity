using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows.Speech;
using Unity.Linq;

public class SpeechRecognition : MonoBehaviour
{
    KeywordRecognizer keywordRecognizer;
    Dictionary<string,System.Action> keywords = new Dictionary<string, System.Action>

    // Start is called before the first frame update
    void Start()
    {
        keywords.Add('go', ())
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
