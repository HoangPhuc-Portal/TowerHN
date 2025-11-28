using UnityEngine;
using System.Collections;

public class InstructionAutoPlay : MonoBehaviour
{
    private GameController gc;
    public float speedMultiplier = 1f;
    private Coroutine currentRoutine = null;   

    public Coroutine  StartAutoPlay()
    {
        gc = GameController.Instance;
        
        if (currentRoutine != null)
        {
            StopCoroutine(currentRoutine);
            currentRoutine = null;
        }
        currentRoutine = StartCoroutine(RunAuto());
        return currentRoutine;
    }
    //can xem lai cho nay 
    public void StopAutoPlay()
    {
        if (currentRoutine != null)
        {
            StopCoroutine(currentRoutine);
            currentRoutine = null;
        }
    }
    IEnumerator RunAuto()
    {
        int n = GameManager.Instance.amountDisk;

        yield return Hanoi(n, 0, 2, 1); // A B C

    }

    IEnumerator Hanoi(int n, int from, int to, int aux)
    {
        if (n == 1)
        {
            yield return MoveDisk(from, to);
            yield break;
        }

        yield return Hanoi(n - 1, from, aux, to);

        yield return MoveDisk(from, to);

        yield return Hanoi(n - 1, aux, to, from);
    }

    IEnumerator MoveDisk(int from, int to)
    {
        var stack = gc.towers[from];
        if (stack.Count == 0)
            yield break;

        Transform disk = stack.Pop();
        gc.currentDisk = disk;

        Rigidbody rb = disk.GetComponent<Rigidbody>();

        // lay vi tri cua coc from
        Vector3 fromPos = gc.towerPositions[from];

        // dua coc len dung vi tri y 
        disk.position = new Vector3(fromPos.x, disk.position.y, fromPos.z);

        //  ÂM BAY LÊN
        AudioManager.Instance.PlayMoveSound();


        // BAY LÊN
        Vector3 up = new Vector3(fromPos.x, 11f, fromPos.z);
        yield return MoveTo(disk, up);

        //lay vi tri cua coc duoc dia bay den
        Vector3 toPos = gc.towerPositions[to];

        // ÂM BAY NGANG
        AudioManager.Instance.PlayMoveSound();

        // BAY NGANG
        
        Vector3 hor = new Vector3(toPos.x, 11f, toPos.z);
        yield return MoveTo(disk, hor);

        // them dia vao coc to
        gc.towers[to].Push(disk);

        // Roi xuong
        float height = -4.68f + (gc.towers[to].Count - 1) * 2.52f;
        Vector3 targetPos = new Vector3(
            gc.towerPositions[to].x,
            height,
            gc.towerPositions[to].z
        );
        StartCoroutine(MoveTo(disk, targetPos));

        // am roi xuong
        AudioManager.Instance.PlayHitSound();

        //yield return new WaitForSeconds(0.5f);
        yield return new WaitForSeconds(0.2f/speedMultiplier);
    }

    IEnumerator MoveTo(Transform disk, Vector3 target)
    {
        float baseSpeed = 20f;
        float speed = baseSpeed * speedMultiplier;

        while (Vector3.Distance(disk.position, target) > 0.05f)
        {
            disk.position = Vector3.MoveTowards(disk.position, target, speed * Time.deltaTime);
            yield return null;
        }
    }
   
    public void SetSpeed(int x)
    {
        speedMultiplier = x;
        //Debug.Log("Speed set to: x" + x);
    }
    //nut speed
    public void ToggleSpeed(TMPro.TMP_Text buttonText)
    {
        
        if (speedMultiplier == 1f)
            speedMultiplier = 2f;
        else if (speedMultiplier == 2f)
            speedMultiplier = 4f;
        else
            speedMultiplier = 1f;

        //  text trên nút
        buttonText.text = "Speed x" + speedMultiplier;

        
    }

}
