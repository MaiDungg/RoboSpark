using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveDuration = 0.12f;
    public LayerMask obstacleLayer;
    public LayerMask boxLayer;

    private bool isMoving = false;

    private void Update()
    {
        if (isMoving || (GameManager.Instance != null && GameManager.Instance.IsLevelCleared)) return;

        // Bấm phím Z để Undo (quay lại bước trước)
        if (Input.GetKeyDown(KeyCode.Z))
        {
            if (GameManager.Instance != null) GameManager.Instance.UndoLastMove();
            return;
        }

        Vector2 moveDir = Vector2.zero;

        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            moveDir = Vector2.up;
        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
            moveDir = Vector2.down;
        else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
            moveDir = Vector2.left;
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
            moveDir = Vector2.right;

        if (moveDir != Vector2.zero)
        {
            TryMove(moveDir);
        }
    }

    private void TryMove(Vector2 dir)
    {
        Vector2 targetPos = (Vector2)transform.position + dir;

        // 1. Kiểm tra Tường
        if (Physics2D.OverlapPoint(targetPos, obstacleLayer) != null)
            return;

        // 2. Kiểm tra Thùng
        Collider2D boxHit = Physics2D.OverlapPoint(targetPos, boxLayer);
        if (boxHit != null)
        {
            BoxController box = boxHit.GetComponent<BoxController>();
            if (box != null && box.CanBePushed(dir))
            {
                if (GameManager.Instance != null)
                    GameManager.Instance.RecordMove(transform.position, box, box.transform.position);

                StartCoroutine(MoveRoutine(targetPos, box, targetPos + dir));
            }
            return;
        }

        // 3. Di chuyển bình thường nếu ô trống
        if (GameManager.Instance != null)
            GameManager.Instance.RecordMove(transform.position, null, Vector2.zero);

        StartCoroutine(MoveRoutine(targetPos, null, Vector2.zero));
    }

    private IEnumerator MoveRoutine(Vector2 playerTarget, BoxController pushedBox, Vector2 boxTarget)
    {
        isMoving = true;

        if (pushedBox != null)
        {
            StartCoroutine(pushedBox.MoveTo(boxTarget, moveDuration));
        }

        Vector2 startPos = transform.position;
        float elapsed = 0f;

        while (elapsed < moveDuration)
        {
            transform.position = Vector2.Lerp(startPos, playerTarget, elapsed / moveDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.position = playerTarget;
        isMoving = false;

        if (pushedBox != null && GameManager.Instance != null)
        {
            GameManager.Instance.CheckWinCondition();
        }
    }
}