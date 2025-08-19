using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControllerX : MonoBehaviour
{
	[SerializeField] float speed = 10.0f;
	[SerializeField] float rotationSpeed;

	// Update is called once per frame
	void Update()
	{

		// move the plane forward at a constant rate
		transform.Translate(Vector3.forward * speed * Time.deltaTime);

		// tilt the plane up/down based on up/down arrow keys
		if (Keyboard.current.wKey.isPressed)
		{
			transform.Rotate(Vector3.right * rotationSpeed * Time.deltaTime);
		}
		else if (Keyboard.current.sKey.isPressed)
		{
			transform.Rotate(Vector3.right * -rotationSpeed * Time.deltaTime);
		}

	}
}
