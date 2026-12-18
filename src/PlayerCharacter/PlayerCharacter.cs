using UnityEngine;

public class PlayerCharacter : MonoBehaviour
{
    [SerializeField] private GameObject startingBodyPrefab;

    private IPossessableBody possessableBody;

    void Start()
    {
        GameObject bodyObject = Instantiate(startingBodyPrefab, transform.position, Quaternion.identity);
        Possess(bodyObject.GetComponent<IPossessableBody>());
    }

    public void Possess(IPossessableBody body)
    {
        possessableBody?.Release();
        possessableBody = body;
        possessableBody.Possess();
    }
}