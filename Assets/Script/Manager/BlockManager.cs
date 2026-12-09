using System.Collections.Generic;
using UnityEngine;

public class BlockManager : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;

    public GameObject[] Shapes = new GameObject[5]; //5가지 종류의 블럭을 담아둔 배열

    [SerializeField] public int moveBlockCount;

    public GameObject CreateBlock(int _shapes, int _x, int _y)
    {
        GameObject instance = Instantiate(Shapes[_shapes], this.transform);
        instance.GetComponent<Block>().boardPos = new Vector2Int(_x, _y);
        instance.GetComponent<Block>().species = _shapes;
        instance.transform.position = new Vector2(_x, -_y);

        return instance;
    }

    //좌표 지정을 위해 오버라이딩한 함수
    public GameObject CreateBlock(int _shapes, Vector2Int _boardPos, int _fall, Vector2 _position)
    {
        GameObject instance = Instantiate(Shapes[_shapes], this.transform);
        instance.GetComponent<Block>().boardPos = _boardPos;
        instance.GetComponent<Block>().species = _shapes;
        instance.GetComponent<Block>().fall = _fall;
        instance.transform.position = _position;
                        
        return instance;
    }

    public void PlaySwap(GameObject _block1, GameObject _block2)
    {
        moveBlockCount = 2;

        (_block1.GetComponent<Block>().boardPos, _block2.GetComponent<Block>().boardPos) =
            (_block2.GetComponent<Block>().boardPos, _block1.GetComponent<Block>().boardPos);

        _block1.GetComponent<BlockMove>().MovePlay(BlockMove.BlockAnimState.Swap, _block2.transform.position);
        _block2.GetComponent<BlockMove>().MovePlay(BlockMove.BlockAnimState.Swap, _block1.transform.position);
    }

    public void PlaySnapBack(GameObject _block1, GameObject _block2)
    {
        moveBlockCount = 2;
        _block1.GetComponent<BlockMove>().MovePlay(BlockMove.BlockAnimState.Snapback, _block2.transform.position);
        _block2.GetComponent<BlockMove>().MovePlay(BlockMove.BlockAnimState.Snapback, _block1.transform.position);
    }

    public void PlayFall(List<GameObject> _fallBlockList)
    {
        moveBlockCount = _fallBlockList.Count;

        for (int i = 0; i < _fallBlockList.Count; i++)
        {
            Vector2 targetPos = _fallBlockList[i].GetComponent<Block>().boardPos;
            targetPos.y *= -1;
            _fallBlockList[i].GetComponent<BlockMove>().MovePlay(BlockMove.BlockAnimState.Fall, targetPos);
        }

    }

    public void PlayDestroy(GameObject _block)
    {
        moveBlockCount++;
        _block.GetComponent<BlockMove>().MovePlay(BlockMove.BlockAnimState.Destroy, _block.transform.position);
    }

    public void PlayReArrange(List<GameObject> _reArrangeBlockList)
    {
        moveBlockCount = _reArrangeBlockList.Count;

        for (int i = 0; i < _reArrangeBlockList.Count; i++)
        {
            _reArrangeBlockList[i].GetComponent<BlockMove>().PlayFadeIn();
        }
    }

    public void BlockMoveEnd()
    {
        if (moveBlockCount < 0)
        {
            Debug.Log("BlockMoveEnd 예외");
            return;
        }

        moveBlockCount--;
        Debug.Log(moveBlockCount);
        if (moveBlockCount == 0)
        {
            gameManager.MoveEnd();
        }
    }
}