using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public PlayerController player;
    public GameObject winPanel;

    [Header("Âm thanh")]
    public AudioClip winClip;

    private BoxController[] allBoxes;
    public bool IsLevelCleared { get; private set; }

    private struct MoveRecord
    {
        public Vector2 playerPrevPos;
        public BoxController movedBox;
        public Vector2 boxPrevPos;
    }

    private Stack<MoveRecord> moveHistory = new Stack<MoveRecord>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        allBoxes = FindObjectsByType<BoxController>(FindObjectsSortMode.None);

        if (player == null)
        {
            player = FindAnyObjectByType<PlayerController>();
        }
    }

    private void Update()
    {
        // Bấm phím R để chơi lại màn hiện tại
        if (Input.GetKeyDown(KeyCode.R))
        {
            RestartLevel();
        }
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        StopAllCoroutines();
        if (player != null) player.StopAllCoroutines();

        if (allBoxes != null)
        {
            foreach (BoxController box in allBoxes)
            {
                if (box != null) box.StopAllCoroutines();
            }
        }

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void RecordMove(Vector2 playerPos, BoxController box, Vector2 boxPos)
    {
        moveHistory.Push(new MoveRecord
        {
            playerPrevPos = playerPos,
            movedBox = box,
            boxPrevPos = boxPos
        });
    }

    public void UndoLastMove()
    {
        if (moveHistory.Count == 0 || IsLevelCleared) return;

        MoveRecord lastMove = moveHistory.Pop();
        player.transform.position = lastMove.playerPrevPos;

        if (lastMove.movedBox != null)
        {
            lastMove.movedBox.SetPositionInstant(lastMove.boxPrevPos);
        }
    }

    public void CheckWinCondition()
    {
        if (IsLevelCleared) return;

        foreach (BoxController box in allBoxes)
        {
            if (!box.IsOnGoal) return;
        }

        IsLevelCleared = true;
        Debug.Log("<color=green>CHIẾN THẮNG: ĐÃ ĐƯA TOÀN BỘ THÙNG VÀO ĐÍCH!</color>");

        if (AudioManager.Instance != null && winClip != null)
        {
            AudioManager.Instance.PlaySFX(winClip);
        }

        if (winPanel != null)
        {
            winPanel.SetActive(true);
        }
    }
}