using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int Score { get; private set; } = 0;

    private void Awake()
    {
        // Asegurarse de que solo exista una instancia
        if (Instance != null && Instance != this)
        {
            // Si ya existe otra instancia, destruir este nuevo objeto.
            Destroy(gameObject);
            Debug.LogWarning("Se intentó crear una segunda instancia de GameManagerBasico. Destruyendo el duplicado.");
        }
        else
        {
            // Asignar esta instancia como la única activa.
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    public void AddScore(int score)
    {
        Score += score;
        Debug.Log($"Nueva Puntuación: {Score}");
    }
}
