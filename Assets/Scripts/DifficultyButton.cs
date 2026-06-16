using UnityEngine;
using UnityEngine.UI;

public class DifficultyButton : MonoBehaviour
{
    [Min(1)]
    [SerializeField] int difficulty;

    private Button button;
    private GameManager gameManager;
    private void Awake()
    {
        button = GetComponent<Button>();
    }

    private void Start()
    {
        if (button != null)
        {
            button.onClick.AddListener(SetDifficulty);
        }
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    public void SetDifficulty()
    {
        if (gameManager == null) return;
        gameManager.OnStartGame(difficulty);
    }
}
