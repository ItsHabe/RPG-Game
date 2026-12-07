using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private BoardManager m_Board;
    private Vector2Int m_CellPosition;
    private bool m_IsGameOver;

    public Vector2Int Cell => m_CellPosition;

    public int BaseStrength = 1;
    public int BaseDefense = 0;

    public int Strength { get; private set; }
    public int Defense { get; private set; }

    private Animator m_Animator;

    public float MoveSpeed = 5.0f;
    private bool m_IsMoving;

    private void Awake()
    {
        m_Animator = GetComponent<Animator>();
    }

    public void Init()
    {
        m_IsGameOver = false;
        ResetStats();
        SetMovingState(false);
    }

    public void ResetStats()
    {
        Strength = BaseStrength;
        Defense = BaseDefense;
    }

    public void AddStrength(int amount)
    {
        Strength += amount;
        GameManager.Instance.UpdateStatsUI();
    }

    public void AddDefense(int amount)
    {
        Defense += amount;
        GameManager.Instance.UpdateStatsUI();
    }

    public void GameOver()
    {
        m_IsGameOver = true;
    }

    public void Attack()
    {
        m_Animator.SetTrigger("Attack");
    }

    public void TakeDamage()
    {
        m_Animator.SetTrigger("Damage");
    }

    private void SetMovingState(bool moving)
    {
        m_IsMoving = moving;
        if (m_Animator != null)
        {
            m_Animator.SetBool("Moving", m_IsMoving);
        }
    }

    public void Spawn(BoardManager boardManager, Vector2Int cell)
    {
        m_Board = boardManager;
        MoveTo(cell, true);
    }

    public void MoveTo(Vector2Int cell, bool immediate)
    {
        m_CellPosition = cell;
        Vector3 worldTarget = m_Board.CellToWorld(m_CellPosition);

        if (immediate)
        {
            SetMovingState(false);
            transform.position = worldTarget;
        }
        else
        {
            SetMovingState(true);
            GameManager.Instance.ObjectMover.MoveObject(
                transform,
                worldTarget,
                MoveSpeed,
                () =>
                {
                    SetMovingState(false);
                    var cellData = m_Board.GetCellData(m_CellPosition);
                    if (cellData != null && cellData.ContainedObject != null)
                    {
                        cellData.ContainedObject.PlayerEntered();
                    }
                }
            );
        }
    }

    private void Update()
    {
        if (m_IsGameOver)
        {
            if (Keyboard.current.enterKey.wasPressedThisFrame)
            {
                GameManager.Instance.StartNewGame();
            }

            return;
        }

        if (GameManager.Instance.IsGameplayBlocked)
        {
            return;
        }

        if (m_IsMoving || GameManager.Instance.ObjectMover.IsMoving)
        {
            return;
        }

        Vector2Int newCellTarget = m_CellPosition;
        bool hasMoved = false;

        if (Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            newCellTarget.y += 1;
            hasMoved = true;
        }
        else if (Keyboard.current.downArrowKey.wasPressedThisFrame)
        {
            newCellTarget.y -= 1;
            hasMoved = true;
        }
        else if (Keyboard.current.rightArrowKey.wasPressedThisFrame)
        {
            newCellTarget.x += 1;
            hasMoved = true;
        }
        else if (Keyboard.current.leftArrowKey.wasPressedThisFrame)
        {
            newCellTarget.x -= 1;
            hasMoved = true;
        }
        else if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            GameManager.Instance.TurnManager.Tick();
            return;
        }

        if (hasMoved)
        {
            BoardManager.CellData cellData = m_Board.GetCellData(newCellTarget);

            if (cellData != null && cellData.Passable)
            {
                GameManager.Instance.TurnManager.Tick();

                if (cellData.ContainedObject == null)
                {
                    GameManager.Instance.PlayWalkSound();
                    MoveTo(newCellTarget, false);
                }
                else if (cellData.ContainedObject.PlayerWantsToEnter())
                {
                    GameManager.Instance.PlayWalkSound();
                    MoveTo(newCellTarget, false);
                }
            }
        }
    }
}