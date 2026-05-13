using UnityEngine;

[RequireComponent(typeof(BoardController))]
public class BoardInputController : MonoBehaviour
{
    [SerializeField] private Camera inputCamera;

    private BoardController board;

    private void Awake()
    {
        board = GetComponent<BoardController>();
        if (inputCamera == null) inputCamera = Camera.main;
    }

    private void Update()
    {
        if (board == null || board.BoardService == null) return;
        if (board.BoardService.IsGameOver) return;
        if (!Input.GetMouseButtonDown(0)) return;
        if (IsPointerOverUI(Input.mousePosition)) return;

        Vector3 world = ScreenToWorld(Input.mousePosition);
        int col = board.WorldToColumn(world);
        board.BoardService.TryDrop(col);
    }

    private Vector3 ScreenToWorld(Vector3 screen)
    {
        if (inputCamera == null) return Vector3.zero;
        screen.z = Mathf.Abs(inputCamera.transform.position.z);
        return inputCamera.ScreenToWorldPoint(screen);
    }

    private static bool IsPointerOverUI(Vector3 screenPos)
    {
        var es = UnityEngine.EventSystems.EventSystem.current;
        return es != null && es.IsPointerOverGameObject();
    }
}
