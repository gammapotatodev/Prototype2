using UnityEngine;

public class FollowPlayerX : MonoBehaviour
{
  [SerializeField] GameObject plane;

  private Vector3 offset = new Vector3(25,0,0);

  // Update is called once per frame
  void LateUpdate()
  {
    transform.position = plane.transform.position + offset;
  }

}
