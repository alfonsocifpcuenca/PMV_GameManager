using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Text))]
public class UpdateScoreAuto : MonoBehaviour
{

    private Text _text;

    private void Awake()
    {
        this._text = GetComponent<Text>();
    }


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
            GameManagerAuto.Instance.AddScore(1);

        this._text.text = "Puntos: " + GameManagerAuto.Instance.Score;
    }
}
