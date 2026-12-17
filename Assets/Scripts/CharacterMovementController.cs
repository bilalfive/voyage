using System;
using UnityEngine;

public class CharacterMovementController : MonoBehaviour
{
	private void Start()
	{
		this.animator = base.GetComponent<Animator>();
		this.controller = base.GetComponent<CharacterController>();
	}

	private void Update()
	{
		base.transform.Rotate(0f, UnityEngine.Input.GetAxis("Mouse X"), 0f);
		this.Pistol();
		if (this.controller.isGrounded)
		{
			this.moveDirection = new Vector3(UnityEngine.Input.GetAxis("Horizontal"), 0f, UnityEngine.Input.GetAxis("Vertical"));
			this.movementSpeed = this.moveDirection;
			if (Input.GetButton("Sprint"))
			{
				this.speed = Mathf.Lerp(this.speed, this.runSpeed, Time.deltaTime * 2f);
			}
			else
			{
				this.speed = Mathf.Lerp(this.speed, this.walkspeed, Time.deltaTime * 2f);
			}
			this.movementSpeed *= this.speed;
			this.animator.SetFloat("MovementX", this.movementSpeed.x);
			this.animator.SetFloat("MovementZ", this.movementSpeed.z);
			this.moveDirection = base.transform.TransformDirection(this.moveDirection);
			this.moveDirection *= this.speed;
		}
		this.Jump();
		this.moveDirection.y = this.moveDirection.y - this.gravity * Time.deltaTime;
		this.controller.Move(this.moveDirection * Time.deltaTime);
	}

	private void Jump()
	{
		if (this.controller.isGrounded)
		{
			if (UnityEngine.Input.GetAxis("Horizontal") == 0f && this.animator.GetFloat("MovementZ") > 1.3f)
			{
				if (Input.GetButton("Jump"))
				{
					this.animator.SetBool("Jump", true);
				}
				if (this.animator.GetFloat("JumpCurve") == 1f)
				{
					this.moveDirection.y = this.jumpSpeed;
				}
			}
			else
			{
				this.animator.SetBool("Jump", false);
			}
		}
		if (this.animator.GetFloat("Curve") > 0.3f)
		{
			this.animator.SetBool("Jump", false);
		}
	}

	private void Pistol()
	{
		if (Input.GetButtonDown("Pistol"))
		{
			this.pistol = true;
		}
		else if (Input.GetButtonDown("Unarmed"))
		{
			this.pistol = false;
		}
		if (this.pistol)
		{
			if (this.animator.GetLayerWeight(1) < 0.999999f)
			{
				this.animator.SetLayerWeight(1, Mathf.Lerp(this.animator.GetLayerWeight(1), 1f, Time.deltaTime * 3f));
			}
		}
		else if (this.animator.GetLayerWeight(1) > 1E-06f)
		{
			this.animator.SetLayerWeight(1, Mathf.Lerp(this.animator.GetLayerWeight(1), 0f, Time.deltaTime * 3f));
		}
	}

	public float speed;

	public float walkspeed;

	public float runSpeed;

	public float jumpSpeed;

	public float gravity;

	public bool pistol;

	private Vector3 moveDirection = Vector3.zero;

	public Vector3 movementSpeed = Vector3.zero;

	private CharacterController controller;

	private Animator animator;
}
