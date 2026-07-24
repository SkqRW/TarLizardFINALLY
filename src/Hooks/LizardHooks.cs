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
        if (type == CreatureTemplateType.TestLizard)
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
            temp.name = "TestLizard";
            breedParams.template = type;

            // Core movement
            breedParams.baseSpeed = 4.2f;
            breedParams.baseSpeedMultiplier = new(1f, 1f, 1f, 1f);
            breedParams.terrainSpeeds[1] = new(1f, 1f, 1f, 1f);
            breedParams.terrainSpeeds[3] = new(1f, 1f, 1f, 1f);
            breedParams.terrainSpeeds[4] = new(1f, 1f, 1f, 1f);
            breedParams.terrainSpeeds[5] = new(.1f, 1f, 1f, 1f);
            breedParams.terrainSpeeds[6] = new(.1f, 1f, 1f, 1f);

            // Bite / combat
            breedParams.standardColor = TestLizard.LizMainColor;
            breedParams.biteDamage = 1f;
            breedParams.biteDamageChance = .2f;
            breedParams.biteDelay = 2;
            breedParams.biteInFront = 20f;
            breedParams.biteRadBonus = 20f;
            breedParams.biteHomingSpeed = 4.5f;
            breedParams.biteChance = .9f;
            breedParams.attemptBiteRadius = 120f;
            breedParams.getFreeBiteChance = 1f;
            breedParams.toughness = 2f;
            breedParams.stunToughness = 4f;

            // Body
            breedParams.regainFootingCounter = 1;
            breedParams.bodyMass = 2f;
            breedParams.bodySizeFac = 1f;
            breedParams.bodyLengthFac = 1f;
            breedParams.bodyRadFac = 1f;
            breedParams.pullDownFac = 1f;
            breedParams.floorLeverage = 8f;
            breedParams.maxMusclePower = 12f;
            breedParams.wiggleSpeed = .8f;
            breedParams.wiggleDelay = 20;
            breedParams.bodyStiffnes = .4f;

            // Survival / behavior
            breedParams.swimSpeed = 1f;
            breedParams.idleCounterSubtractWhenCloseToIdlePos = 10;
            breedParams.danger = .5f;
            breedParams.aggressionCurveExponent = .7f;

            // Head / vision
            breedParams.headShieldAngle = 160f;
            temp.visualRadius = 2300f;
            temp.waterVision = .7f;
            temp.throughSurfaceVision = .95f;
            breedParams.perfectVisionAngle = Mathf.Lerp(1f, -1f, 4f / 9f);
            breedParams.periferalVisionAngle = Mathf.Lerp(1f, -1f, 7f / 9f);
            breedParams.biteDominance = 1f;

            // Legs / tail
            breedParams.limbSize = 2.9f;
            breedParams.stepLength = 1f;
            breedParams.liftFeet = .3f;
            breedParams.feetDown = .5f;
            breedParams.noGripSpeed = .25f;
            breedParams.limbSpeed = 6f;
            breedParams.limbQuickness = .6f;
            breedParams.limbGripDelay = 1;
            breedParams.smoothenLegMovement = true;
            breedParams.legPairDisplacement = .3f;
            breedParams.walkBob = 2.7f;
            breedParams.tailSegments = 16;
            breedParams.tailStiffness = 300f;
            breedParams.tailStiffnessDecline = .25f;
            breedParams.tailLengthFactor = .8f;
            breedParams.tailColorationStart = .9f;
            breedParams.tailColorationExponent = 8f;

            // Jaw / look focus / misc
            breedParams.headSize = 1f;
            breedParams.neckStiffness = .37f;
            breedParams.jawOpenAngle = 150f;
            breedParams.jawOpenLowerJawFac = .7666667f;
            breedParams.jawOpenMoveJawsApart = 25f;
            breedParams.headGraphics = new int[5];
            breedParams.framesBetweenLookFocusChange = 20;
            breedParams.tamingDifficulty = 3f;

            // Lounge / tongue
            breedParams.canExitLounge = false;
            breedParams.canExitLoungeWarmUp = false;
            breedParams.findLoungeDirection = 0f;
            breedParams.loungeDistance = 0f;
            breedParams.preLoungeCrouch = 0;
            breedParams.preLoungeCrouchMovement = 0f;
            breedParams.loungeSpeed = 0f;
            breedParams.loungePropulsionFrames = 0;
            breedParams.loungeMaximumFrames = 0;
            breedParams.loungeJumpyness = 0f;
            breedParams.loungeDelay = 0;
            breedParams.riskOfDoubleLoungeDelay = 0f;
            breedParams.postLoungeStun = 0;
            breedParams.loungeTendensy = 0f;
            breedParams.shakePrey = 0;
            breedParams.limbThickness = 1f;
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
            temp.baseDamageResistance = breedParams.toughness * 2f;
            temp.baseStunResistance = breedParams.toughness;
            temp.damageRestistances[(int)Creature.DamageType.Bite, 0] = 2.5f;
            temp.damageRestistances[(int)Creature.DamageType.Bite, 1] = 3f;

            breedParams.terrainSpeeds[1] = new LizardBreedParams.SpeedMultiplier(3f, 3f, 1.2f, 2f);
            breedParams.terrainSpeeds[3] = new LizardBreedParams.SpeedMultiplier(2f, 0.9f, 1.4f, 1.9f);

            breedParams.biteDelay = 1;
            breedParams.biteInFront = 15f;
            breedParams.biteHomingSpeed = 1.4f;
            breedParams.biteChance = 0.6f;
            breedParams.attemptBiteRadius = 90f;
            breedParams.getFreeBiteChance = 0.72f;
            breedParams.biteDamage = 1.1f;
            breedParams.biteDamageChance = 0.5f;

            breedParams.toughness = 2.5f;
            breedParams.stunToughness = 2.5f;
            breedParams.regainFootingCounter = 10;
            breedParams.baseSpeed = 0.75f;

            breedParams.bodyMass = 3f;
            breedParams.bodySizeFac = 1.4f;
            breedParams.bodyStiffnes = 1.3f;

            breedParams.floorLeverage = 0.2f;
            breedParams.maxMusclePower = 1.4f;
            breedParams.danger = 0.7f;
            breedParams.aggressionCurveExponent = 0.75f;

            breedParams.wiggleSpeed = 0f;
            breedParams.wiggleDelay = 55;

            breedParams.swimSpeed = 0.45f;
            breedParams.idleCounterSubtractWhenCloseToIdlePos = 0;
            breedParams.headShieldAngle = 100f;
            breedParams.canExitLounge = false;
            breedParams.canExitLoungeWarmUp = false;
            breedParams.findLoungeDirection = 0.5f;
            breedParams.preLoungeCrouch = 40;
            breedParams.preLoungeCrouchMovement = -0.2f;

            breedParams.loungeDistance = 160f;
            breedParams.loungeSpeed = 4.5f;
            breedParams.loungeMaximumFrames = 16;
            breedParams.loungePropulsionFrames = 8;
            breedParams.loungeJumpyness = 0.4f;
            breedParams.loungeDelay = 60;
            breedParams.loungeTendensy = 0.85f;

            breedParams.riskOfDoubleLoungeDelay = 0.3f;
            breedParams.postLoungeStun = 50;
            breedParams.perfectVisionAngle = Mathf.Lerp(1f, -1f, 0.45f);
            breedParams.periferalVisionAngle = Mathf.Lerp(1f, -1f, 0.78f);
            breedParams.biteDominance = 0.22f;
            breedParams.noGripSpeed = 0.1f;

            breedParams.stepLength = 0.42f;
            breedParams.feetDown = 0.3f;
            breedParams.liftFeet = 0.6f;
            breedParams.legPairDisplacement = 0.2f;

            breedParams.limbSpeed = 5f;
            breedParams.limbQuickness = 0.5f;
            breedParams.limbGripDelay = 1;
            breedParams.limbThickness = 1f;
            breedParams.limbSize = 0.8f;

            breedParams.smoothenLegMovement = true;
            breedParams.standardColor = TestLizard.LizMainColor;
            breedParams.walkBob = 4f;

            breedParams.tailSegments = 6;
            breedParams.tailStiffness = 170f;
            breedParams.tailStiffnessDecline = 0.4f;
            breedParams.tailLengthFactor = 1.5f;
            breedParams.tailColorationStart = 0.7f;
            breedParams.tailColorationExponent = 1f;

            breedParams.tongue = true;
            breedParams.tongueAttackRange = 80f;
            breedParams.tongueWarmUp = 40;
            breedParams.tongueSegments = 8;
            breedParams.tongueChance = 0.05f;

            breedParams.headSize = 1f;
            breedParams.neckStiffness = 0.8f;
            breedParams.jawOpenAngle = 90f;
            breedParams.jawOpenLowerJawFac = 0.6f;
            breedParams.jawOpenMoveJawsApart = 23f;
            breedParams.headGraphics = new int[]
            {
                1,
                1,
                1,
                1,
                1
            };
            breedParams.framesBetweenLookFocusChange = 120;
            breedParams.tamingDifficulty = 0.2f;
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
            if (l is TestLizard)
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
