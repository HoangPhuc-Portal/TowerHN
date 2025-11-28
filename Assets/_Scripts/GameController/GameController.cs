using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems; // đặt ở đầu file
using UnityEngine.UI;

public class GameController : Singleton<GameController>
{


    public Stack<Transform> towerA = new Stack<Transform>();
    public Stack<Transform> towerB = new Stack<Transform>();
    public Stack<Transform> towerC = new Stack<Transform>();

    public Stack<Transform>[] towers = new Stack<Transform>[3];

    public Transform tower;
    public Transform towerAPosition;
    public Transform towerBPosition;
    public Transform towerCPosition;

    private Vector3 previousPositionDisk;

    public Vector3[] towerPositions = new Vector3[3];
    public Transform[] towerTransforms; // ← MẢNG CHỨA 3 CỌC A, B, C
    public int[] towerDiskCounts = new int[3];

    public GameObject panelYouWin;
    public GameObject _panelYouWin;

    private int previousTowerIndex;


    private bool sceneLoadedSubscribed = false;

    public bool isPaused = false;
    private bool isMoveValid = true;

    string nameTower;
    string zone;
    int countClick;// =0;
    //luu disk hien dang duoc bay len
    public Transform currentDisk;



    
    

    //lay ra rigidbody cua disk va sau khi bay len thi cai dat cho khong con chiu
    //tac dong cua trong luc nua
    public Rigidbody rb;

