global using static LizardTemplate.Hooks.LizardHooks;
using UnityEngine;
using Random = UnityEngine.Random;
using System.Collections.Generic;

namespace LizardTemplate.Hooks;

public static class LizardHooks
{
    internal static CreatureTemplate On_LizardBreeds_BreedTemplate_Type_CreatureTemplate_CreatureTemplate_CreatureTemplate_CreatureTemplate(On.LizardBreeds.orig_BreedTemplate_Type_CreatureTemplate_CreatureTemplate_CreatureTemplate_CreatureTemplate orig, CreatureTemplate.Type type, CreatureTemplate lizardAncestor, CreatureTemplate pinkTemplate, CreatureTemplate blueTemplate, CreatureTemplate greenTemplate)
    {
        
		List<TileTypeResistance> list = new List<TileTypeResistance>();
		List<TileConnectionResistance> list2 = new List<TileConnectionResistance>();

        // breed stuff, this determines your lizard's general stats.
        CreatureTemplate temp;
        CreatureTemplate creatureTemplate;
        LizardBreedParams breedParams;
        if (type == CreatureTemplateType.TarLizard)
        {
            // important initialize a object to those variables.
            creatureTemplate = orig(type, lizardAncestor, pinkTemplate, blueTemplate, greenTemplate);
            temp = orig(type, lizardAncestor, pinkTemplate, blueTemplate, greenTemplate);
            breedParams = (temp.breedParameters as LizardBreedParams)!;

            
            // Tar set [0, 1, 2, 3, 8?]
            breedParams.terrainSpeeds[1] = new LizardBreedParams.SpeedMultiplier(3f, 3f, 1.2f, 2f);
            list.Add(new TileTypeResistance(AItile.Accessibility.Floor, 1f, PathCost.Legality.Allowed));
            //lizardBreedParams.terrainSpeeds[2] = new LizardBreedParams.SpeedMultiplier(1.5f, 0.8f, 1.2f, 1.5f);
            //list.Add(new TileTypeResistance(AItile.Accessibility.CurvedFloor, 1.5f, PathCost.Legality.Allowed));
            breedParams.terrainSpeeds[3] = new LizardBreedParams.SpeedMultiplier(2f, 0.9f, 1.4f, 1.9f);
            list.Add(new TileTypeResistance(AItile.Accessibility.Corridor, 2f, PathCost.Legality.Allowed));
			


			list2.Add(new TileConnectionResistance(MovementConnection.MovementType.LizardTurn, 60f, PathCost.Legality.Allowed));
			/*
			list2.Add(new TileConnectionResistance(MovementConnection.MovementType.ShortCut, 15f, PathCost.Legality.Allowed));
			list2.Add(new TileConnectionResistance(MovementConnection.MovementType.ReachOverGap, 1.1f, PathCost.Legality.Allowed));
			list2.Add(new TileConnectionResistance(MovementConnection.MovementType.ReachUp, 1.1f, PathCost.Legality.Allowed));
			list2.Add(new TileConnectionResistance(MovementConnection.MovementType.ReachDown, 1.1f, PathCost.Legality.Allowed));
			list2.Add(new TileConnectionResistance(MovementConnection.MovementType.DropToFloor, 40f, PathCost.Legality.Allowed));
			list2.Add(new TileConnectionResistance(MovementConnection.MovementType.DropToWater, 10f, PathCost.Legality.Unwanted));
			*/


            // From here, you can experiment with any value you want
            // Also you can erase line if you want that attribute relay as a default lizard
            // Look at the game class for more details.

            temp.type = type;
            temp.name = "TarLizard";
            breedParams.template = type;

            // Core movement
            breedParams.baseSpeed = 0.65f;
            breedParams.baseSpeedMultiplier = new(1f, 1f, 1f, 1f);
            breedParams.terrainSpeeds[1] = new(1f, 1f, 1f, 1f);
            breedParams.terrainSpeeds[3] = new(1f, 1f, 1f, 1f);
            breedParams.terrainSpeeds[4] = new(1f, 1f, 1f, 1f);
            breedParams.terrainSpeeds[5] = new(.1f, 1f, 1f, 1f);
            breedParams.terrainSpeeds[6] = new(.1f, 1f, 1f, 1f);

            // Bite / combat
            breedParams.standardColor = TarLizard.LizMainColor;
            breedParams.biteDamage = 1.2f;
            breedParams.biteDamageChance = 0.5f;
            breedParams.biteDelay = 6;
            breedParams.biteInFront = 15f;
            breedParams.biteRadBonus = 20f;
            breedParams.biteHomingSpeed = 1.4f;
            breedParams.biteChance = 0.46511626f;
            breedParams.attemptBiteRadius = 90f;
            breedParams.getFreeBiteChance = 0.72f;
            breedParams.toughness = 2.5f;
            breedParams.stunToughness = 2.5f;

            // Body
            breedParams.regainFootingCounter = 10;
            breedParams.bodyMass = 4f;
            breedParams.bodySizeFac = 1.75f;
            breedParams.bodyLengthFac = 1f;
            breedParams.bodyRadFac = 1f;
            breedParams.pullDownFac = 1f;
            breedParams.floorLeverage = 0.2f;
            breedParams.maxMusclePower = 3f;
            breedParams.wiggleSpeed = 0f;
            breedParams.wiggleDelay = 55;
            breedParams.bodyStiffnes = 0.2f;

            // Survival / behavior
            breedParams.swimSpeed = 0.45f;
            breedParams.idleCounterSubtractWhenCloseToIdlePos = 0;
            breedParams.danger = 0.8f;
            breedParams.aggressionCurveExponent = 0.95f;

            // Head / vision
            breedParams.headShieldAngle = 100f;
            temp.visualRadius = 2300f;
            temp.waterVision = 0.7f;
            temp.throughSurfaceVision = 0.95f;
            breedParams.perfectVisionAngle = Mathf.Lerp(1f, -1f, 0.44444445f);
            breedParams.periferalVisionAngle = Mathf.Lerp(1f, -1f, 0.7777778f);
            breedParams.biteDominance = 0.45f;

            // Legs / tail
            breedParams.limbSize = 1.1f;
            breedParams.stepLength = 0.5f;
            breedParams.liftFeet = 0.3f;
            breedParams.feetDown = 0.5f;
            breedParams.noGripSpeed = 0.1f;
            breedParams.limbSpeed = 5f;
            breedParams.limbQuickness = 0.5f;
            breedParams.limbGripDelay = 1;
            breedParams.smoothenLegMovement = true;
            breedParams.legPairDisplacement = 0.2f;
            breedParams.walkBob = 4f;
            breedParams.tailSegments = 4;
            breedParams.tailStiffness = 250f;
            breedParams.tailStiffnessDecline = 0.2f;
            breedParams.tailLengthFactor = 1.2f;
            breedParams.tailColorationStart = 0.3f;
            breedParams.tailColorationExponent = 2f;

            // Jaw / look focus / misc
            breedParams.headSize = 1.2f;
            breedParams.neckStiffness = 0.2f;
            breedParams.jawOpenAngle = 90f;
            breedParams.jawOpenLowerJawFac = 0.6666667f;
            breedParams.jawOpenMoveJawsApart = 23f;
            breedParams.headGraphics = new int[]
            {
                1,
                1,
                1,
                1,
                1
            };
            breedParams.framesBetweenLookFocusChange = 160;
            breedParams.tamingDifficulty = 0.3f;

            // Lounge / tongue
            breedParams.canExitLounge = false;
            breedParams.canExitLoungeWarmUp = false;
            breedParams.findLoungeDirection = 0.5f;
            breedParams.loungeDistance = 400f;
            breedParams.preLoungeCrouch = 40;
            breedParams.preLoungeCrouchMovement = -0.2f;
            breedParams.loungeSpeed = 4.5f;
            breedParams.loungePropulsionFrames = 10;
            breedParams.loungeMaximumFrames = 20;
            breedParams.loungeJumpyness = 2f;
            breedParams.loungeDelay = 200;
            breedParams.riskOfDoubleLoungeDelay = 0.1f;
            breedParams.postLoungeStun = 70;
            breedParams.loungeTendensy = 0.85f;
            breedParams.shakePrey = 0;
            breedParams.limbThickness = 1.5f;
            breedParams.tongue = false;
            breedParams.tongueAttackRange = 0f;
            breedParams.tongueWarmUp = 0;
            breedParams.tongueSegments = 0;
            breedParams.tongueChance = 0f;

            // Creature template overrides
            /*
            temp.AI = true;
            temp.quantified = false;
            temp.instantDeathDamageLimit = float.MaxValue;
            temp.offScreenSpeed = 1f;
            temp.abstractedLaziness = 1;
            temp.canFly = false;
            temp.grasps = 2;
            temp.stowFoodInDen = false;
            temp.smallCreature = false;
            temp.roamInRoomChance = 0.1f;
            temp.roamBetweenRoomsChance = 0.1f;
            */
            temp.movementBasedVision = .3f;
            temp.waterPathingResistance = 1.5f;
            temp.dangerousToPlayer = breedParams.danger;
            temp.doPreBakedPathing = false;
            temp.requireAImap = true;
            temp.preBakedPathingAncestor = greenTemplate;
            temp.bodySize = 6f;
            temp.meatPoints = 5;
            temp.wormGrassImmune = true;
            /*
            temp.quickDeath = true;
            temp.wormGrassImmune = false;
            temp.daddyCorruptionImmune = false;
            temp.ghostSedationImmune = false;
            temp.saveCreature = true;
            temp.hibernateOffScreen = false;
            temp.bodySize = 1f;
            temp.scaryness = 1f;
            temp.deliciousness = 1f;
            temp.shortcutColor = Color.white;
            temp.shortcutSegments = 1;
            temp.waterRelationship = CreatureTemplate.WaterRelationship.Amphibious;
            temp.canSwim = true;
            temp.socialMemory = false;
            temp.BlizzardAdapted = false;
            temp.BlizzardWanderer = false;
            temp.usesNPCTransportation = false;
            temp.usesRegionTransportation = false;
            temp.usesCreatureHoles = false;
            temp.wormgrassTilesIgnored = false;
            temp.doesNotUseDens = false;
            temp.abstractImmobile = false;
            temp.interestInOtherCreaturesCatches = 0f;
            temp.interestInOtherAncestorsCatches = 0f;
            temp.forbidStandardShortcutEntry = false;
            */
            temp.throwAction = "Spit"; // this is for only safary thing
            temp.baseDamageResistance = breedParams.toughness * 2f;
            temp.baseStunResistance = breedParams.toughness;
            temp.damageRestistances[(int)Creature.DamageType.Bite, 0] = 2.5f;
            temp.damageRestistances[(int)Creature.DamageType.Bite, 1] = 3f;

            breedParams.terrainSpeeds[1] = new LizardBreedParams.SpeedMultiplier(3f, 3f, 1.2f, 2f);
            breedParams.terrainSpeeds[3] = new LizardBreedParams.SpeedMultiplier(2f, 0.9f, 1.4f, 1.9f);

            return temp;
        }
        return orig(type, lizardAncestor, pinkTemplate, blueTemplate, greenTemplate);
    }

    // voice
    internal static SoundID On_LizardVoice_GetMyVoiceTrigger(On.LizardVoice.orig_GetMyVoiceTrigger orig, LizardVoice self)
    {
        var res = orig(self);
        List<SoundID> list;
        SoundID soundID;
        if (self.lizard is Lizard l)
        {
            if (l is TarLizard)
            {
                // the voice here is green lizard, you can change that if needed
                var array = new[]
                {
                    SoundID.Lizard_Voice_Green_A
                };
                list = [];
                for (var i = 0; i < array.Length; i++)
                {
                    soundID = array[i];
                    if (soundID.Index != -1 && l.abstractPhysicalObject.world.game.soundLoader.workingTriggers[soundID.Index])
                        list.Add(soundID);
                }
                if (list.Count == 0)
                    res = SoundID.None;
                else
                    res = list[Random.Range(0, list.Count)];
            }
     
        }
        return res;
    }
}
