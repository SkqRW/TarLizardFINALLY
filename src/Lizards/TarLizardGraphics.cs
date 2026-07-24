using UnityEngine;
using LizardCosmetics;

namespace LizardTemplate.Lizards;

sealed class TarLizardGraphics : LizardGraphics
{
    // this determines what your lizard's cosmetics will be. the last two are random (ShortBodyScales and TailGeckoScales), the first is guaranteed (TailTuft)
    // also if you need to know what cosmetics there are, open dnspy and go into the LizardCosmetics namespace in Assembly-CSharp
    public TarLizardGraphics(TarLizard ow) : base(ow)
    {
        var state = Random.state;
        Random.InitState(ow.abstractPhysicalObject.ID.RandomSeed);
        var spriteIndex = startOfExtraSprites + extraSprites;
        spriteIndex = this.AddCosmetic(spriteIndex, new TailGeckoScales(this, spriteIndex));
        spriteIndex = this.AddCosmetic(spriteIndex, new TailFin(this, spriteIndex));
        spriteIndex = this.AddCosmetic(spriteIndex, new LongShoulderScales(this, spriteIndex));

        /*
        var spriteIndex = startOfExtraSprites + extraSprites;
        spriteIndex = AddCosmetic(spriteIndex, new TailTuft(this, spriteIndex));
        if (Random.value < .2f)
            spriteIndex = AddCosmetic(spriteIndex, new ShortBodyScales(this, spriteIndex));
        if (Random.value < .3f)
            AddCosmetic(spriteIndex, new TailGeckoScales(this, spriteIndex));
            */
        Random.state = state;
    }
    public override void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        base.DrawSprites(sLeaser, rCam, timeStacker, camPos);
        float num = Mathf.Lerp(this.lastHeadDepthRotation, this.headDepthRotation, timeStacker);
        int num13 = 3 - (int)(Mathf.Abs(num) * 3.9f);
        sLeaser.sprites[SpriteHeadStart + 3].element = Futile.atlasManager.GetElementWithName("TarLizardHead"
                                                                                            + num13.ToString() + "." 
                                                                                            + ((this.overrideHeadGraphic >= 0)
                                                                                            ? this.overrideHeadGraphic.ToString()
                                                                                            :  this.lizard.lizardParams.headGraphics[3].ToString()));
                                                                                
        //UnityEngine.Debug.Log($"[TarLizard] Drawing head sprite with element: {sLeaser.sprites[SpriteHeadStart + 3].element.name}");                                                                                                
        
    }
}