    private float lastClickTime = 0f;
    private float clickCooldown = 0.01f; // 150ms
    private bool isDiskMoving = false;
    protected override void Awake()
    {
        base.Awake();
        countClick = 0;
        if (!sceneLoadedSubscribed)
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
            sceneLoadedSubscribed = true;
        }
        //SceneManager.sceneLoaded += OnSceneLoaded;
    }
    // Start is called before the first frame update
    void Start()
    {

        towerAPosition = tower.transform.GetChild(0);
        towerBPosition = tower.transform.GetChild(1);
        towerCPosition = tower.transform.GetChild(2);

        towerPositions[0] = towerAPosition.position;
        towerPositions[1] = towerBPosition.position;
        towerPositions[2] = towerCPosition.position;


        towers[0] = towerA;
        towers[1] = towerB;
        towers[2] = towerC;

    }

    // Update is called once per frame
    void Update()
    {
        if (isPaused) return;

        if (countClick == 2)
        {
            countClick = 0;
        } 

        if (Input.GetMouseButtonDown(0))
        {
            if (IsClickOnUI())
            {
                Debug.Log("Cham vao UI");
                return;
            }
            //if (EventSystem.current.IsPointerOverGameObject())
            //{
            //    Debug.Log("Cham vao UI");
            //}
            if (isDiskMoving)
                return;  // ❗ KHÓA CLICK TRONG KHI ĐĨA ĐANG DI CHUYỂN

            // Nếu nhấn quá nhanh → bỏ qua
            if (Time.time - lastClickTime < clickCooldown)
                return;

            // Cập nhật thời gian click hợp lệ cuối cùng
            lastClickTime = Time.time;

            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
           
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit))
            {
                if(hit.collider.CompareTag("ZoneTowerA") || hit.collider.CompareTag("ZoneTowerB")
                    || hit.collider.CompareTag("ZoneTowerC"))
                {
                    //Debug.Log("Ban da Click vao vung : "+hit.collider.name);
                    nameTower = hit.collider.name;

                    //dem so lan click vao cac Tower
                    //neu nhu =1 thi la cho dia bay len
                    //neu  nhu =2 thi cho dia bay sang vi tri cua Tower do va ha xuong
                    countClick++;
                    //Debug.Log("So lan ban cham vao man hinh la: " + countClick);
                    //countClick == 1
                    if (countClick==1)
                    {
                        
                        FlyVertical(); //bay len
                        return;
                    }
                    //countClick == 2
                    if (countClick==2)
                    {
                        if (currentDisk)
                        {
                            StartCoroutine(MoveDiskSequence());
                            return;
                            //FlyHorizontally(); // bay ngang

                            //FlyDown();//bay xuong

                        }   
                    }
                }
            }
        }
    }

    IEnumerator MoveDiskSequence()
    {
        isMoveValid = true; // mặc định hợp lệ trước
        // 1. Bay ngang
        FlyHorizontally();

        // 2. Chờ 2 giây
        yield return new WaitForSeconds(0.4f);
        // ⛔ nếu sai thì KHÔNG FLY DOWN
        if (!isMoveValid)
            yield break;
        // 3. Bay xuống
        FlyDown();
    }
    //SceneManager.sceneLoaded là một sự kiện(event) của Unity.
    //Nó được kích hoạt mỗi khi Unity load xong một scene mới.
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "GamePlay" || scene.name == "InstructionScene")
        {

            //FIX LỖI LỆCH VỊ TRÍ ĐĨA KHI CHUYỂN SCENE
            // Tìm lại 3 cọc trong scene mới
            towerTransforms = GameObject.FindGameObjectsWithTag("Pole")
                .OrderBy(t => t.name)
                .Select(t => t.transform)
                .ToArray();

            if (towerTransforms.Length == 3)
            {
                towerAPosition = towerTransforms[0];
                towerBPosition = towerTransforms[1];
                towerCPosition = towerTransforms[2];

                towerPositions[0] = towerAPosition.position;
                towerPositions[1] = towerBPosition.position;
                towerPositions[2] = towerCPosition.position;

                //Debug.Log("Cập nhật towerPositions thành công!");
            }

            //else
            //{
            //    Debug.LogError("Không tìm đủ 3 cọc trong scene " + scene.name);
            //}
        }
        // ------------------------------------------------

        if (scene.name == "GamePlay")
        {
           
            countClick = 0; ///FIX click 2 lan 
            ResetTowers(); // sau khi choi xong mot man thi reset lai toan bo du lieu trong coc
                           // de khong xay ra tinh trang khi ma chua choi thang van hien you win
            currentDisk = null;
            rb = null;
        }
        FindPanelWin();   // luôn gán lại panel khi load scene mới
        countClick = 0;
    

    }

    bool IsClickOnUI()
    {
        PointerEventData pointerData = new PointerEventData(EventSystem.current);
        pointerData.position = Input.mousePosition;

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointerData, results);

        foreach (RaycastResult result in results)
        {
            // result.gameObject.GetComponent<SomeUIPanel>() != null
            // Chỉ chặn các Button hoặc Panel cụ thể
            if (result.gameObject.GetComponent<Button>() != null )
            {
                return true;
            }
        }

        return false;
    }
    private void FindPanelWin()
    {
        var canvas = GameObject.Find("Canvas");
        if (canvas != null)
        {
            panelYouWin = canvas.transform.Find("PanelYouWin")?.gameObject;
            _panelYouWin = panelYouWin;
        }
    }
  

    //bay len
    private void FlyVertical()
    {
        //if (currentDisk != null) return; // ❌ chặn click khi đã có đĩa đang bay
        //isDiskMoving = true;
        AudioManager.Instance.PlayMoveSound();
        if (nameTower== "ZoneTowerA" && towers[0].Count!=0)
        {
            previousTowerIndex = 0;

            Transform disk = towers[0].Pop();

            previousPositionDisk = disk.position;

            currentDisk = disk;
            rb = disk.GetComponent<Rigidbody>();
            //this.SetGravity(false);
            Vector3 targetPos = new Vector3(disk.position.x, 11.04f, disk.position.z);
            StartCoroutine(MoveDiskUp(disk, targetPos));
        }
        else if(nameTower== "ZoneTowerB" && towers[1].Count!=0)
        {

            previousTowerIndex = 1;

            Transform disk = towers[1].Pop();

            previousPositionDisk = disk.position;

            currentDisk = disk;
            rb = disk.GetComponent<Rigidbody>();
            //this.SetGravity(false);
            Vector3 targetPos = new Vector3(disk.position.x, 11.04f, disk.position.z);
            StartCoroutine(MoveDiskUp(disk, targetPos));
        }
        else if (nameTower == "ZoneTowerC" && towers[2].Count!=0)
        {
            previousTowerIndex = 2;

            Transform disk = towers[2].Pop();

            previousPositionDisk = disk.position;

            currentDisk = disk;
            rb = disk.GetComponent<Rigidbody>();
            //this.SetGravity(false);
            Vector3 targetPos = new Vector3(disk.position.x, 11.04f, disk.position.z);
            StartCoroutine(MoveDiskUp(disk, targetPos));
        }
    }
    //Bay Ngang
    private void FlyHorizontally()
    {
        isDiskMoving = true;

        AudioManager.Instance.PlayMoveSound();
        int targetIndex = -1;
        if (nameTower == "ZoneTowerA" )
        {
            targetIndex = 0;
            if (!CanPlace(targetIndex))
            {
                isDiskMoving = false; // 🔓 mở khóa ngay khi trả đĩa về
                isMoveValid = false; // ❗ thông báo là nước đi sai
                towers[previousTowerIndex].Push(currentDisk);

                Vector3 targetPos = previousPositionDisk;
                StartCoroutine(MoveDiskUp(currentDisk, targetPos));

                countClick = 0;
                return;
            }
            else
            {
                //towerAPosition.position.x
                Vector3 targetPos = new Vector3(towerPositions[0].x, 11.04f, towerPositions[0].z);

                zone = "ZoneTowerA";
                towers[0].Push(currentDisk); //neu nhu dieu kien dung thi push vao trong cot duoc roi
                StartCoroutine(MoveDiskUp(currentDisk, targetPos));

            }
        }
        else if (nameTower == "ZoneTowerB" )
        {
            targetIndex = 1;
            if (!CanPlace(targetIndex))
            {
                isDiskMoving = false; // 🔓 mở khóa ngay khi trả đĩa về
                isMoveValid = false; // ❗ thông báo là nước đi sai
                towers[previousTowerIndex].Push(currentDisk);

                Vector3 targetPos = previousPositionDisk;
                StartCoroutine(MoveDiskUp(currentDisk, targetPos));
                countClick = 0;
                return;
            }
            else
            {

                Vector3 targetPos = new Vector3(towerPositions[1].x, 11.04f, towerPositions[1].z);

                zone = "ZoneTowerB";

                towers[1].Push(currentDisk);
                StartCoroutine(MoveDiskUp(currentDisk, targetPos));
            }
        }
        else if (nameTower == "ZoneTowerC" )
        {
            targetIndex = 2;
            if (!CanPlace(targetIndex))
            {
                isDiskMoving = false; // 🔓 mở khóa ngay khi trả đĩa về
                isMoveValid = false; // ❗ thông báo là nước đi sai
                towers[previousTowerIndex].Push(currentDisk);

                Vector3 targetPos = previousPositionDisk;
                StartCoroutine(MoveDiskUp(currentDisk, targetPos));

                countClick = 0; // fix o day can xem lai
                return;
            }
            else
            {

                Vector3 targetPos = new Vector3(towerPositions[2].x, 11.04f, towerPositions[2].z);

                zone = "ZoneTowerC";


                towers[2].Push(currentDisk);
                StartCoroutine(MoveDiskUp(currentDisk, targetPos));
            }
        }
    }
    //bay xuong
    private void FlyDown()
    {
        AudioManager.Instance.PlayMoveSound();

        // lấy vị trí đỉnh cọc hiện tại
        int targetIndex = GetIndexByName(zone);
         // chỉnh theo chiều cao đĩa bạn
        float height = -4.68f + (towers[targetIndex].Count-1)*2.52f;
        Vector3 targetPos = new Vector3(
            towerPositions[targetIndex].x,
            height,
            towerPositions[targetIndex].z
        );
        //-1.075714
        StartCoroutine(MoveDiskUp(currentDisk, targetPos));

        // Khi đĩa bay xong → reset
        StartCoroutine(ResetDiskAfterLanding());

        if (towers[2].Count == GameManager.Instance.amountDisk)
        {
            AudioManager.Instance.YouWin();
            //SetGravity(true);
            this.Complete();
        }

    }

    IEnumerator ResetDiskAfterLanding()
    {
        yield return new WaitForSeconds(0.2f); // đợi đĩa hạ xong
        currentDisk = null;
        rb = null;
        countClick = 0;
        isDiskMoving = false; // 🔓 mở khóa click
        //StopAllCoroutines();
    }


    private int GetIndexByName(string zone)
    {
        if (zone == "ZoneTowerA") return 0;
        if (zone == "ZoneTowerB") return 1;
        if(zone =="ZoneTowerC") return 2;
        return -1;

    }


    private bool CanPlace(int towerIndex)
    {
        // Nếu cọc trống → OK
        if (towers[towerIndex].Count == 0)
            return true;

        Transform topDisk = towers[towerIndex].Peek();

        float cur = currentDisk.localScale.x;
        float top = topDisk.localScale.x;

        // Chỉ đặt nếu đĩa hiện tại nhỏ hơn đĩa đang trên cọc
        return cur < top;
    }


    IEnumerator MoveDiskUp(Transform disk, Vector3 target)
    {
        // Tốc độ di chuyển (có thể điều chỉnh)
        float speed =250f;
        // Vòng lặp này sẽ chạy trong mỗi khung hình
        //disk.position != target ||
        if (disk != null)
        {
            while (disk != null && disk.gameObject != null && Vector3.Distance(disk.transform.position, target) > 0.01f)
            {
                // Sử dụng Vector3.MoveTowards để di chuyển đĩa một đoạn nhỏ 
                // từ vị trí hiện tại (disk.position) đến đích (target)
                disk.position = Vector3.MoveTowards(
                    disk.position,
                    target,
                    speed * Time.deltaTime // Nhân với Time.deltaTime để tốc độ di chuyển độc lập với FPS
                );

                // Chờ đến khung hình tiếp theo
                yield return null;
            }
        }
    }
    //private void SetGravity(bool state)
    //{
    //    if(rb!=null)
    //        rb.useGravity = state;
    //}
    private void ResetTowers()
    {
        towerA.Clear();
        towerB.Clear();
        towerC.Clear();

        towers[0] = towerA;
        towers[1] = towerB;
        towers[2] = towerC;
    }
    private void Complete()
    {
        //khi ma thang man nay thi mo khoa man khac
        //GameManager.Instance.CurrentLevel += 1;

        int next = GameManager.Instance.CurrentLevel + 1;
        GameManager.Instance.UnlockLevel(next);

        if (_panelYouWin != null)
        {

            _panelYouWin.SetActive(true);
           
        }
        else
            //Mai fix loi tai day 
            Debug.LogWarning("panelYouWin b? null ho?c ?ã b? Destroy!");
    }


    
}
