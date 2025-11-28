using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DiskManager : Singleton<DiskManager>
{
    private int sizeSpawn;
    public GameObject donut;
    private void Start()
    {
        // N?u ?ang ? ch? ?? ch?i Level ? Spawn t? ??ng
        if (GameManager.Instance.CurrentMode ==GameManager.PlayMode.NormalLevel)
        {
            sizeSpawn = GameManager.Instance.amountDisk;
            StartCoroutine(DelaySpawn());
        }
       
    }
    IEnumerator DelaySpawn()
    {
        yield return null;   // Ch? 1 frame ? GameController Awake xong
        sizeSpawn = GameManager.Instance.amountDisk;
        //ClearAllDisks();
        SpawnDisk();
    }
    public void SpawnDisk()
    {
        if (donut != null)
        {
            sizeSpawn = GameManager.Instance.amountDisk;
            //Debug.Log("SpawnDisk da duoc goi – sizeSpawn = " + sizeSpawn); 
            for (int i = sizeSpawn; i >0; i--)
            {
                GameObject disk = Instantiate(donut, new Vector3(0.5f, 2, 1.279999f), Quaternion.identity);
                disk.transform.position = new Vector3(36.86f, 6.93f - i, 47.87f);


                //float scale = Mathf.Abs( 2f - (0.19f * i));
                float scale = 5f * i;
                //(sizeSpawn-i)
                disk.name = "Disk_"+i.ToString();
                disk.transform.localScale = new Vector3(scale + disk.transform.localScale.x, disk.transform.localScale.y
                    , scale + disk.transform.localScale.z);

                //disk.transform.localScale = new Vector3(scale* disk.transform.localScale.x-20,
                //    scale * disk.transform.localScale.y/1.8f, scale* disk.transform.localScale.z-20);
                float height = -4.68f + (GameController.Instance.towers[0].Count) * 2.52f;
                Vector3 targetPos = new Vector3(
                    GameController.Instance.towerPositions[0].x,
                    height,
                    GameController.Instance.towerPositions[0].z
        );
                //-1.075714
                StartCoroutine(MoveDiskUp(disk.transform, targetPos));
                GameController.Instance.towers[0].Push(disk.transform);
            }
        }
    }

    IEnumerator MoveDiskUp(Transform disk, Vector3 target)
    {
        // T?c ?? di chuy?n (có th? ?i?u ch?nh)
        float speed = 100f;
        // Vòng l?p này s? ch?y trong m?i khung hình
        //disk.position != target ||
        if (disk != null)
        {
            while (disk != null && disk.gameObject != null && Vector3.Distance(disk.transform.position, target) > 0.01f)
            {
                // S? d?ng Vector3.MoveTowards ?? di chuy?n ??a m?t ?o?n nh? 
                // t? v? trí hi?n t?i (disk.position) ??n ?ích (target)
                disk.position = Vector3.MoveTowards(
                    disk.position,
                    target,
                    speed * Time.deltaTime // Nhân v?i Time.deltaTime ?? t?c ?? di chuy?n ??c l?p v?i FPS
                );

                // Ch? ??n khung hình ti?p theo
                yield return null;
            }
        }
    }
    // Hàm clear hoàn ch?nh
    public void ClearAllDisks()
    {
        // Xoá ??i t??ng trong tower A
        foreach (Transform t in GameController.Instance.towers[0])
            if (t != null) Destroy(t.gameObject);

        // Xoá ??i t??ng trong tower B
        foreach (Transform t in GameController.Instance.towers[1])
            if (t != null) Destroy(t.gameObject);

        // Xoá ??i t??ng trong tower C
        foreach (Transform t in GameController.Instance.towers[2])
            if (t != null) Destroy(t.gameObject);

        // Clear stack
        GameController.Instance.towers[0].Clear();
        GameController.Instance.towers[1].Clear();
        GameController.Instance.towers[2].Clear();
    }
}
