using UnityEngine;

public class cUBEsCRIPT : MonoBehaviour
{
void OnCollisionEnter( Collision collision )
{
 if ( collision.gameObject.tag == "Player")
 {
Destroy(gameObject);
 }
}
}
