using System.Collections;
using UnityEngine;

public class BoxController : MonoBehaviour
{
    [Header("Layer cài đặt")]
    public LayerMask obstacleLayer;
    public LayerMask boxLayer;
    public LayerMask goalLayer;

    [Header("Màu sắc trạng thái")]
    public Color normalColor = Color.white;
    public Color onGoalColor = Color.green;

    [Header("Âm thanh đẩy thùng")]
    public AudioClip pushBoxClip;

    public bool IsOnGoal { get; private set; }

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        CheckGoalStatus();
    }

    public bool CanBePushed(Vector2 dir)
    {
        Vector2 targetPos = (Vector2)transform.position + dir;

        // Bị chặn nếu gặp Tường hoặc Thùng khác
        if (Physics2D.OverlapPoint(targetPos, obstacleLayer) != null)
            return false;

        if (Physics2D.OverlapPoint(targetPos, boxLayer) != null)
            return false;

        return true;
    }

    public IEnumerator MoveTo(Vector2 targetPos, float duration)
    {
        Vector2 startPos = transform.position;

        // Phát tiếng đẩy thùng
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(pushBoxClip);
        }

        float elapsed = 0f;

        while (elapsed < duration)
        {
            transform.position = Vector2.Lerp(startPos, targetPos, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.position = targetPos;
        CheckGoalStatus();
        if (GameManager.Instance != null) GameManager.Instance.CheckWinCondition();
    }

    public void SetPositionInstant(Vector2 pos)
    {
        transform.position = pos;
        CheckGoalStatus();
        if (GameManager.Instance != null) GameManager.Instance.CheckWinCondition();
    }

    private void CheckGoalStatus()
    {
        Collider2D goal = Physics2D.OverlapPoint(transform.position, goalLayer);
        IsOnGoal = (goal != null);

        if (spriteRenderer != null)
        {
            spriteRenderer.color = IsOnGoal ? onGoalColor : normalColor;
        }
    }
}