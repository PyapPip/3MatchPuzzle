using UnityEngine;

public class BlockMove : MonoBehaviour
{
    private int   moveFrame = 0;                // 이동하는 데 걸리는 프레임
    private float nowFrame = 0.0f;              // 현재 프레임
    private Vector3 startPos;
    private Vector3 targetPos;

    private float fallSpeed = 0.0f;

    //fadeIn을 위한 변수
    private Color blockColor;
    private float fadeInDelay = 0.04f;          //페이드 연출을 몇 초 뒤에 시작할 것인지
    private float fadeInDuration = 0.25f;       //페이드 인 연출에 걸릴 시간

    private BlockAnimState animState = BlockAnimState.Idle; 

    public enum BlockAnimState
    {
        Idle,
        Swap,
        Snapback,
        Fall,
        Destroy,
        FadeIn
    }

    // Update is called once per frame
    void Update()
    {
        if (animState == BlockAnimState.Idle) 
            return;

        switch (animState)
        {
            case BlockAnimState.Swap:
                {
                    Swaping();
                    return;
                }
            case BlockAnimState.Snapback:
                {
                    Snapback();
                    return;
                }
            case BlockAnimState.Fall:
                {
                    Fall();
                    return;
                }
            case BlockAnimState.Destroy:
                {
                    Destroy();
                    return;
                }
            case BlockAnimState.FadeIn:
                {
                    FadeIn();
                    return;
                }

        }
    }

    /// <summary>
    /// 0.idle  1.swap  2.snapback  3.fall  4.destroy  5.fadeIn(not use this function)
    /// </summary> 
    public void MovePlay(BlockAnimState _moveType, Vector2 _targetPos)
    {
        if(_moveType == BlockAnimState.Swap)
        { moveFrame = 16; }

        else if (_moveType == BlockAnimState.Snapback)
        { moveFrame = 24; }

        else
        { moveFrame = 0; }

        startPos = transform.position;
        targetPos = new Vector3(_targetPos[0], _targetPos[1]);
        animState = _moveType;
    }

    public void PlayFadeIn()
    {
        blockColor = GetComponent<SpriteRenderer>().color;

        blockColor.a = 0;
        animState = BlockAnimState.FadeIn;

        transform.position = new Vector2 (GetComponent<Block>().boardPos.x, -GetComponent<Block>().boardPos.y);
    }

    private void Swaping()
    {
        if (nowFrame < moveFrame)
        {
            transform.position = Vector3.Lerp(startPos, targetPos, 1.0f / moveFrame * nowFrame);
            nowFrame++;
            return;
        }

        //Debug.Log(nowFrame);

        // 마지막 위치 보정
        transform.position = targetPos;
        animState = BlockAnimState.Idle;
        nowFrame = 0.0f;
        CallMoveEnd();
        return;
    }

    private void Snapback()
    {
        if (nowFrame < moveFrame)
        {
            if (nowFrame * 2 <= moveFrame)
            {
                transform.position = Vector3.Lerp(startPos, targetPos, 2.0f / moveFrame * nowFrame);
            }
            else
            {
                transform.position = Vector3.Lerp(targetPos, startPos, 2.0f / moveFrame * (nowFrame - moveFrame / 2));
            }

            nowFrame++;
            return;
        }
        
        //Debug.Log(nowFrame);

        transform.position = startPos;
        animState = BlockAnimState.Idle;
        nowFrame = 0.0f;
        CallMoveEnd();
        return;
    }

    private void Fall()
    {
        if(this.transform.position != targetPos)
        {
            fallSpeed += 1;
              
            if (fallSpeed > 15)
            {
                fallSpeed = 15;
            }
            transform.position = Vector3.MoveTowards(transform.position, targetPos, Time.deltaTime * fallSpeed);
            return;
        }

        animState = BlockAnimState.Idle;
        fallSpeed = 0;
        GetComponent<Block>().fall = 0;
        CallMoveEnd();
        return;
    }

    private void Destroy()
    {
        if(this.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("Block_Destroy"))
        {
            return;     
        }       
        this.GetComponent<Animator>().Play("Block_Destroy");
    }

    private void FadeIn()
    {
        if (fadeInDelay - Time.deltaTime > 0.0f)
        {
            fadeInDelay -= Time.deltaTime;
            return;
        }

        if (blockColor.a + (Time.deltaTime / fadeInDuration) < 1.0f)
        {
            blockColor.a += (Time.deltaTime / fadeInDuration);
            return;
        }

        blockColor.a = 1;
        CallMoveEnd();
        return;
    }


    //블럭 애니매이션이 끝났을때 호출하기 위한 함수. 애니메이션 이벤트에도 사용.
    private void CallMoveEnd()
    {
        GetComponentInParent<BlockManager>().BlockMoveEnd();
    }
}