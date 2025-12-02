using UnityEngine;

public class GameManagerAuto : MonoBehaviour
{
    private static GameManagerAuto _instance;

    public static GameManagerAuto Instance
    {
        get
        {
            // Si la instancia aún no existe...
            if (_instance == null)
            {
                // Intentar encontrar una instancia existente en la escena.
                _instance = FindObjectOfType<GameManagerAuto>();

                // Si todavía es null (no se encontró ninguna instancia)...
                if (_instance == null)
                {
                    // ¡Crear un nuevo GameObject y adjuntar el script!
                    GameObject go = new GameObject("GM_Auto");
                    _instance = go.AddComponent<GameManagerAuto>();

                    Debug.Log("GameManagerAuto creado automáticamente en la escena.");
                }
            }
            return _instance;
        }
    }
    public int Score { get; private set; } = 0;

    private void Awake()
    {
        // Asegurarse de que solo exista una instancia
        if (_instance == null)
        {
            // Si soy la primera instancia, me asigno y persisto.
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (_instance != this)
        {
            // Si ya existe otra (y esta no es la que persiste), me destruyo.
            Destroy(gameObject);
        }
    }

    public void AddScore(int score)
    {
        Score += score;
        Debug.Log($"Nueva Puntuación: {Score}");
    }
}
