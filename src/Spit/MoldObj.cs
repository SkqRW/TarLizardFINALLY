using System;
using UnityEngine;
using Fisobs.Properties;
using Fisobs.Items;
using Fisobs.Core;
using Fisobs.Sandbox;
using RWCustom;
using MonoMod.Cil;
using Mono.Cecil.Cil;
using System.Collections.Generic;
using System.IO;

namespace SpitBlackMold;

public class MoldSpot : CosmeticSprite
{
    public override void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
	{
		if (!Futile.atlasManager.DoesContainAtlas("brainmatter"))
		{
			Texture2D texture = new Texture2D(1, 1, TextureFormat.ARGB32, false);
			string str = AssetManager.ResolveFilePath("Illustrations" + Path.DirectorySeparatorChar.ToString() + "brainmatter.png");
			AssetManager.SafeWWWLoadTexture(ref texture, "file:///" + str, false, false);
			HeavyTexturesCache.LoadAndCacheAtlasFromTexture("brainmatter", texture, false);
		}
		if (this.edgeGraphics == null)
		{
			sLeaser.sprites = new FSprite[0];
			return;
		}
		sLeaser.sprites = new FSprite[this.edgeGraphics.Length];
		for (int i = 0; i < sLeaser.sprites.Length; i++)
		{
			sLeaser.sprites[i] = this.edgeGraphics[i].CreateMesh(rCam);
		}
		this.AddToContainer(sLeaser, rCam, rCam.ReturnFContainer("Foreground"));
	}


	public override void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
	{
		base.DrawSprites(sLeaser, rCam, timeStacker, camPos);
		if (sLeaser.sprites.Length == 0)
		{
			if (this.edgeGraphics == null)
			{
				return;
			}
			this.InitiateSprites(sLeaser, rCam);
		}
		for (int i = 0; i < this.edgeGraphics.Length; i++)
		{
			this.edgeGraphics[i].DrawMesh(sLeaser.sprites[i] as TriangleMesh, timeStacker, camPos);
		}
	}

    private void LookPoints()
    {
        if (this.spots.Count == 0)
		{
			return;
		}
        IntVector2 tilePosition = this.room.GetTilePosition(this.spots[0].pos);
        IntRect bounds = new IntRect(tilePosition.x, tilePosition.y, tilePosition.x, tilePosition.y);
		foreach (PlacedObject placedObject in this.spots)
		{
			PlacedObject.ResizableObjectData resizableObjectData = placedObject.data as PlacedObject.ResizableObjectData;
			tilePosition = this.room.GetTilePosition(placedObject.pos);
			bounds.ExpandToInclude(tilePosition - new IntVector2(1, 1) * Mathf.CeilToInt(resizableObjectData.Rad));
			bounds.ExpandToInclude(tilePosition + new IntVector2(1, 1) * Mathf.CeilToInt(resizableObjectData.Rad));
		}
        List<SharedPhysics.Edge> list = SharedPhysics.FindEdges(this.room, bounds, new Func<IntVector2, bool>(this.IsTileAffected));
        this.edgeGraphics = new MoldSpot.EdgeGraphic[list.Count];
		for (int i = 0; i < this.edgeGraphics.Length; i++)
		{
			this.edgeGraphics[i] = new MoldSpot.EdgeGraphic(this, list[i]);
		}
    }

    private bool IsTileAffected(IntVector2 tile)
	{
		foreach (PlacedObject placedObject in this.spots)
		{
			PlacedObject.ResizableObjectData resizableObjectData = placedObject.data as PlacedObject.ResizableObjectData;
			if (Custom.DistLess(this.room.MiddleOfTile(tile), placedObject.pos, resizableObjectData.Rad))
			{
				return true;
			}
		}
		return false;
	}

    private float PointAffectedFactor(Vector2 pos)
	{
		float num = 0f;
		foreach (PlacedObject placedObject in this.spots)
		{
			num = Mathf.Max(Mathf.InverseLerp((placedObject.data as PlacedObject.ResizableObjectData).Rad, 0f, Vector2.Distance(pos, placedObject.pos)), num);
		}
		return num;
	}

    private List<PlacedObject> spots = new List<PlacedObject>();

	private MoldSpot.EdgeGraphic[] edgeGraphics;



    private class EdgeGraphic
	{
		// Token: 0x060045C2 RID: 17858 RVA: 0x004E6F74 File Offset: 0x004E5174
		public EdgeGraphic(MoldSpot owner, SharedPhysics.Edge edge)
		{
			this.owner = owner;
			this.edge = edge;
			this.length = Vector2.Distance(edge.start, edge.end);
			int num = Mathf.RoundToInt(Vector2.Distance(edge.start, edge.end) / 20f * 2f);
			this.heights = new float[num + 1];
			this.lastHeights = new float[num + 1];
			this.affectedFactors = new float[num + 1];
			this.targetHeights = new float[num + 1];
			this.fadeAlphas = new float[num + 1];
			for (int i = 0; i < this.affectedFactors.Length; i++)
			{
				float num2 = (float)i / (float)(this.affectedFactors.Length - 1);
				float val = Mathf.Min(num2 * this.length, (1f - num2) * this.length);
				Vector2 vector = Vector2.Lerp(edge.start, edge.end, num2);
				this.affectedFactors[i] = owner.PointAffectedFactor(vector);
				float num3 = MoldSpot.EdgeGraphic.GetHeightFromFactor(this.affectedFactors[i]) * Mathf.Pow(Mathf.PerlinNoise(vector.x / 50f, vector.y / 50f), 0.5f) * Custom.LerpMap(val, 0f, 30f, 0.25f, 1f);
				this.heights[i] = num3;
				this.lastHeights[i] = num3;
				this.targetHeights[i] = num3;
			}
		}

