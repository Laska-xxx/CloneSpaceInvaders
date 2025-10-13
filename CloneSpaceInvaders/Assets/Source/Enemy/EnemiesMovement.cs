using UnityEngine;
using DG.Tweening;
using System.Collections;

public class EnemiesMovement : MonoBehaviour
{
    [SerializeField] private float rightPos;
    [SerializeField] private float timeForMove;
    [SerializeField] private float offsetY;

    private void Awake()
    {
        MoveX();
        StartCoroutine(MoveY());
    }

    private void MoveX()
    {
        gameObject.transform.DOMoveX(rightPos, timeForMove).SetEase(Ease.Linear).SetLoops(-1, LoopType.Yoyo);
    }

    private IEnumerator MoveY()
    {
        while (true)
        {
            yield return new WaitForSeconds(timeForMove);
            transform.position = new Vector3(transform.position.x, transform.position.y - offsetY, transform.position.z);
        }
    }
}
