using System;
using UnityEngine;
using Fisobs.Properties;
using Fisobs.Items;
using Fisobs.Core;
using Fisobs.Sandbox;
using RWCustom;
using MonoMod.Cil;
using Mono.Cecil.Cil;

namespace SpitBlackMold;

public class BlackMoldHooks
{
    public static void Init()
    {
        On.LizardSpit.ApplyPalette += On_LizardSpit_ApplyPalette;
        //IL.LizardSpit.Update += IL_LizardSpit_Update;
        On.LizardSpit.Update += On_LizardSpit_Update;
    }

    private static void On_LizardSpit_Update(On.LizardSpit.orig_Update orig, LizardSpit self, bool eu)
    {
        bool flag = false;
		IntVector2? intVector = SharedPhysics.RayTraceTilesForTerrainReturnFirstSolid(self.room, self.room.GetTilePosition(self.lastPos), self.room.GetTilePosition(self.pos));
		if (intVector != null)
		{
			FloatRect floatRect = Custom.RectCollision(self.pos, self.lastPos, self.room.TileRect(intVector.Value).Grow(self.Rad));
			self.pos = floatRect.GetCorner(FloatRect.CornerLabel.D);
			if (floatRect.GetCorner(FloatRect.CornerLabel.B).x < 0f)
			{
				self.vel.x = Mathf.Abs(self.vel.x) * 0.2f;
				self.vel.y = self.vel.y * 0.8f;
				flag = true;
			}
			else if (floatRect.GetCorner(FloatRect.CornerLabel.B).x > 0f)
			{
				self.vel.x = -Mathf.Abs(self.vel.x) * 0.2f;
				self.vel.y = self.vel.y * 0.8f;
				flag = true;
			}
			else if (floatRect.GetCorner(FloatRect.CornerLabel.B).y < 0f)
			{
				self.vel.y = Mathf.Abs(self.vel.y) * 0.2f;
				self.vel.x = self.vel.x * 0.8f;
				flag = true;
			}
			else if (floatRect.GetCorner(FloatRect.CornerLabel.B).y > 0f)
			{
				self.vel.y = -Mathf.Abs(self.vel.y) * 0.2f;
				self.vel.x = self.vel.x * 0.8f;
				flag = true;
			}
		}
		if (!flag)
		{
			Vector2 vector2 = self.vel;
			SharedPhysics.TerrainCollisionData terrainCollisionData = self.scratchTerrainCollisionData.Set(self.pos, self.lastPos, self.vel, self.Rad, new IntVector2(0, 0), true);
			terrainCollisionData = SharedPhysics.VerticalCollision(self.room, terrainCollisionData);
			terrainCollisionData = SharedPhysics.HorizontalCollision(self.room, terrainCollisionData);
			terrainCollisionData = SharedPhysics.SlopesVertically(self.room, terrainCollisionData);
			self.pos = terrainCollisionData.pos;
			self.vel = terrainCollisionData.vel;
			if (terrainCollisionData.contactPoint.x != 0)
			{
				self.vel.x = Mathf.Abs(vector2.x) * 0.2f * (float)(-(float)terrainCollisionData.contactPoint.x);
				self.vel.y = self.vel.y * 0.8f;
				flag = true;
			}
			if (terrainCollisionData.contactPoint.y != 0)
			{
				self.vel.y = Mathf.Abs(vector2.y) * 0.2f * (float)(-(float)terrainCollisionData.contactPoint.y);
				self.vel.x = self.vel.x * 0.8f;
				flag = true;
			}
		}
		SharedPhysics.CollisionResult collisionResult = SharedPhysics.TraceProjectileAgainstBodyChunks(null, self.room, self.lastPos, ref self.pos, self.Rad, 1, self.lizard, false);
		if (collisionResult.chunk != null)
		{
			self.pos = collisionResult.collisionPoint;
			self.stickChunk = collisionResult.chunk;
			self.vel *= 0.25f;
			if (self.stickChunk.owner is Creature)
			{
				if (self.myAimChunk != null && self.stickChunk.owner == self.myAimChunk.owner)
				{
					self.myAimChunk = null;
					self.lizard.AI.redSpitAI.SetAim(self.myAimUp);
				}
				(self.stickChunk.owner as Creature).Violence(null, new Vector2?(self.vel * 0.6f), self.stickChunk, null, Creature.DamageType.Blunt, 0f, UnityEngine.Random.value * 7f);
				self.room.PlaySound((self.stickChunk.owner is Player) ? SoundID.Red_Lizard_Spit_Hit_Player : SoundID.Red_Lizard_Spit_Hit_NPC, self.pos, self.lizard.abstractCreature);
			}
			else
			{
				self.stickChunk.vel += self.vel * 0.6f / Mathf.Max(1f, self.stickChunk.mass);
				self.room.PlaySound(SoundID.Red_Lizard_Spit_Hit_NPC, self.pos, self.lizard.abstractCreature);
			}
			flag = true;
		}
    }

    public bool infection = false;

    private static void IL_LizardSpit_Update(ILContext il)
    {
        try
        {
            UnityEngine.Debug.Log("[TarLiz] IL hook");
            ILCursor c = new ILCursor(il);
            const int flagVarIndex = 13; // confirmado en dnSpy: V_13

            // Insertamos justo antes de base.Update(eu), al final del método
            if (c.TryGotoNext(MoveType.Before, instr => instr.MatchCall(typeof(UpdatableAndDeletable), "Update")))
            {
                c.Emit(OpCodes.Ldarg_0);              // self.room
                c.Emit(OpCodes.Ldloc, flagVarIndex);   // flag
                c.EmitDelegate<Action<LizardSpit, bool>>((self, hitSomething) =>
                {
                    if (hitSomething)
                    {
                        UnityEngine.Debug.Log($"[TarLiz] Spit collision! pos={self.pos} massLeft={self.massLeft} stuck={self.stickChunk != null}");
                        
                        MoldSpot moldSpot = new MoldSpot();
                        self.room.AddObject(moldSpot);

                        UnityEngine.Debug.Log($"[TarLiz] Spit collision! All GOOD");

                        //self.room.PlaySound(SoundID.YOUR_CUSTOM_SOUND, self.pos, 1f, 1f);
                    }
                });
            }
            else
            {
                UnityEngine.Debug.Log("[TarLiz] IL hook failed: no se encontró la llamada a base.Update en LizardSpit.Update");
            }
        }
        catch (Exception e)
        {
            UnityEngine.Debug.Log("[TarLiz] IL hook exception: " + e);
        }
    }

    private static void On_LizardSpit_ApplyPalette(On.LizardSpit.orig_ApplyPalette orig, LizardSpit self, RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette)
    {
        sLeaser.sprites[self.DotSprite].color = self.lizard.effectColor;
        for (int i = 0; i < self.slime.GetLength(0); i++)
		{
			sLeaser.sprites[self.SlimeSprite(i)].color = palette.blackColor;
		}

    }
}