using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class BoardController : MonoBehaviour
{
    [Header("Grid Config")]
    [SerializeField] private int columns = 7;
    [SerializeField] private int rows = 6;
    [SerializeField] private int minSquareSize = 2;

    [Header("Layout")]
    [SerializeField] private Transform boardOrigin;
    [SerializeField] private Vector2 cellSpacing = new Vector2(1f, 1f);
    [SerializeField] private float gizmoCellSize = 1f;

    [Header("Cell Prefab")]
    [SerializeField] private GameObject cellPrefab;
    [SerializeField] private Transform cellContainer;

    [Header("Ball")]
    [SerializeField] private BallView ballPrefab;
    [SerializeField] private List<Sprite> ballSprites = new List<Sprite>();
    [SerializeField] private float dropDuration = 0.35f;
    [SerializeField] private Ease dropEase = Ease.OutBounce;

    [Header("VFX")]
    [SerializeField] private GameObject landVfxPrefab;
    [SerializeField] private float landVfxLifetime = 2f;

    public IBoardService BoardService { get; private set; }
    public int Columns => columns;
    public int Rows => rows;

    private Sprite player1Sprite;
    private Sprite player2Sprite;

    public void Initialize()
    {
        BoardService = new BoardService(columns, rows, minSquareSize);
        BoardService.OnMoveMade += HandleMoveMade;
        AssignPlayerSprites();
        SpawnCells();
    }

    private void SpawnCells()
    {
        if (cellPrefab == null) return;
        Transform parent = cellContainer != null ? cellContainer : transform;

        for (int c = 0; c < columns; c++)
        {
            for (int r = 0; r < rows; r++)
            {
                GameObject cell = Instantiate(cellPrefab, parent);
                cell.transform.position = CellToWorld(c, r);
                cell.name = $"Cell_{c}_{r}";
            }
        }
    }

    private void AssignPlayerSprites()
    {
        if (ballSprites == null || ballSprites.Count == 0) return;

        int i1 = Random.Range(0, ballSprites.Count);
        int i2 = ballSprites.Count > 1
            ? (i1 + 1 + Random.Range(0, ballSprites.Count - 1)) % ballSprites.Count
            : i1;

        player1Sprite = ballSprites[i1];
        player2Sprite = ballSprites[i2];
    }

    public Sprite GetPlayerSprite(PlayerId player)
    {
        return player == PlayerId.Player1 ? player1Sprite : player2Sprite;
    }

    private Vector3 BottomLeft()
    {
        Vector3 center = boardOrigin != null ? boardOrigin.position : Vector3.zero;
        float halfW = (columns - 1) * cellSpacing.x * 0.5f;
        float halfH = (rows - 1) * cellSpacing.y * 0.5f;
        return center - new Vector3(halfW, halfH, 0f);
    }

    public Vector3 CellToWorld(int col, int row)
    {
        return BottomLeft() + new Vector3(col * cellSpacing.x, row * cellSpacing.y, 0f);
    }

    public Vector3 SpawnAboveColumn(int col)
    {
        return BottomLeft() + new Vector3(col * cellSpacing.x, (rows + 1) * cellSpacing.y, 0f);
    }

    public int WorldToColumn(Vector3 worldPos)
    {
        Vector3 bl = BottomLeft();
        float local = worldPos.x - bl.x + cellSpacing.x * 0.5f;
        int col = Mathf.FloorToInt(local / cellSpacing.x);
        return Mathf.Clamp(col, 0, columns - 1);
    }

    private void HandleMoveMade(MoveResult move)
    {
        if (ballPrefab == null)
        {
            BoardService?.CompleteMove();
            return;
        }

        BallView ball = Instantiate(ballPrefab, transform);
        ball.transform.position = SpawnAboveColumn(move.Column);
        ball.SetSprite(GetPlayerSprite(move.Player));

        Vector3 target = CellToWorld(move.Column, move.Row);
        ball.transform.DOMove(target, dropDuration)
            .SetEase(dropEase)
            .OnComplete(() =>
            {
                PlayLandVfx(target);
                BoardService?.CompleteMove();
            });
    }

    private void PlayLandVfx(Vector3 position)
    {
        if (landVfxPrefab == null) return;

        GameObject vfx = Instantiate(landVfxPrefab, position, Quaternion.identity, transform);

        float life = landVfxLifetime;
        if (vfx.TryGetComponent(out ParticleSystem ps))
        {
            var main = ps.main;
            life = main.duration + main.startLifetime.constantMax;
        }
        Destroy(vfx, life);
    }

    private void OnDestroy()
    {
        if (BoardService != null)
            BoardService.OnMoveMade -= HandleMoveMade;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 bl = BottomLeft();
        for (int c = 0; c < columns; c++)
            for (int r = 0; r < rows; r++)
                Gizmos.DrawWireCube(bl + new Vector3(c * cellSpacing.x, r * cellSpacing.y, 0f),
                    gizmoCellSize * 0.95f * Vector3.one);
    }
}