		// Token: 0x060045C3 RID: 17859 RVA: 0x004E70EF File Offset: 0x004E52EF
		private static float GetHeightFromFactor(float factor)
		{
			return Mathf.Pow(factor, 0.65f) * 30f + 3f;
		}

		// Token: 0x060045C4 RID: 17860 RVA: 0x004E7108 File Offset: 0x004E5308
		private static float GetDepthFromFactor(float factor)
		{
			return Mathf.Pow(factor, 0.5f) * 30f + 15f;
		}

		// Token: 0x060045C5 RID: 17861 RVA: 0x004E7124 File Offset: 0x004E5324
		public void Update()
		{
			Array.Copy(this.heights, this.lastHeights, this.heights.Length);
			for (int i = 0; i < this.heights.Length; i++)
			{
				this.heights[i] = Custom.LerpAndTick(this.heights[i], this.targetHeights[i], 0.1f, 0.01f);
			}
			Vector2 normal = this.edge.normal;
			Vector2 rhs = -Custom.PerpendicularVector(normal);
			Vector2 start = this.edge.start;
			SharedPhysics.Edge edge = this.edge;
			float heightFromFactor = MoldSpot.EdgeGraphic.GetHeightFromFactor(1f);
			foreach (PhysicalObject physicalObject in this.owner.room.physicalObjects[1])
			{
				Vector2 lhs = physicalObject.firstChunk.pos - start;
				if (Mathf.Abs(Vector2.Dot(lhs, normal)) <= physicalObject.collisionRange)
				{
					float num = Vector2.Dot(lhs, rhs);
					if (num >= -physicalObject.collisionRange && num <= this.length + physicalObject.collisionRange)
					{
						foreach (BodyChunk bodyChunk in physicalObject.bodyChunks)
						{
							float num2 = Vector2.Dot(bodyChunk.pos - start, rhs);
							float num3 = Vector2.Dot(bodyChunk.pos - start, normal);
							if (num3 >= 0f && num3 <= bodyChunk.rad + heightFromFactor)
							{
								float num4 = bodyChunk.rad + 10f;
								int value = Mathf.FloorToInt((num2 - num4) / this.length * (float)this.heights.Length);
								int num5 = Mathf.CeilToInt((num2 + num4) / this.length * (float)this.heights.Length);
								int num6 = Mathf.Clamp(value, 0, this.heights.Length - 1);
								num5 = Mathf.Clamp(num5, 0, this.heights.Length - 1);
								for (int k = num6; k < num5 + 1; k++)
								{
									if (physicalObject is Player && this.owner.room.game.IsStorySession && this.owner.room.game.GetStorySession.saveState.miscWorldSaveData.hasVoidWeaverAbility)
									{
										if (this.targetHeights[k] > 3f)
										{
											(physicalObject as Player).SetHaloDisplayTime(10);
										}
										this.targetHeights[k] = Mathf.Lerp(this.targetHeights[k], 0f, 0.01f);
										if (this.targetHeights[k] < 6f)
										{
											this.fadeAlphas[k] = Mathf.InverseLerp(6f, 3f, this.targetHeights[k]);
										}
									}
									float num7 = (float)k / (float)(this.heights.Length - 1) * this.length;
									float num8 = Custom.SCurve(Mathf.Clamp01(1f - Mathf.Abs(num2 - num7) / num4), 1f) * Mathf.InverseLerp(this.targetHeights[k], 0f, num3 - bodyChunk.rad);
									float num9 = this.targetHeights[k] * (1f - num8 * 0.9f);
									if (num9 < this.heights[k])
									{
										this.heights[k] = Mathf.Lerp(this.heights[k], num9, 0.4f);
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x060045C6 RID: 17862 RVA: 0x004E74C8 File Offset: 0x004E56C8
		public TriangleMesh CreateMesh(RoomCamera rCam)
		{
			TriangleMesh.Triangle[] array = new TriangleMesh.Triangle[this.heights.Length * 4 + 4];
			for (int i = 0; i < this.heights.Length + 1; i++)
			{
				int num = i * 4;
				int num2 = i * 3;
				array[num] = new TriangleMesh.Triangle(num2, num2 + 1, num2 + 3);
				array[num + 1] = new TriangleMesh.Triangle(num2 + 3, num2 + 1, num2 + 4);
				array[num + 2] = new TriangleMesh.Triangle(num2 + 1, num2 + 2, num2 + 4);
				array[num + 3] = new TriangleMesh.Triangle(num2 + 4, num2 + 2, num2 + 5);
			}
			TriangleMesh triangleMesh = new TriangleMesh("brainmatter", array, true, false);
			Vector2[] uvvertices = triangleMesh.UVvertices;
			Color[] verticeColors = triangleMesh.verticeColors;
			triangleMesh.shader = rCam.game.rainWorld.Shaders["BrainMold"];
			for (int j = 0; j < this.heights.Length + 2; j++)
			{
				int num3 = j * 3;
				for (int k = 0; k < 3; k++)
				{
					uvvertices[num3 + k] = new Vector2(0.5f, (float)k / 2f);
				}
			}
			uvvertices[0].x = 0f;
			uvvertices[1].x = 0f;
			uvvertices[2].x = 0f;
			uvvertices[uvvertices.Length - 1].x = 1f;
			uvvertices[uvvertices.Length - 2].x = 1f;
			uvvertices[uvvertices.Length - 3].x = 1f;
			Vector2 normal = this.edge.normal;
			for (int l = -1; l <= this.heights.Length; l++)
			{
				int num4 = Mathf.Clamp(l, 0, this.heights.Length - 1);
				float t = (float)num4 / (float)(this.heights.Length - 1);
				Vector2 vector = Vector2.Lerp(this.edge.start, this.edge.end, t);
				float d = this.targetHeights[num4];
				float depthFromFactor = MoldSpot.EdgeGraphic.GetDepthFromFactor(this.affectedFactors[num4]);
				if (l == -1)
				{
					vector += Custom.PerpendicularVector(normal) * d;
				}
				else if (l == this.heights.Length)
				{
					vector -= Custom.PerpendicularVector(normal) * d;
				}
			verticeColors[(l + 1) * 3] = this.g__CoordToColor(vector - normal * depthFromFactor);
			verticeColors[(l + 1) * 3 + 1] = this.g__CoordToColor(vector);
			verticeColors[(l + 1) * 3 + 2] = this.g__CoordToColor(vector + normal * d);
				int num5 = Mathf.Clamp(l, 0, this.heights.Length - 1);
				if (this.fadeAlphas[num5] > 0f)
				{
					verticeColors[(l + 1) * 3].a = 1f - this.fadeAlphas[num5];
					verticeColors[(l + 1) * 3 + 1].a = 1f - this.fadeAlphas[num5];
					verticeColors[(l + 1) * 3 + 2].a = 1f - this.fadeAlphas[num5];
				}
			}
			return triangleMesh;
		}

        private Color g__CoordToColor(Vector2 coord)
        {
            return new Color(coord.x / 20f, coord.y / 20f, 0f);
        }

		// Token: 0x060045C7 RID: 17863 RVA: 0x004E7820 File Offset: 0x004E5A20
		public void DrawMesh(TriangleMesh mesh, float timeStacker, Vector2 camPos)
		{
			Vector2 normal = this.edge.normal;
			for (int i = -1; i <= this.heights.Length; i++)
			{
				int num = Mathf.Clamp(i, 0, this.heights.Length - 1);
				float t = (float)num / (float)(this.heights.Length - 1);
				Vector2 a = Vector2.Lerp(this.edge.start, this.edge.end, t);
				float d = Mathf.Lerp(this.lastHeights[num], this.heights[num], timeStacker);
				float depthFromFactor = MoldSpot.EdgeGraphic.GetDepthFromFactor(this.affectedFactors[num]);
				if (i == -1)
				{
					a += Custom.PerpendicularVector(normal) * d;
				}
				else if (i == this.heights.Length)
				{
					a -= Custom.PerpendicularVector(normal) * d;
				}
				mesh.MoveVertice((i + 1) * 3, a - normal * depthFromFactor - camPos);
				mesh.MoveVertice((i + 1) * 3 + 1, a - camPos);
				mesh.MoveVertice((i + 1) * 3 + 2, a + normal * d - camPos);
				int num2 = Mathf.Clamp(i, 0, this.heights.Length - 1);
				if (this.fadeAlphas[num2] > 0f)
				{
					mesh.alpha = 1f - this.fadeAlphas[num2];
				}
			}
		}


		// Token: 0x04004059 RID: 16473
		private MoldSpot owner;

		// Token: 0x0400405A RID: 16474
		private SharedPhysics.Edge edge;

		// Token: 0x0400405B RID: 16475
		private float[] heights;

		// Token: 0x0400405C RID: 16476
		private float[] fadeAlphas;

		// Token: 0x0400405D RID: 16477
		private float[] lastHeights;

		// Token: 0x0400405E RID: 16478
		private float[] affectedFactors;

		// Token: 0x0400405F RID: 16479
		private float[] targetHeights;

		// Token: 0x04004060 RID: 16480
		private const float segmentsPerTile = 2f;

		// Token: 0x04004061 RID: 16481
		private float length;
	}
}