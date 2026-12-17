using System;
using UnityEngine;

public class RollerBladeScript : MonoBehaviour
{
	private void Start()
	{
		this.animator = base.GetComponent<Animator>();
		this.controller = base.GetComponent<CharacterController>();
	}

	private void Update()
	{
		if (this.controller.isGrounded)
		{
			this.animator.SetFloat("Turn", UnityEngine.Input.GetAxis("Horizontal"));
			this.animator.SetFloat("SkateForward", UnityEngine.Input.GetAxis("Vertical"));
			this.animator.SetFloat("ForwardVelocity", this.forwardVelocity);
			if (UnityEngine.Input.GetAxis("Vertical") < 0f && Input.GetButton("Vertical"))
			{
				this.animator.SetBool("Brake", true);
			}
			else
			{
				this.animator.SetBool("Brake", false);
			}
			if (Input.GetButtonDown("Vertical") || this.forwardVelocity < this.speed)
			{
				if (UnityEngine.Input.GetAxis("Vertical") > 0f)
				{
					this.forwardVelocity += UnityEngine.Input.GetAxis("Vertical");
				}
				else if (UnityEngine.Input.GetAxis("Vertical") < 0f)
				{
					this.forwardVelocity += UnityEngine.Input.GetAxis("Vertical") * this.brakeSpeed;
				}
				if (this.forwardVelocity > this.speed)
				{
					this.forwardVelocity = this.speed;
				}
				if (this.forwardVelocity < 0f)
				{
					this.forwardVelocity = 0f;
				}
			}
			if (!Input.GetButtonDown("Vertical"))
			{
				this.forwardVelocity -= this.slowdownSpeed;
				if (this.forwardVelocity < 0f)
				{
					this.forwardVelocity = 0f;
				}
			}
			this.moveDirection = new Vector3(0f, 0f, this.forwardVelocity);
			this.moveDirection = base.transform.TransformDirection(this.moveDirection);
			this.controller.transform.Rotate(0f, UnityEngine.Input.GetAxis("Horizontal"), 0f);
			if (Input.GetButton("Jump"))
			{
				this.moveDirection.y = this.jumpSpeed;
			}
		}
		this.moveDirection.y = this.moveDirection.y - this.gravity * Time.deltaTime;
		this.controller.Move(this.moveDirection * Time.deltaTime);
	}

	private Animator animator;

	private CharacterController controller;

	public float speed = 6f;

	public float jumpSpeed = 8f;

	public float gravity = 20f;

	public float slowdownSpeed = 0.05f;

	public float brakeSpeed = 0.005f;

	public float forwardVelocity;

	private Vector3 moveDirection = Vector3.zero;
}
