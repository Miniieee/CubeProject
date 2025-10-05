using UnityEngine;

public class script : MonoBehaviour
{
   [SerializeField] private float myfloat;
   void FixedUpdate()
   {
      float h=Input.GetAxis("Horizontal");
      float v=Input.GetAxis("Vertical");
      Vector3 force=new Vector3(h,0,v)*myfloat;
      GetComponent<Rigidbody>().AddForce(force);
   }
}
