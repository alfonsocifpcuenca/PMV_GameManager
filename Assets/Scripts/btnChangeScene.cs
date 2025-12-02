using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


[RequireComponent(typeof(Button))]
public class btnChangeScene : MonoBehaviour
{
    private Button _button;

    [SerializeField] private string _sceneName;

    private void Awake()
    {
        this._button = GetComponent<Button>();
    }
    void Start()
    {
        this._button.onClick.AddListener(() => ChangeScene(this._sceneName));
    }

    private void ChangeScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
