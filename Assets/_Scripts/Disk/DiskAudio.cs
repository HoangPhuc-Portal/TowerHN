using UnityEngine;

public class DiskAudio : MonoBehaviour
{
    private bool canPlay = true;

    private void OnCollisionEnter(Collision collision)
    {
        if (!canPlay) return;

        if (collision.collider.CompareTag("Disk"))
        {
            AudioManager.Instance.PlayHitSound();

            // ch?ng spam âm thanh khi r?i t? ?? cao l?n
            canPlay = false;
            Invoke(nameof(ResetPlay), 0.1f);
        }
        //if (collision.collider.CompareTag("Tower_A") || collision.collider.CompareTag("Tower_B")
        //    || collision.collider.CompareTag("Tower_C"))
        //{
        //    AudioManager.Instance.PlayHitSound();
        //}
    }

    private void ResetPlay()
    {
        canPlay = true;
    }
}
