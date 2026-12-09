using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 0.wait 1.select 2.move 3.destroy 4.respawn 5.fall 6.check
/// </summary>

public enum GameState
{  
    wait,
    select,
    trySwap,
    destroy,
    settle,
    check,
    reArrange,
    debug
}

public class GameManager : MonoBehaviour
{
    [SerializeField] private MouseManager mouseManager;
    [SerializeField] private BlockManager blockManager;
    [SerializeField] private BoardManager boardManager;
    [SerializeField] private FXManager    fxManager;

    [SerializeField] private GameState gameState;

    private Vector2Int SelectBlockPos = new Vector2Int(-1, -1);      //초기값
    private Vector2Int Diff = new Vector2Int(0, 0);
    private bool isMatched;

    /// <summary>
    ///  wait, select, trySwap, destroy, settle, check, reArrange?
    /// </summary>
    public void ChangeGameState(GameState _state)
    {
        gameState = _state;
        Debug.Log(gameState);

        switch (gameState)
        {
            case GameState.wait:
                {
                    CycleEndInit();
                    boardManager.BoardData.GetLength(0);
                    break;
                }
            case GameState.destroy:
                {
                    boardManager.ResolveMatchedBlock();
                    break;
                }
            case GameState.settle:
                {
                    /*디버그용
                    {
                        ChangeGameState(GameState.debug);

                        for (int i = 0; i < fallBlockList.Count; i++)
                        {
                            Block block = fallBlockList[i].GetComponent<Block>();
                            if (boardManager.BoardData[block.boardPos.y, block.boardPos.x] == null)
                            {
                                Debug.Log("Pos" + block.boardPos + " BlockSpecies:" + block.species + " BoardData:null");
                            }
                            else
                            {
                                Debug.Log("Pos" + block.boardPos + " BlockSpecies:" + block.species + " BoardData:"
                                    + boardManager.BoardData[block.boardPos.y, block.boardPos.x].GetComponent<Block>().species);
                            }
                        }
                        break;
                    }
                    //*/

                    List<GameObject> fallBlockList = boardManager.BlockReSpawn();
                    blockManager.PlayFall(fallBlockList);
                    break;
                }
            case GameState.check:
                {
                    if (boardManager.NowBoardCheck())
                    {
                        ChangeGameState(GameState.destroy);
                        break;
                    }

                    if (boardManager.DeadBoardCheck())
                    {
                        ChangeGameState(GameState.reArrange);
                        break;
                    }

                    ChangeGameState(GameState.wait);
                    break;
                }
            case GameState.reArrange:
                {
                    boardManager.ReArrangeBoardAsync();
                    break;
                }

            case GameState.debug:
                {
                    break;
                }
        }
    }

    public void OnClick(Vector2Int _pos)
    {
        if (gameState != GameState.wait && gameState != GameState.select)
        {
            Debug.Log("OnClick 예외");
            return;
        }

        switch (gameState)
        {
            case GameState.wait:
                {
                    SelectBlockPos = _pos;
                    ChangeGameState(GameState.select);
                    return;
                }
            case GameState.select:
                {
                    Diff = _pos - SelectBlockPos;

                    //인접한 블럭 클릭 시
                    if (Mathf.Abs(Diff.x) + Mathf.Abs(Diff.y) == 1)
                    {
                        GetMatchResult(boardManager.TrySwap(SelectBlockPos, Diff));
                    }

                    //먼 거리 -> 재 선택
                    else if (Mathf.Abs(Diff.x) + Mathf.Abs(Diff.y) > 1)
                    {
                        SelectBlockPos = _pos;
                    }

                    //같은 칸 선택 -> 선택 취소
                    else
                    {
                        SelectBlockPos = new Vector2Int(-1, -1);
                        ChangeGameState(GameState.wait);
                    }

                    return;
                }
        }
    }

    //수정 진행중
    public void GetMatchResult(bool _result)
    {
        ChangeGameState(GameState.trySwap);
        isMatched = _result;

        GameObject block1  = boardManager.GetBlock(SelectBlockPos);
        GameObject block2  = boardManager.GetBlock(SelectBlockPos + Diff);

        if (isMatched)
        {
            boardManager.BlockSwap(SelectBlockPos, block2.GetComponent<Block>().boardPos);
            blockManager.PlaySwap(block1, block2);
        }
        else
        {
            blockManager.PlaySnapBack(block1, block2);
        }
    }

    public void MoveEnd()
    {
        if(gameState == GameState.trySwap)
        {
            if (isMatched)
            {
                ChangeGameState(GameState.destroy);
            }
            else
            {
                ChangeGameState(GameState.select);
            }
        }

        else if(gameState == GameState.destroy)
        {
            boardManager.DestroyMatchedBlock();
            ChangeGameState(GameState.settle);
        }

        else if (gameState == GameState.settle)
        {
            ChangeGameState(GameState.check);
        }

        else if (gameState == GameState.reArrange)
        {
            ChangeGameState(GameState.check);
        }
    }

    public void CycleEndInit()
    {
        Diff = new Vector2Int(0, 0);
        SelectBlockPos = new Vector2Int(-1, -1);
        isMatched = false;
        boardManager.InitBoard();
        fxManager.countActiveEffect = 0;
    }

    public void GameSet()
    {
        for (int fxCount = 0; fxCount < 10; fxCount++)
        {
            fxManager.CreateMatchEffect();
        }

        boardManager.CreateMap(boardManager.levelData);
    }

    private void Awake()
    {
        Application.targetFrameRate = 60;
    }

    private void Start()
    {
        GameSet();
        ChangeGameState(GameState.wait);
    }
}