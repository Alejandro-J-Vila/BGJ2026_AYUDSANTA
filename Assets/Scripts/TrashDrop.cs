using UnityEngine;

public class TrashDrop : MonoBehaviour
{
    public GameObject trashPrefab; // Reference to the trash prefab to be dropped
    private float minDropTime = 0.3f;
    private float maxDropTime = 2.5f;

    void Start()
    {
        float randomDropTime = Random.Range(minDropTime, maxDropTime);
        Invoke("DropTrash", randomDropTime);
    }

    private void DropTrash()
    {
        Instantiate(trashPrefab, transform.position, Quaternion.identity);
    }
}
