using UnityEngine;

public class Danger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Enemy"))
        {
           GameManager.Instance.PlayOneShot(ref GameManager.Instance.dispatchWarning, GameManager.Instance.dispatchWarningEvent, this.gameObject);
        }
    }
}
