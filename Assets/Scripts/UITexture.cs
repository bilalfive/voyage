using System;
using UnityEngine;

[AddComponentMenu("NGUI/UI/NGUI Texture")]
[ExecuteInEditMode]
public class UITexture : UIWidget
{
	public override Texture mainTexture
	{
		get
		{
			return this.mTexture;
		}
		set
		{
			if (this.mTexture != value)
			{
				base.RemoveFromPanel();
				this.mTexture = value;
				this.MarkAsChanged();
			}
		}
	}

	public override Material material
	{
		get
		{
			return this.mMat;
		}
		set
		{
			if (this.mMat != value)
			{
				base.RemoveFromPanel();
				this.mShader = null;
				this.mMat = value;
				this.mPMA = -1;
				this.MarkAsChanged();
			}
		}
	}

	public override Shader shader
	{
		get
		{
			if (this.mMat != null)
			{
				return this.mMat.shader;
			}
			if (this.mShader == null)
			{
				this.mShader = Shader.Find("Unlit/Transparent Colored");
			}
			return this.mShader;
		}
		set
		{
			if (this.mShader != value)
			{
				base.RemoveFromPanel();
				this.mShader = value;
				this.mPMA = -1;
				this.mMat = null;
				this.MarkAsChanged();
			}
		}
	}

	public UITexture.Flip flip
	{
		get
		{
			return this.mFlip;
		}
		set
		{
			if (this.mFlip != value)
			{
				this.mFlip = value;
				this.MarkAsChanged();
			}
		}
	}

	public bool premultipliedAlpha
	{
		get
		{
			if (this.mPMA == -1)
			{
				Material material = this.material;
				this.mPMA = ((!(material != null) || !(material.shader != null) || !material.shader.name.Contains("Premultiplied")) ? 0 : 1);
			}
			return this.mPMA == 1;
		}
	}

	public Rect uvRect
	{
		get
		{
			return this.mRect;
		}
		set
		{
			if (this.mRect != value)
			{
				this.mRect = value;
				this.MarkAsChanged();
			}
		}
	}

	public override Vector4 drawingDimensions
	{
		get
		{
			Vector2 pivotOffset = base.pivotOffset;
			float num = -pivotOffset.x * (float)this.mWidth;
			float num2 = -pivotOffset.y * (float)this.mHeight;
			float num3 = num + (float)this.mWidth;
			float num4 = num2 + (float)this.mHeight;
			Texture mainTexture = this.mainTexture;
			int num5 = (!(mainTexture != null)) ? this.mWidth : mainTexture.width;
			int num6 = (!(mainTexture != null)) ? this.mHeight : mainTexture.height;
			if ((num5 & 1) != 0)
			{
				num3 -= 1f / (float)num5 * (float)this.mWidth;
			}
			if ((num6 & 1) != 0)
			{
				num4 -= 1f / (float)num6 * (float)this.mHeight;
			}
			return new Vector4((this.mDrawRegion.x != 0f) ? Mathf.Lerp(num, num3, this.mDrawRegion.x) : num, (this.mDrawRegion.y != 0f) ? Mathf.Lerp(num2, num4, this.mDrawRegion.y) : num2, (this.mDrawRegion.z != 1f) ? Mathf.Lerp(num, num3, this.mDrawRegion.z) : num3, (this.mDrawRegion.w != 1f) ? Mathf.Lerp(num2, num4, this.mDrawRegion.w) : num4);
		}
	}

	public override void MakePixelPerfect()
	{
		Texture mainTexture = this.mainTexture;
		if (mainTexture != null)
		{
			int num = mainTexture.width;
			if ((num & 1) == 1)
			{
				num++;
			}
			int num2 = mainTexture.height;
			if ((num2 & 1) == 1)
			{
				num2++;
			}
			base.width = num;
			base.height = num2;
		}
		base.MakePixelPerfect();
	}

	public override void OnFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols)
	{
		Color color = base.color;
		color.a = this.finalAlpha;
		Color32 item = (!this.premultipliedAlpha) ? color : NGUITools.ApplyPMA(color);
		Vector4 drawingDimensions = this.drawingDimensions;
		verts.Add(new Vector3(drawingDimensions.x, drawingDimensions.y));
		verts.Add(new Vector3(drawingDimensions.x, drawingDimensions.w));
		verts.Add(new Vector3(drawingDimensions.z, drawingDimensions.w));
		verts.Add(new Vector3(drawingDimensions.z, drawingDimensions.y));
		if (this.mFlip == UITexture.Flip.Horizontally)
		{
			uvs.Add(new Vector2(this.mRect.xMax, this.mRect.yMin));
			uvs.Add(new Vector2(this.mRect.xMax, this.mRect.yMax));
			uvs.Add(new Vector2(this.mRect.xMin, this.mRect.yMax));
			uvs.Add(new Vector2(this.mRect.xMin, this.mRect.yMin));
		}
		else if (this.mFlip == UITexture.Flip.Vertically)
		{
			uvs.Add(new Vector2(this.mRect.xMin, this.mRect.yMax));
			uvs.Add(new Vector2(this.mRect.xMin, this.mRect.yMin));
			uvs.Add(new Vector2(this.mRect.xMax, this.mRect.yMin));
			uvs.Add(new Vector2(this.mRect.xMax, this.mRect.yMax));
		}
		else if (this.mFlip == UITexture.Flip.Both)
		{
			uvs.Add(new Vector2(this.mRect.xMax, this.mRect.yMin));
			uvs.Add(new Vector2(this.mRect.xMax, this.mRect.yMax));
			uvs.Add(new Vector2(this.mRect.xMin, this.mRect.yMax));
			uvs.Add(new Vector2(this.mRect.xMin, this.mRect.yMin));
		}
		else
		{
			uvs.Add(new Vector2(this.mRect.xMin, this.mRect.yMin));
			uvs.Add(new Vector2(this.mRect.xMin, this.mRect.yMax));
			uvs.Add(new Vector2(this.mRect.xMax, this.mRect.yMax));
			uvs.Add(new Vector2(this.mRect.xMax, this.mRect.yMin));
		}
		cols.Add(item);
		cols.Add(item);
		cols.Add(item);
		cols.Add(item);
	}

	[SerializeField]
	[HideInInspector]
	private Rect mRect = new Rect(0f, 0f, 1f, 1f);

	[SerializeField]
	[HideInInspector]
	private Texture mTexture;

	[SerializeField]
	[HideInInspector]
	private Material mMat;

	[HideInInspector]
	[SerializeField]
	private Shader mShader;

	[SerializeField]
	[HideInInspector]
	private UITexture.Flip mFlip;

	private int mPMA = -1;

	public enum Flip
	{
		Nothing,
		Horizontally,
		Vertically,
		Both
	}
}
